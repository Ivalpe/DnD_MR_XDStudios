using FFmpeg.AutoGen;
using Holo.Capturer;
using Holo.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using static Holo.Capturer.holo_codec;
using AVCodecID = FFmpeg.AutoGen.AVCodecID;
using AVHWDeviceType = FFmpeg.AutoGen.AVHWDeviceType;
using AVPixelFormat = FFmpeg.AutoGen.AVPixelFormat;
using Debug = Holo.Core.Debug;

public class PipelineTester : MonoBehaviour {
    public enum ReconstructionMode { PointCloud, TSDF }
    public enum RenderActive { Self, Remote, Both };
    public enum AvailableCodec { h264, h265 }
    public enum AvailableFormat { YUV444p, YUV420p }

    [System.Serializable]
    public struct StreamSettings {
        public AvailableCodec codec;
        public int gopSize;
        [Tooltip("Pixel format for the encoder. YUV420p may be converted internally into NV12.")]
        public AvailableFormat pixelFormat;
        public RateControlType rateControlType;
        [Range(0, 51)]
        [Tooltip("QP (quantization parameter) for constant QP, CQ (constant quality) for variable bitrate. Lower = higher quality.")]
        public int quantization;
        [Tooltip("Maximum bitrate in bits per second for variable bitrate. 0 = no limit.")]
        public int maxBitrate;
    }

    public UserRepresentationType userRepresentationType = UserRepresentationType.HOLOCAPTURER_DEPTH;
    public ReconstructionMode reconstructionMode = ReconstructionMode.PointCloud;
    [Header("Renderers")]
    public GameObject selfRendererGO;
    public GameObject remoteRendererGO;
    public bool TryStartRemote = false;

    [Header("Color Settings")]
    public StreamSettings colorSettings = new StreamSettings {
        codec = AvailableCodec.h265,
        gopSize = 30,
        pixelFormat = AvailableFormat.YUV420p,
        rateControlType = RateControlType.VARIABLE_BITRATE,
        quantization = 23,
        maxBitrate = 0
    };

    [Header("Depth Settings")]
    public StreamSettings depthSettings = new StreamSettings {
        codec = AvailableCodec.h265,
        gopSize = 0,
        pixelFormat = AvailableFormat.YUV444p,
        rateControlType = RateControlType.CONSTANT_QP,
        quantization = 0,
        maxBitrate = 0
    };

    protected BaseWorker holoReader;
    protected BaseWorker encoderColor;
    protected BaseWorker encoderPM;
    protected BaseWorker decoderColor;
    protected BaseWorker decoderPM;

    protected HoloCapturerPreparer selfPreparerPointCloud;
    protected HoloCapturerPreparer remotePreparerPointCloud;
    protected HoloCapturerRenderer renderRemotePointCloud;
    protected HoloCapturerRenderer renderSelfPointCloud;

    protected TSDFPreparer selfPreparerTSDF;
    protected TSDFPreparer remotePreparerTSDF;
    protected TSDFRenderer renderRemoteTSDF;
    protected TSDFRenderer renderSelfTSDF;

    protected QueueThreadSafe selfPreparerQueue;
    protected QueueThreadSafe encoderQueueColor;
    protected QueueThreadSafe encoderQueuePM;
    protected QueueThreadSafe decoderQueueColor;
    protected QueueThreadSafe decoderQueuePM;
    protected QueueThreadSafe remotePreparerQueueColor;
    protected QueueThreadSafe remotePreparerQueuePM;

    protected TrafoData trafoData;
    protected DecoderParams[] decoderParams;
    protected string decoderParamsString;
    protected CapturerLoD LoD;
    protected int instanceNumber = instanceCounter++;

    static int instanceCounter = 0;

    protected Player player;
    protected AVHWDeviceType type = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;
    public AudioSource audioSource;

    // private in HC
    protected readonly ConcurrentQueue<Action> mainThreadActions = new ConcurrentQueue<Action>();

    /// <summary>
    /// Simple function that takes an int representing the HoloMsgCode and a string that gives more info about the error
    /// </summary>
    /// <param name="msgCode">HoloMsgCode as an integer</param>
    /// <param name="msg">String with more info about the message sent.</param>
    public static void logCallbackMessage(int msgCode, [MarshalAs(UnmanagedType.LPStr)] string msg) {
        Holo.Core.Debug.Log($"------- MsgCode {msgCode}: {msg} -------");
    }

