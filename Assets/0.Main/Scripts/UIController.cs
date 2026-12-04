using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.XR.CoreUtils;


public class UIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Sprite[] mapList;
    [SerializeField] GameObject enemyConfigPanel, mapSelectionPanel, boardObj;

    void Start()
    {
        List<GameObject> selectableMaps = new List<GameObject>();

        GameObject scrollviewContent = mapSelectionPanel.GetComponentInChildren<ScrollRect>().content.gameObject;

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
            scrollViewHeight += (mapImg.rectTransform.sizeDelta.y + mapImg.GetComponentInParent<VerticalLayoutGroup>().spacing);

            if (map == mapList[0]) scrollViewHeight += mapImg.GetComponentInParent<VerticalLayoutGroup>().padding.top;
        }

        
        RectTransform scrollviewRect = scrollviewContent.GetComponentInChildren<RectTransform>();
        scrollviewRect.sizeDelta = new Vector2(0, scrollViewHeight);
    }

    // Update is called once per frame
    void Update()
    {
        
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
        mapSelectionPanel.SetActive(true);


    }
    public void OnSelectMapExit()
    {

        mapSelectionPanel.SetActive(false);
        
    }
    public void OnLifeAlter()
    {

    }

    void SetBoardImage(Sprite spr)
    {
        //Debug.Log("clicked on " + spr.name);
        boardObj.GetComponent<Renderer>().material.SetTexture("_BaseMap", spr.texture);
    }

}
