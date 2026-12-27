
using UnityEngine;

using UnityEngine.UIElements;



public class CreateSockets : MonoBehaviour
{
    //board size
    public int horBoxes;
    public int vertBoxes;

    public float scaleFactor = 10;

    //MOMENTARY FIX NOT PERMANENT
    public bool boardDone = false;

    //board gameobject
    public GameObject board;

    public GameObject socketPrefab;
    private Vector3 socketPrefabScale;

    private float scaleX;
    private float scaleZ;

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

        scaleX = (horLength / horBoxes) * scaleFactor;
        scaleZ = (vertLength / vertBoxes) * scaleFactor;

        for (int i = 0; i < horBoxes; i++)
        {
            for (int j = 0; j < vertBoxes; j++)
            {
                GameObject go = Instantiate(socketPrefab, startingPos, Quaternion.identity);
                go.transform.localScale = new Vector3(scaleX, socketPrefabScale.y, scaleZ);
                
                startingPos.z -= vertBoxLength;
            }
            startingPos.x -= horBoxLength;
            startingPos.z = startingPosZ;
        }

        boardDone = true;
    }

    public float PlayerScale()
    {
        return scaleX >= scaleZ ? scaleZ : scaleX;
    }

    private void Update()
    {
        Renderer boardRenderer = board.GetComponent<Renderer>();
        float horLength = boardRenderer.bounds.size.x;
        float vertLength = boardRenderer.bounds.size.z;

        //Debug.Log("X: " + horLength + " Z: " + vertLength);
    }
}