    /// <summary>
    /// Simple function that takes an int representing the HoloMsgCode and a string that gives more info about the warning
    /// Specific for end of recording messages
    /// </summary>
    /// <param name="msgCode">HoloMsgCode as an integer</param>
    /// <param name="msg">String with more info about the message sent.</param>
    public static void logEndOfRecordingCallback(int msgCode, [MarshalAs(UnmanagedType.LPStr)] string msg) {
        Holo.Core.Debug.Log($"~~~~~~~~ !!!! END_OF_RECORDING --> {msgCode}: {msg} !!!! ~~~~~~~~");
    }

    void Start() {
        var rgbpmConfig = Config.Instance.RGBPMs;
        player = new Player();
        player.playerId = 0;
        player.playerRepresentationType = userRepresentationType.Id;

        LoD = new CapturerLoD(CoreController.Instance.CurrentLoD);
        Debug.Log($"{Name()}SelfRepresentation, playerId={player.playerId}, representationType={player.playerRepresentationType}");

        // Allocate queues we need for this sourceType
        selfPreparerQueue = new QueueThreadSafe("SelfPreparerQueue", 10, true);
        encoderQueueColor = new QueueThreadSafe("EncoderQueueColor", 2, true); // Reduce the size of GPU queues to save memory
        encoderQueuePM = new QueueThreadSafe("EncoderQueuePM", 2, true); // Reduce the size of GPU queues to save memory
        decoderQueueColor = new QueueThreadSafe("DecoderQueueColor", 10, true);
        decoderQueuePM = new QueueThreadSafe("DecoderQueuePM", 10, true);
        remotePreparerQueueColor = new QueueThreadSafe("RemotePreparerQueueColor", 2, true); // Reduce the size of GPU queues to save memory
        remotePreparerQueuePM = new QueueThreadSafe("RemotePreparerQueuePM", 2, true); // Reduce the size of GPU queues to save memory

        Debug.Log("Setting Capturer");
        // Set callback
        capturer.SetCallback(logCallbackMessage);
        capturer.SetSingleLevelCallback(HoloMsgCode.WARN_END_OF_RECORDING, logEndOfRecordingCallback);

        // Test levels printed
        capturer.SetLevel(HoloMsgCode.INFO);
        capturer.testCallbackLevels();

        // Test sending a message
        capturer.Test_NewCallbackMessage(HoloMsgCode.WARN, $"This is a test message from {GetType().Name}.cs!!");

        Debug.Log("Setting Readers");

        // Create reader
        holoReader = new HoloCapturerReader(rgbpmConfig.Fps, userRepresentationType, player, BasePipeline.SourceType.Self, selfPreparerQueue);
        (holoReader as HoloCapturerReader).paramsReadyEvent += OnParamsReady;
        switch (reconstructionMode) {
            case ReconstructionMode.PointCloud:
                selfPreparerPointCloud = new HoloCapturerPreparer(player, userRepresentationType, selfPreparerQueue, null, encoderQueueColor, encoderQueuePM, true);
                selfPreparerPointCloud.SetReader(holoReader as HoloCapturerReader);
                renderSelfPointCloud = selfRendererGO.AddComponent<HoloCapturerRenderer>();
                renderSelfPointCloud.SetPreparer(selfPreparerPointCloud, player);
                renderSelfPointCloud.firstFrameEvent += OnFirstFrameReady;
                renderSelfPointCloud.onRender += (holoReader as HoloCapturerReader).ReleaseRGBPM;
                break;
            case ReconstructionMode.TSDF:
                selfPreparerTSDF = new TSDFPreparer(player, userRepresentationType, selfPreparerQueue, null, encoderQueueColor, encoderQueuePM, true);

                renderSelfTSDF = selfRendererGO.AddComponent<TSDFRenderer>();
                renderSelfTSDF.SetPreparer(selfPreparerTSDF, player);
                renderSelfTSDF.firstFrameEvent += OnFirstFrameReady;
                break;
            default:
                break;
        }

        try {
            //var setupColor = new HoloCapturerEncoder.Setup() { hwDeviceType = type, codec = codec, fps = rgbpmConfig.Fps, gop = gop, crf = crfCol, pixelFormat = pixFormat };
            //var setupPM = new HoloCapturerEncoder.Setup() { hwDeviceType = type, codec = codec, fps = rgbpmConfig.Fps, gop = gop, crf = crfGeo, pixelFormat = pixFormat };
            //CreateEncodersAndLink(setupColor, setupPM, (holoReader as HoloCapturerReader).ReleaseRGBPM);
            type = GetAVHWDeviceType(true);
            if (type == AVHWDeviceType.AV_HWDEVICE_TYPE_CUDA) {
                HoloCapturerEncoder.SetupCUDA setupColor = GetSetupCUDA(colorSettings, rgbpmConfig.Fps, DecodedFormat.RGBA32);
                HoloCapturerEncoder.SetupCUDA setupPM = GetSetupCUDA(depthSettings, rgbpmConfig.Fps, DecodedFormat.RGB24);

                if (setupColor.gopSize != setupPM.gopSize) {
                    Debug.LogWarning("Different GOP size between color and PM! Possible desync.");
                }

                encoderColor = new HoloCapturerEncoder(setupColor, encoderQueueColor, decoderQueueColor, (holoReader as HoloCapturerReader).ReleaseRGBPM, player, 0);
                encoderPM = new HoloCapturerEncoder(setupPM, encoderQueuePM, decoderQueuePM, (holoReader as HoloCapturerReader).ReleaseRGBPM, player, 1);
            }
            else {
                Debug.LogWarning($"{Name()}: GPU not available, using CPU encoder (deprecated). This is slow and not recommended for real-time streaming.");
                encoderColor = new HoloCapturerEncoder(new HoloCapturerEncoder.Setup() {
                    hwDeviceType = type,
                    codec = GetAVCodecID(colorSettings.codec),
                    fps = rgbpmConfig.Fps,
                    gop = colorSettings.gopSize,
                    crf = colorSettings.quantization,
                    pixelFormat = GetAVPixelFormat(colorSettings.pixelFormat),
                    decodedFormat = DecodedFormat.RGBA32
                },
                    encoderQueueColor,
                    decoderQueueColor,
                    (holoReader as HoloCapturerReader).ReleaseRGBPM,
                    player,
                    0);
                encoderPM = new HoloCapturerEncoder(new HoloCapturerEncoder.Setup() {
                    hwDeviceType = type,
                    codec = GetAVCodecID(depthSettings.codec),
                    fps = rgbpmConfig.Fps,
                    gop = depthSettings.gopSize,
                    crf = depthSettings.quantization,
                    pixelFormat = GetAVPixelFormat(depthSettings.pixelFormat),
                    decodedFormat = DecodedFormat.RGB24
                },
                    encoderQueuePM,
                    decoderQueuePM,
                    (holoReader as HoloCapturerReader).ReleaseRGBPM,
                    player,
                    1);
            }
        }
        catch (EntryPointNotFoundException e) {
            Debug.Log($"{Name()}: HoloCapturerEncoder: EntryPointNotFoundException: {e}");
            throw new Exception($"{Name()}: HoloCapturerEncoder raised EntryPointNotFound exception, skipping RGBPM encoding");
        }
    }

