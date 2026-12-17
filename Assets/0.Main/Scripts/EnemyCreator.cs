using Meta.WitAi;
using Oculus.Platform;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCreator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Sprite[] enemyIcons;
    public GameObject[] enemyPrefabs;
    Dictionary<Sprite, GameObject> enemies = new Dictionary<Sprite, GameObject>();

    public Transform figurineSpawn;

    public class Enemy {
        public string name;
        public GameObject mesh;
        public float life;
    }

    Enemy enemyToSpawn = new Enemy();
    
    void Start()
    {
        List<GameObject> selectableEnemies = new List<GameObject>();

        GameObject scrollviewContent = GetComponentInChildren<ScrollRect>(true).content.gameObject;

        float scrollViewWidth = 0;

        if (scrollviewContent.transform.childCount > 0)
        {
            foreach (Transform child in scrollviewContent.transform)
            {
                Destroy(child.gameObject);
            }
        }

        if (enemyIcons.Length == enemyPrefabs.Length)
        {
            for (int i = 0; i < enemyIcons.Length; i++)
            {
                GameObject enemyImgObj = new GameObject(enemyIcons[i].name.ToLower());
                enemyImgObj.transform.SetParent(scrollviewContent.transform);

                Image enemyImg = enemyImgObj.AddComponent<Image>();
                enemyImg.rectTransform.sizeDelta = new Vector2(150, 150);
                enemyImg.GetComponent<RectTransform>().localPosition = Vector3.zero;
                enemyImg.GetComponent<RectTransform>().localScale = Vector3.one;
                enemyImg.sprite = enemyIcons[i];

                Outline imgOutline = enemyImgObj.AddComponent<Outline>();
                imgOutline.effectColor = Color.orange;
                imgOutline.effectDistance = new Vector2(5.0f, 5.0f);
                imgOutline.enabled = false;

                enemies.Add(enemyIcons[i], enemyPrefabs[i]);

                Button enemyButton = enemyImgObj.AddComponent<Button>();
                enemyButton.onClick.AddListener(() => SelectEnemy(enemyImgObj));

                //scrollViewWidth += enemyImg.rectTransform.sizeDelta.x + enemyImg.GetComponentInParent<HorizontalLayoutGroup>().spacing;

                //if (enemyIcons[i] == enemyIcons[0]) scrollViewWidth += enemyImg.GetComponentInParent<HorizontalLayoutGroup>(true).padding.left;

            }
            //RectTransform scrollviewRect = scrollviewContent.GetComponent<RectTransform>();
            //scrollviewRect.sizeDelta = new Vector2(scrollViewWidth, 0);

        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectEnemy(GameObject enemyImgObj)
    {
        foreach(var outline in GetComponentsInChildren<Outline>(true))
        {
            outline.enabled = false;
        }
        enemyImgObj.GetComponent<Outline>().enabled = true;

        enemyToSpawn.name = enemyImgObj.name;
        enemies.TryGetValue(enemyImgObj.GetComponent<Image>().sprite, out enemyToSpawn.mesh); 
        
    }

    public void OnEnemySpawn()
    {
        GameObject spawnedEnemy = Instantiate(enemyToSpawn.mesh, figurineSpawn);
        spawnedEnemy.transform.localPosition = Vector3.zero;
        spawnedEnemy.GetComponent<Rigidbody>().useGravity = false;
        
    }
}
