using System.Collections.Generic;
using System.Collections.Specialized;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.UI;

public class EnemyFigure : Figure
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] UnityEngine.UI.Button upArrow, downArrow;

    [SerializeField] Vector3 targetRot = Vector3.up;

    bool firstGrab = false;

    Rigidbody rb;

    private void OnEnable()
    {
        
    }

    void Awake()
    {
        base.pieceSource = GetComponent<AudioSource>();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!firstGrab && !rb.useGravity)
        {
            transform.Rotate(targetRot);
        }

    }


    public void OnRelease()
    {
        if (!firstGrab)
        {
            firstGrab = true;
            rb.useGravity = true;
            transform.SetParent(null);
            float scale = GameObject.FindAnyObjectByType<CreateSockets>().PlayerScale() / 15;
            transform.localScale = new Vector3 (scale, scale, scale);
        }

       
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Board"))
    //    {
    //        pieceSource.pitch = Random.Range(-0.5f, 2f);
    //        pieceSource.volume = Random.Range(0.5f, 1.1f);
    //        pieceSource.PlayOneShot(boardTaps[Random.Range(0, boardTaps.Length)]);
    //    }

    //}

}