    /// <summary>
    /// Creates the Color/PM encoders and links their output into the pipeline. The default implementation
    /// feeds the decoder queues directly. Override to insert an intermediate worker (frame dropper, frame
    /// copier, ...) between encoder and decoder.
    /// </summary>
    protected virtual void CreateEncodersAndLink(HoloCapturerEncoder.Setup setupColor, HoloCapturerEncoder.Setup setupPM, Action releaseRGBPM) {
        encoderColor = new HoloCapturerEncoder(setupColor, encoderQueueColor, decoderQueueColor, releaseRGBPM, player, 0);
        encoderPM = new HoloCapturerEncoder(setupPM, encoderQueuePM, decoderQueuePM, releaseRGBPM, player, 1);
    }

    private void Update() {
        OnUpdateExtra();

        if (!string.IsNullOrEmpty(decoderParamsString) && decoderColor == null && TryStartRemote) {
            StartRemote();
        }
        while (mainThreadActions.TryDequeue(out var action)) {
            action?.Invoke();
        }
    }

    /// <summary>Override for per-frame test logic, e.g. syncing Inspector fields into a worker's settings.</summary>
    protected virtual void OnUpdateExtra() { }

    public void OnParamsReady() {
        decoderParamsString = SetDecoderParamsString();

        decoderParams = DecoderParamsFactory.FromJson(decoderParamsString);

        if (decoderParams != null
            && renderSelfPointCloud != null
            && reconstructionMode == ReconstructionMode.PointCloud) {
            // Assign camera forward vectors, which are needed to compute
            // affinity scores for depth-bias in the PointCloud renderer.
            renderSelfPointCloud.SetCameraForwards(decoderParams);
        }
    }

