using Unity.XR.CoreUtils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class PlayerFigure : Figure
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private enum PlayerType
    {
        None,
        //Artificer,
        Barbarian,
        Bard,
        //Cleric,
        Druid,
        Fighter,
        //Monk,
        //Ranger,
        //Rogue,
        //Paladin,
        Sorcerer,
        //Warlock,
        //Wizard
    }

    PlayerType playerType;
    Mesh playerMesh;

    [SerializeField] Mesh[] playerMeshes;

    public bool reescaled = false;

    void Awake()
    {

        base.pieceSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        //idx = (int)playerType;
        //if(playerType != PlayerType.None && playerMeshes.Length > 0 && idx >= 0 && idx < playerMeshes.Length)
        //{
        //    playerMesh = playerMeshes[idx];

        //}
        //else
        //{
        //    playerMesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx"); 
        //}

        //GetComponent<MeshFilter>().mesh = playerMesh;
    }

    private void OnTriggerEnter(Collider other)
    {
        //if (other.gameObject.CompareTag("Board"))
        //{
        //    pieceSource.pitch = Random.Range(-0.5f, 2f);
        //    pieceSource.volume = Random.Range(0.5f, 1.1f);
        //    pieceSource.PlayOneShot(boardTaps[Random.Range(0, boardTaps.Length)]);
        //}
        if (other.gameObject.CompareTag("Socket") && !reescaled)
        {
            GetComponent<PlayerScaleWithBoard>().SetScale();
            reescaled = true;
        }
    }


}
