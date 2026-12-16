using Unity.XR.CoreUtils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class PlayerFigure : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int hp = 10;

    bool dead = false;
    Canvas lifeEditor;
    Renderer rend;

    List<Material> playerFigureMats = new List<Material>();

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

        if(lifeEditor.isActiveAndEnabled) lifeEditor.gameObject.GetComponentInChildren<TMP_InputField>(true).text = hp.ToString();

        if (dead)
        {
            rend.AddMaterial(deadMaterial);
        }
        else
        {
            if (rend.materials.Contains(deadMaterial))
                rend.SetMaterials(playerFigureMats);
        }

        dead = hp == 0 ? true : false;

    }
}