    public void OnFirstFrameReady() {
        mainThreadActions.Enqueue(() => {
            audioSource.Play();
        });
    }

    public string SetDecoderParamsString() {
        return (holoReader as HoloCapturerReader).reconstructor.GetDecoderParamsJSONString();
    }

    [ContextMenu("Force StartRemote (Editor-only hack)")]
    void StartRemote() {
        // Clear the queue before initializing the decoder
        bool inputQueuesEmpty = false;
        while (!inputQueuesEmpty) {
            BaseMemoryChunk mcPM = decoderQueuePM.TryDequeue(0);
            BaseMemoryChunk mcColor = decoderQueueColor.TryDequeue(0);

            inputQueuesEmpty = mcPM == null || mcColor == null;

            mcPM?.Release();
            mcColor?.Release();
        }

        Debug.Log("Emptied decoder input queues before starting remote decoder.");

        decoderPM = new HoloCapturerDecoder(GetAVCodecID(depthSettings.codec), type, decoderQueuePM, remotePreparerQueuePM, DecodedFormat.RGB24, player, 1);

        switch (reconstructionMode) {
            case ReconstructionMode.PointCloud:
                decoderColor = new HoloCapturerDecoder(GetAVCodecID(colorSettings.codec), type, decoderQueueColor, remotePreparerQueueColor, DecodedFormat.RGB24, player, 0);
                remotePreparerPointCloud = new HoloCapturerPreparer(player, userRepresentationType, remotePreparerQueueColor, remotePreparerQueuePM, null, null, false, decoderParamsString);

                renderRemotePointCloud = remoteRendererGO.AddComponent<HoloCapturerRenderer>();
                BaseStats.Output(Name(), $"preparer={remotePreparerPointCloud.Name()}, renderer={renderRemotePointCloud.Name()}");
                renderRemotePointCloud.SetPreparer(remotePreparerPointCloud, player);

                if (decoderParams != null) {
                    // Assign camera forward vectors, which are needed to compute
                    // affinity scores for depth-bias in the PointCloud renderer.
                    renderRemotePointCloud.SetCameraForwards(decoderParams);
                }

                break;
            case ReconstructionMode.TSDF:
                decoderColor = new HoloCapturerDecoder(GetAVCodecID(colorSettings.codec), type, decoderQueueColor, remotePreparerQueueColor, DecodedFormat.RGB24, player, 0);
                remotePreparerTSDF = new TSDFPreparer(player, userRepresentationType, remotePreparerQueueColor, remotePreparerQueuePM, null, null, false, decoderParamsString);

                renderRemoteTSDF = remoteRendererGO.AddComponent<TSDFRenderer>();
                BaseStats.Output(Name(), $"preparer={remotePreparerTSDF.Name()}, renderer={renderRemoteTSDF.Name()}");
                renderRemoteTSDF.SetPreparer(remotePreparerTSDF, player);
                break;
            default:
                break;
        }

        OnAfterStartRemote();
    }

    /// <summary>Override to wire up additional remote decoders/preparers/renderers beyond the primary pair.</summary>
    protected virtual void OnAfterStartRemote() { }

