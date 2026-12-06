using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;
using System.Linq;
using ITISKIRUHERE;


public class UIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Sprite[] mapList;
    [SerializeField] GameObject[] playerPrefabs, creaturePrefabs;
    [SerializeField] GameObject enemyConfigPanel, mapSelectionPanel, boardObj;

    [SerializeField] Material customOutlineMat;

   // GameObject lastSelectedCanvas = null;

    List<PlayerFigure> activePlayers = new List<PlayerFigure>();
    int prevPlayerCount = 0;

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

        //SetPlayerOutlineWidth(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (activePlayers.Count == 0 || prevPlayerCount != activePlayers.Count)
        {
            SetPlayerOutlineSize(0);
            prevPlayerCount = activePlayers.Count;
        }


        //if (Pointer.current.IsPressed())
        //{
        //    Vector2 mousePos = Pointer.current.position.value;
        //    Ray ray = Camera.main.ScreenPointToRay(mousePos);

        //    if(Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit))
        //    {
        //        if (hit.collider.gameObject.TryGetComponent<PlayerFigure>(out PlayerFigure fig))
        //        {
        //            SetPlayerLifeEditorVisibility(false);
        //            fig.GetComponentInChildren<Canvas>(true).gameObject.SetActive(true);
                    
        //        }
        //    }
        //}
    }

    void SetPlayerOutlineSize(float size)
    {
        if (size > 1.2f) size = 1.2f;
        if (size < 0) size = 0;

        
        activePlayers = Object.FindObjectsByType<PlayerFigure>(FindObjectsSortMode.None).ToList();
        foreach (var p in activePlayers)
        {
            List<Material> playerMats = new List<Material>();
            p.GetComponent<Renderer>().GetMaterials(playerMats);

            foreach(var mat in playerMats)
            if (mat.shader == customOutlineMat.shader)
            {
                mat.SetFloat("_outline_scale", size);
            }
        }
    }

    void SetPlayerLifeEditorVisibility(bool visible)
    {
        activePlayers = Object.FindObjectsByType<PlayerFigure>(FindObjectsSortMode.None).ToList();

        foreach (var player in activePlayers)
        {
            player.GetComponentInChildren<Canvas>(true).gameObject.SetActive(visible);
            
        }
    }
    public void OnEnemyConfig()
    {
        enemyConfigPanel.SetActive(true);
        
    }

    public void OnEnemyConfigExit()
    {
        enemyConfigPanel.SetActive(false);
    }

    public void OnSelectMap()
    {
        enemyConfigPanel.SetActive(false);
        SetPlayerOutlineSize(0);
        mapSelectionPanel.SetActive(true);
        
    }
    public void OnSelectMapExit()
    {

        mapSelectionPanel.SetActive(false);
        

    }
    public void OnLifeAlter()
    {
        //SetPlayerLifeEditorVisibility(true);
        enemyConfigPanel.SetActive(false);
        mapSelectionPanel.SetActive(false);
        SetPlayerOutlineSize(1.2f);
           
    }

    public void OnLifeAlterExit()
    {

        SetPlayerLifeEditorVisibility(false);
        SetPlayerOutlineSize(0);
    }

    public void OnFigureSelected(GameObject figure)
    {
        SetPlayerLifeEditorVisibility(false);
        foreach(var player in activePlayers)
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

    public void OnSubtractLife(GameObject figure)
    {
        figure.GetComponent<PlayerFigure>().hp--;
    }

}
