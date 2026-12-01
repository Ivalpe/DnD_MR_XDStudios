using UnityEngine;

public class Dice : MonoBehaviour
{
    public GameObject diceFace1;
    public GameObject diceFace2;
    public GameObject diceFace3;
    public GameObject diceFace4;
    public GameObject diceFace5;
    public GameObject diceFace6;

    private GameObject result;
  
    void Start()
    {
         result = diceFace1;
    }

    // Update is called once per frame
    void Update()
    {
        if (result.transform.position.y < diceFace2.transform.position.y) result = diceFace2;
        else if (result.transform.position.y < diceFace1.transform.position.y) result = diceFace1;
        else if (result.transform.position.y < diceFace3.transform.position.y) result = diceFace3;
        else if (result.transform.position.y < diceFace4.transform.position.y) result = diceFace4;
        else if (result.transform.position.y < diceFace5.transform.position.y) result = diceFace5;
        else if (result.transform.position.y < diceFace6.transform.position.y) result = diceFace6;

        Debug.Log("Result." + result.name);
    }
}