    protected HoloCapturerEncoder.SetupCUDA GetSetupCUDA(StreamSettings streamSettings, int fps, DecodedFormat decodedFormat) {
        Config.VideoCodec codec;
        switch (streamSettings.codec) {
            case AvailableCodec.h264:
                codec = Config.VideoCodec.h264;
                break;
            case AvailableCodec.h265:
            default:
                codec = Config.VideoCodec.h265;
                break;
        }

        Config.PixelFormat pixelFormat;
        switch (streamSettings.pixelFormat) {
            case AvailableFormat.YUV420p:
                pixelFormat = Config.PixelFormat.YUV420p;
                break;
            case AvailableFormat.YUV444p:
            default:
                pixelFormat = Config.PixelFormat.YUV444p;
                break;
        }

        return new HoloCapturerEncoder.SetupCUDA {
            codecID = codec,
            gopSize = streamSettings.gopSize,
            internalPixFmt = pixelFormat,
            rcType = streamSettings.rateControlType,
            quality = streamSettings.quantization,
            maxBitrate = streamSettings.maxBitrate,
            fps = fps,
            decodedFormat = decodedFormat
        };
    }

    protected AVHWDeviceType GetAVHWDeviceType(bool _gpu) {
        AVHWDeviceType type = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;
        List<AVHWDeviceType> availableHWCodecs = new List<AVHWDeviceType>();

        if (_gpu) {
            while ((type = ffmpeg.av_hwdevice_iterate_types(type)) != AVHWDeviceType.AV_HWDEVICE_TYPE_NONE) {
                AVHWDeviceType temp = type;
                Debug.Log($"GPU Device Available: {type}");
                availableHWCodecs.Add(temp);
            }
        }

        if (availableHWCodecs.Contains(AVHWDeviceType.AV_HWDEVICE_TYPE_CUDA)) { // Priority 1
            type = AVHWDeviceType.AV_HWDEVICE_TYPE_CUDA;
        }
        else if (availableHWCodecs.Contains(AVHWDeviceType.AV_HWDEVICE_TYPE_D3D11VA)) { // Priority 2
            type = AVHWDeviceType.AV_HWDEVICE_TYPE_D3D11VA;
        }
        else if (availableHWCodecs.Contains(AVHWDeviceType.AV_HWDEVICE_TYPE_DXVA2)) { // Priority 3
            type = AVHWDeviceType.AV_HWDEVICE_TYPE_DXVA2;
        }
        else {
            type = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;
        }
        return type;
    }

    protected AVCodecID GetAVCodecID(AvailableCodec availableCodec) {
        AVCodecID codec = AVCodecID.AV_CODEC_ID_H264;
        switch (availableCodec) {
            case AvailableCodec.h264:
                codec = AVCodecID.AV_CODEC_ID_H264;
                Debug.Log("Codec: " + codec);
                break;
            case AvailableCodec.h265:
                codec = AVCodecID.AV_CODEC_ID_HEVC;
                Debug.Log("Codec: " + codec);
                break;
            default:
                Debug.LogError($"{Name()}: unknown codec: {availableCodec}");
                break;
        }
        return codec;
    }

    protected AVPixelFormat GetAVPixelFormat(AvailableFormat format) {
        switch (format) {
            case AvailableFormat.YUV444p:
                return AVPixelFormat.AV_PIX_FMT_YUV444P;
            case AvailableFormat.YUV420p:
                return AVPixelFormat.AV_PIX_FMT_YUV420P;
            default:
                return AVPixelFormat.AV_PIX_FMT_NONE;
        }
    }

    protected string Name() {
        return $"{GetType().Name}#{instanceNumber}";
    }

    private void OnDestroy() {
        (holoReader as HoloCapturerReader).paramsReadyEvent -= OnParamsReady;

        Destroy(renderRemotePointCloud);
        Destroy(renderRemoteTSDF);

        remotePreparerPointCloud?.StopAndWait();
        remotePreparerTSDF?.StopAndWait();

        decoderColor?.StopAndWait();
        decoderPM?.StopAndWait();

        Destroy(renderSelfPointCloud);
        Destroy(renderSelfTSDF);

        selfPreparerPointCloud?.StopAndWait();
        selfPreparerTSDF?.StopAndWait();

        encoderColor?.StopAndWait();
        encoderPM?.StopAndWait();

        OnDestroyExtra();

        holoReader?.StopAndWait();

        //Debug.Log("OnDestroy: Resetting HoloCodec");
        holo_codec.DeviceReset(); // Currently only frees de memory pool. Resetting device breaks TSDF if it is active
    }

    /// <summary>Override to stop/close intermediate workers or additional decoder pairs created by a subclass.</summary>
    protected virtual void OnDestroyExtra() { }
}