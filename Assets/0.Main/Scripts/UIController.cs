using UnityEngine;

public class UIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Texture2D[] mapList;
    [SerializeField] GameObject enemyConfigPanel, mapSelectionPanel;
    void Start()
    {
        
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
        enemyConfigPanel.SetActive(true);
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

}
