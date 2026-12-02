using UnityEngine;

public class CreateSockets : MonoBehaviour
{
    //board size
    public int horBoxes = 20;
    public int vertBoxes = 20;

    //board gameobject
    public GameObject board;

    public GameObject socketPrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateBoardSockets();
    }

    public void CreateBoardSockets()
    {
        Renderer boardRenderer = board.GetComponent<Renderer>();
        float horLength = boardRenderer.bounds.size.x;
        float vertLength = boardRenderer.bounds.size.z;

        float horBoxLength = horLength / horBoxes;
        float vertBoxLength = vertLength / vertBoxes;

        Vector3 startingPos = board.GetComponent<Transform>().position;
        startingPos.x += horLength / 2;
        startingPos.z += vertLength / 2;
        startingPos.y += boardRenderer.bounds.size.y / 2;

        Instantiate(socketPrefab, startingPos, Quaternion.identity);

    }

    //private void Update()
    //{
    //    Renderer boardRenderer = board.GetComponent<Renderer>();
    //    float horLength = boardRenderer.bounds.size.x;
    //    float vertLength = boardRenderer.bounds.size.z;

    //    Debug.Log("X: " + horLength + " Z: " + vertLength);
    //}
}
