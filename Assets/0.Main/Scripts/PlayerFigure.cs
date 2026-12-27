using Unity.XR.CoreUtils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class PlayerFigure : MonoBehaviour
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

    public bool reescaled = false;
    int idx = 0;

    [SerializeField] PlayerType playerType;

    [SerializeField] Mesh[] playerMeshes;

    public int hp = 10;

    bool dead = false;
    Canvas lifeEditor;
    Renderer rend;

    List<Material> playerFigureMats = new List<Material>();

    Mesh playerMesh;

    [SerializeField] Material deadMaterial;
    void Start()
    {
        lifeEditor = GetComponentInChildren<Canvas>(true);
        lifeEditor.gameObject.SetActive(false);
        rend = GetComponent<Renderer>();
        if (rend)
        {
            playerFigureMats.Clear();
            rend.GetMaterials(playerFigureMats);
        }
    }

    // Update is called once per frame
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


        if (lifeEditor.isActiveAndEnabled) lifeEditor.gameObject.GetComponentInChildren<TMP_InputField>(true).text = hp.ToString();

        if (dead)
        {
            if(!ContainsMaterial(rend.materials, deadMaterial))
              rend.AddMaterial(deadMaterial);
        }
        else
        {
            if (ContainsMaterial(rend.materials, deadMaterial))
              rend.SetMaterials(playerFigureMats);
        }

        dead = hp <= 0 ? true : false;

    }


    bool ContainsMaterial(Material[] matArr, Material targetMat)
    {

        foreach(var mat in matArr)
        {
            if (mat.name.Contains(targetMat.name)) // materials get added as instances so they are never equal
                return true;
        }
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Socket") && !reescaled)
        {
            GetComponent<PlayerScaleWithBoard>().SetScale();
            reescaled = true;
        }
    }
}
