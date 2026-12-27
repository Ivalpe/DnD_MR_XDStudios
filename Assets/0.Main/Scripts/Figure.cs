using System.Collections.Generic;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;

public class Figure : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    int idx = 0;

    public string _name = "";

    public int hp = 10;

    bool dead = false;
    protected Canvas lifeEditor;
    protected Renderer rend;

    protected List<Material> figureMats = new List<Material>();

    protected AudioSource pieceSource;
    public AudioClip[] boardTaps;

    [SerializeField] Material deadMaterial;
    void Start()
    {
        lifeEditor = GetComponentInChildren<Canvas>(true);
        lifeEditor.gameObject.SetActive(false);
        rend = GetComponent<Renderer>();
        if (rend)
        {
            figureMats.Clear();
            rend.GetMaterials(figureMats);
        }

        //pieceSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {


        if (lifeEditor.isActiveAndEnabled) lifeEditor.gameObject.GetComponentInChildren<TMP_InputField>(true).text = hp.ToString();

        if (dead)
        {
            if (!ContainsMaterial(rend.materials, deadMaterial))
                rend.AddMaterial(deadMaterial);
        }
        else
        {
            if (ContainsMaterial(rend.materials, deadMaterial))
                rend.SetMaterials(figureMats);
        }

        dead = hp <= 0 ? true : false;

    }

    public void AddLife()
    {
        
        hp++;
    }

    public void SubtractLife()
    {
        hp--;
        if (hp < 0) hp = 0;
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

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Board"))
        {
            pieceSource.pitch = Random.Range(0.5f, 1.2f);
            pieceSource.volume = Random.Range(0.5f, 1.1f);
            pieceSource.PlayOneShot(boardTaps[Random.Range(0, boardTaps.Length)]);
        }
    }





}
