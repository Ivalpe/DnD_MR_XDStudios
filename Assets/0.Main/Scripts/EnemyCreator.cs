using Meta.WitAi;
using Oculus.Interaction;
using Oculus.Platform;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class EnemyCreator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Sprite[] enemyIcons;
    public Mesh[] enemyMeshes;
    public GameObject enemyPrefab;
    Dictionary<Sprite, Mesh> enemies = new Dictionary<Sprite, Mesh>();

    UIController uiScript;

    TMP_InputField lifeField;

    public Transform figurineSpawn;

    public class Enemy {
        public string name;
        public Mesh mesh;
        public int life = 0;
    }

    Enemy enemyToSpawn = new Enemy();
    
    void Start()
    {
        uiScript = FindAnyObjectByType<UIController>();

        List<GameObject> selectableEnemies = new List<GameObject>();

        GameObject scrollviewContent = GetComponentInChildren<ScrollRect>(true).content.gameObject;

        lifeField = GetComponentInChildren<TMP_InputField>();

        float scrollViewWidth = 0;

        if (scrollviewContent.transform.childCount > 0)
        {
            foreach (Transform child in scrollviewContent.transform)
            {
                Destroy(child.gameObject);
            }
        }

        if (enemyIcons.Length == enemyMeshes.Length)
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

                enemies.Add(enemyIcons[i], enemyMeshes[i]);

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
        lifeField.text = enemyToSpawn.life.ToString();
    }

    public void AddLife()
    {
        enemyToSpawn.life++;

    }

    public void SubtractLife()
    {
        enemyToSpawn.life--;
        if (enemyToSpawn.life <= 0) enemyToSpawn.life = 0;
    }

    public void SelectEnemy(GameObject enemyImgObj)
    {
        foreach(var outline in GetComponentsInChildren<Outline>(true))
        {
            outline.enabled = false;
        }
        enemyImgObj.GetComponent<Outline>().enabled = true;

        enemyToSpawn.name = enemyImgObj.name;
        int.TryParse(lifeField.text, out enemyToSpawn.life);
        

        enemies.TryGetValue(enemyImgObj.GetComponent<Image>().sprite, out enemyToSpawn.mesh); 
        
    }

    public void OnEnemySpawn()
    {
        
        GameObject spawnedEnemy = Instantiate(enemyPrefab, figurineSpawn);
        spawnedEnemy.name = enemyPrefab.name;
        spawnedEnemy.GetComponent<MeshFilter>().mesh = enemyToSpawn.mesh;
        spawnedEnemy.transform.localPosition = Vector3.zero;
        BoxCollider enemyCol = spawnedEnemy.AddComponent<BoxCollider>();
        XRGrabInteractable interactable = spawnedEnemy.GetComponent<XRGrabInteractable>();
        interactable.activated.AddListener((args) => uiScript.OnFigureSelected(spawnedEnemy));
        XRInteractionManager manager = GameObject.FindAnyObjectByType<XRInteractionManager>(FindObjectsInactive.Include);
        var ixr = (IXRInteractable)interactable; 
        manager.UnregisterInteractable(ixr);
        interactable.colliders.Add(enemyCol);
        manager.RegisterInteractable(ixr);
        spawnedEnemy.GetComponent<Rigidbody>().useGravity = false;
        spawnedEnemy.GetComponent<EnemyFigure>().hp = enemyToSpawn.life;
        spawnedEnemy.GetComponent<EnemyFigure>().name = enemyToSpawn.name;
        

        uiScript.OnEnemyConfigExit();
    }
}
