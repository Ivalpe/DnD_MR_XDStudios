using UnityEngine;
using UnityEngine.Assertions.Must;

public class CreateSockets : MonoBehaviour
{
    //board size
    public int horBoxes;
    public int vertBoxes;

    //board gameobject
    public GameObject board;

    public GameObject socketPrefab;
    private Vector3 socketPrefabScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        socketPrefabScale = socketPrefab.transform.localScale;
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

        startingPos.x -= horBoxLength / 2;
        startingPos.z -= vertBoxLength / 2;

        float startingPosX = startingPos.x;
        float startingPosZ = startingPos.z;

        int x = 0;

        for (int i = 0; i < horBoxes; i++)
        {
            for (int j = 0; j < vertBoxes; j++)
            {
                GameObject go = Instantiate(socketPrefab, startingPos, Quaternion.identity);
                go.transform.localScale = new Vector3((horLength / horBoxes) / 2, socketPrefabScale.y, (vertLength / vertBoxes) / 2);
                
                startingPos.z -= vertBoxLength;
            }
            startingPos.x -= horBoxLength;
            startingPos.z = startingPosZ;
        }
    }

    //private void Update()
    //{
    //    Renderer boardRenderer = board.GetComponent<Renderer>();
    //    float horLength = boardRenderer.bounds.size.x;
    //    float vertLength = boardRenderer.bounds.size.z;

    //    Debug.Log("X: " + horLength + " Z: " + vertLength);
    //}
}
