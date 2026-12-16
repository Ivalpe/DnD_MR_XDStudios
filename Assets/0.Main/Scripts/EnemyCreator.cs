using Meta.WitAi;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCreator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Sprite[] enemyIcons;
    public GameObject[] enemyPrefabs;
    Dictionary<Sprite, GameObject> enemies;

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

        for (int i = 0; i < enemyIcons.Length; i++)
        {
            GameObject enemyImgObj = new GameObject(enemyIcons[i].name.ToLower());
            enemyImgObj.transform.SetParent(transform);

            Image enemyImg = enemyImgObj.AddComponent<Image>();
            enemyImg.sprite = enemyIcons[i];
           
            Outline imgOutline = enemyImgObj.AddComponent<Outline>();
            imgOutline.effectColor = Color.orange;
            imgOutline.effectDistance.Set(5, 5);
            imgOutline.enabled = false;

            enemies.Add(enemyIcons[i], enemyPrefabs[i]);

            Button enemyButton = enemyImgObj.AddComponent<Button>();
            enemyButton.onClick.AddListener(() => SelectEnemy(enemyImgObj));

            
            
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
        
    }
}
