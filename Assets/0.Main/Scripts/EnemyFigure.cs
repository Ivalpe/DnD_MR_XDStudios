using System.Collections.Generic;
using System.Collections.Specialized;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.UI;

public class EnemyFigure : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    public int hp = 10;
    public string name = "";

    bool dead = false;
    Canvas lifeEditor;
    Renderer rend;

    [SerializeField] UnityEngine.UI.Button upArrow, downArrow;

    [SerializeField] Vector3 targetRot = Vector3.up;

    bool firstGrab = false;

    [SerializeField] Material deadMaterial;

    List<Material> enemyFigureMats = new List<Material>();

    Rigidbody rb;

    private void OnEnable()
    {
        
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lifeEditor = GetComponentInChildren<Canvas>(true);
        lifeEditor.gameObject.SetActive(false);
        rend = GetComponent<Renderer>();
        if (rend)
        {
            enemyFigureMats.Clear();
            rend.GetMaterials(enemyFigureMats);
        }


    }

    // Update is called once per frame
    void Update()
    {


        if (!firstGrab && !rb.useGravity)
        {
            transform.Rotate(targetRot);
        }


        if (lifeEditor.isActiveAndEnabled) lifeEditor.gameObject.GetComponentInChildren<TMP_InputField>(true).text = hp.ToString();

        if (dead)
        {
            if (!ContainsMaterial(rend.materials, deadMaterial))
                rend.AddMaterial(deadMaterial);
        }
        else
        {
            if (ContainsMaterial(rend.materials, deadMaterial))
                rend.SetMaterials(enemyFigureMats);
        }

        dead = hp <= 0 ? true : false;

    }


    //public void AddButtonListeners()
    //{
    //    upArrow.onClick.AddListener(AddLife);
    //    downArrow.onClick.AddListener(SubtractLife);
    //}
    public void AddLife()
    {
        hp++;
    }

    public void SubtractLife()
    {
        hp--;
        if (hp < 0) hp = 0;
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

    bool ContainsMaterial(Material[] matArr, Material targetMat)
    {

        foreach (var mat in matArr)
        {
            if (mat.name.Contains(targetMat.name)) // materials get added as instances so they are never equal
                return true;
        }
        return false;
    }
}
