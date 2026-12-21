using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;
using System.Linq;
using TMPro;



public class UIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Sprite[] mapList;
    [SerializeField] GameObject[] playerPrefabs, creaturePrefabs;
    [SerializeField] GameObject dMPanel, enemyConfigPanel, mapSelectionPanel, bookPanel, boardObj;
    [SerializeField] GameObject alterLifeBt, doneBt, bookBt;
    [SerializeField] Material customOutlineMat;

   // GameObject lastSelectedCanvas = null;

    List<GameObject> activeFigures = new List<GameObject>();
    int prevPlayerCount = 0;
    [HideInInspector] public bool alteringLife = false;

    void Start()
    {
        List<GameObject> selectableMaps = new List<GameObject>();

        GameObject scrollviewContent = mapSelectionPanel.GetComponentInChildren<ScrollRect>(true).content.gameObject;

        float scrollViewHeight = 0;

        if (scrollviewContent.transform.childCount > 0)
        {
            foreach (Transform child in scrollviewContent.transform)
            {
                Destroy(child.gameObject);
            }
        }

        foreach (var map in mapList)
        {
            GameObject mapImgObj = new GameObject(map.name.ToLower());
            mapImgObj.transform.SetParent(scrollviewContent.transform);
            
            mapImgObj.transform.localScale = Vector3.one;
            
   
            Image mapImg = mapImgObj.AddComponent<Image>();
            //mapImg.preserveAspect = true;
            mapImg.rectTransform.sizeDelta = new Vector2(300, 150);
            mapImg.GetComponent<RectTransform>().localPosition = Vector3.zero;
            mapImg.sprite = map;

            Button mapButton = mapImgObj.AddComponent<Button>();
            mapButton.image = mapImg;

            // "()" means the OnClick() method requires no arguments
            mapButton.onClick.AddListener(() => SetBoardImage(mapImg.sprite));
            
            selectableMaps.Add(mapImgObj);
            scrollViewHeight += (mapImg.rectTransform.sizeDelta.y + mapImg.GetComponentInParent<VerticalLayoutGroup>(true).spacing);

            if (map == mapList[0]) scrollViewHeight += mapImg.GetComponentInParent<VerticalLayoutGroup>(true).padding.top;
        }

        
        RectTransform scrollviewRect = scrollviewContent.GetComponentInChildren<RectTransform>(true);
        scrollviewRect.sizeDelta = new Vector2(0, scrollViewHeight);

        enemyConfigPanel.SetActive(false);
        mapSelectionPanel.SetActive(false);
        bookPanel.SetActive(false);
        alterLifeBt.SetActive(true);
        doneBt.SetActive(false);

        SetPlayerOutlineSize(0);
    }

    // Update is called once per frame
    void Update()
    {
        //if (activeFigures.Count == 0 || prevPlayerCount != activeFigures.Count)
        //{
        //    SetPlayerOutlineSize(0);
        //    prevPlayerCount = activeFigures.Count;
        //}
    }

    void SetPlayerOutlineSize(float size)
    {
        if (size > 1.2f) size = 1.2f;
        if (size < 0) size = 0;


        activeFigures = GameObject.FindGameObjectsWithTag("Figurine").ToList();
        foreach (var p in activeFigures)
        {
            List<Material> figureMats = new List<Material>();
            p.GetComponent<Renderer>().GetMaterials(figureMats);

            foreach(var mat in figureMats)
            {
                if (mat.shader == customOutlineMat.shader)
                {
                    mat.SetFloat("_outline_scale", size);
                }
            }
            
        }
    }

    void SetPlayerLifeEditorVisibility(bool visible)
    {
        activeFigures = GameObject.FindGameObjectsWithTag("Figurine").ToList();

        foreach (var player in activeFigures)
        {
            player.GetComponentInChildren<Canvas>(true).gameObject.SetActive(visible);
            
        }
    }
    public void OnEnemyConfig()
    {
        enemyConfigPanel.SetActive(true);
        SetButtonInteractivity(dMPanel.gameObject.GetComponentsInChildren<Button>(false), false);

    }

    public void OnEnemyConfigExit()
    {
        enemyConfigPanel.SetActive(false);
        SetButtonInteractivity(dMPanel.gameObject.GetComponentsInChildren<Button>(true), true);
    }

    public void OnSelectMap()
    {
        enemyConfigPanel.SetActive(false);
        SetButtonInteractivity(dMPanel.gameObject.GetComponentsInChildren<Button>(false), false);

        SetPlayerOutlineSize(0);
        mapSelectionPanel.SetActive(true);
        
    }
    public void OnSelectMapExit()
    {

        mapSelectionPanel.SetActive(false);
        SetButtonInteractivity(dMPanel.gameObject.GetComponentsInChildren<Button>(true), true);
        

    }
    public void OnLifeAlter()
    {
        //SetPlayerLifeEditorVisibility(true);
        alteringLife = true;
        enemyConfigPanel.SetActive(false);
        mapSelectionPanel.SetActive(false);
        alterLifeBt.SetActive(false);
        

        SetButtonInteractivity(dMPanel.GetComponentsInChildren<Button>(false), false);
        doneBt.SetActive(true);



        SetPlayerOutlineSize(1.2f);
           
    }

    public void OnLifeAlterExit()
    {
        alteringLife = false;
        doneBt.SetActive(false);
        alterLifeBt.SetActive(true);
        SetButtonInteractivity(dMPanel.GetComponentsInChildren<Button>(true), true);
        
        
        

        SetPlayerLifeEditorVisibility(false);
        SetPlayerOutlineSize(0);
    }

    void SetButtonInteractivity(Button[] btArr, bool interactable)
    {
        foreach(Button bt in btArr)
        {
            bt.interactable = interactable;
        }
    }

    public void OnFigureSelected(GameObject figure)
    {
        if (!alteringLife) return;

        SetPlayerLifeEditorVisibility(false);
        foreach(var player in activeFigures)
        {
            if(figure == player.gameObject)
            {
                figure.GetComponentInChildren<Canvas>(true).gameObject.SetActive(true);
            }
        }
    }

    void SetBoardImage(Sprite spr)
    {
        boardObj.GetComponent<Renderer>().material.SetTexture("_BaseMap", spr.texture);
    }

    public void OnAddLife(GameObject figure)
    {
        figure.GetComponent<PlayerFigure>().hp++;
        
    }

    public void OnToggleBook()
    {
        bookPanel.SetActive(!bookPanel.activeSelf);

        SetButtonInteractivity(dMPanel.GetComponentsInChildren<Button>(true), !bookPanel.activeSelf);
        bookBt.GetComponent<Button>().interactable = true;

        bookBt.GetComponentInChildren<TextMeshProUGUI>().text = bookPanel.activeSelf? "Close Book" : "Open Book";

    }

    public void OnExitBook()
    {
        bookPanel.SetActive(false);
    }

    public void OnSubtractLife(GameObject figure)
    {
        
        if(figure.GetComponent<PlayerFigure>().hp > 0) figure.GetComponent<PlayerFigure>().hp--;
        
    }

}
