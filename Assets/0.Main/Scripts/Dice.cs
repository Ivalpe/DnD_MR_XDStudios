using UnityEngine;

public class Dice : MonoBehaviour
{
    public GameObject diceFace1;
    public GameObject diceFace2;
    public GameObject diceFace3;
    public GameObject diceFace4;
    public GameObject diceFace5;
    public GameObject diceFace6;
    public GameObject diceFace7;
    public GameObject diceFace8;
    public GameObject diceFace9;
    public GameObject diceFace10;
    public GameObject diceFace11;
    public GameObject diceFace12;
    public GameObject diceFace13;
    public GameObject diceFace14;
    public GameObject diceFace15;
    public GameObject diceFace16;
    public GameObject diceFace17;
    public GameObject diceFace18;
    public GameObject diceFace19;
    public GameObject diceFace20;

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
        else if (result.transform.position.y < diceFace7.transform.position.y) result = diceFace7;
        else if (result.transform.position.y < diceFace8.transform.position.y) result = diceFace8;
        else if (result.transform.position.y < diceFace9.transform.position.y) result = diceFace9;
        else if (result.transform.position.y < diceFace10.transform.position.y) result = diceFace10;
        else if (result.transform.position.y < diceFace11.transform.position.y) result = diceFace11;
        else if (result.transform.position.y < diceFace12.transform.position.y) result = diceFace12;
        else if (result.transform.position.y < diceFace13.transform.position.y) result = diceFace13;
        else if (result.transform.position.y < diceFace14.transform.position.y) result = diceFace14;
        else if (result.transform.position.y < diceFace15.transform.position.y) result = diceFace15;
        else if (result.transform.position.y < diceFace16.transform.position.y) result = diceFace16;
        else if (result.transform.position.y < diceFace17.transform.position.y) result = diceFace17;
        else if (result.transform.position.y < diceFace18.transform.position.y) result = diceFace18;
        else if (result.transform.position.y < diceFace19.transform.position.y) result = diceFace19;
        else if (result.transform.position.y < diceFace20.transform.position.y) result = diceFace20;


        Debug.Log("Result." + result.name);
    }
}
