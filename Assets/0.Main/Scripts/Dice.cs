
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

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
    private XRGrabInteractable interactable;
    private Rigidbody rb;

    private bool waitResult = false;
    private bool floorcollision = false;
    private float waitTime = 0f;

    public int numdice = -1;

    private void Awake()
    {
        interactable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        result = diceFace1;
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(Grab);
        interactable.selectExited.AddListener(UnGrab);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(Grab);
        interactable.selectExited.RemoveListener(UnGrab);
    }

    public void Grab(SelectEnterEventArgs args)
    {
        waitResult = false;
        waitTime = 0f;
    }

    public void UnGrab(SelectExitEventArgs args)
    {
        waitResult = true;
        waitTime = 0f;
    }

    
    private void OnCollisionStay(Collision collision)
    {
        floorcollision = true;
    }

    
    private void OnCollisionExit(Collision collision)
    {
        floorcollision = false;
        waitTime = 0f;
    }

    private void Update()
    {
        
        if (!waitResult || !floorcollision) return;

       
        if (rb.linearVelocity.sqrMagnitude < 0.001f && rb.angularVelocity.sqrMagnitude < 0.001f)
        {
            waitTime += Time.deltaTime;

            if (waitTime >= 0.5f)
            {
                ResultDice();
                waitResult = false;
            }
        }
        else
        {
            waitTime = 0f;
        }
    }

    private void ResultDice()
    {
        result = diceFace1;

        if (numdice >= 4)
        {
            if (result.transform.position.y < diceFace2.transform.position.y) result = diceFace2;
            if (result.transform.position.y < diceFace3.transform.position.y) result = diceFace3;
            if (result.transform.position.y < diceFace4.transform.position.y) result = diceFace4;
        }
        if (numdice >= 6)
        {
            if (result.transform.position.y < diceFace5.transform.position.y) result = diceFace5;
            if (result.transform.position.y < diceFace6.transform.position.y) result = diceFace6;
        }

        if (numdice >= 8)
        {
            if (result.transform.position.y < diceFace7.transform.position.y) result = diceFace7;
            if (result.transform.position.y < diceFace8.transform.position.y) result = diceFace8;
        }
        if (numdice >=9)
        {
            if (result.transform.position.y < diceFace9.transform.position.y) result = diceFace9;
            if (result.transform.position.y < diceFace10.transform.position.y) result = diceFace10;
            if (result.transform.position.y < diceFace11.transform.position.y) result = diceFace11;
            if (result.transform.position.y < diceFace12.transform.position.y) result = diceFace12;
            if (result.transform.position.y < diceFace13.transform.position.y) result = diceFace13;
            if (result.transform.position.y < diceFace14.transform.position.y) result = diceFace14;
            if (result.transform.position.y < diceFace15.transform.position.y) result = diceFace15;
            if (result.transform.position.y < diceFace16.transform.position.y) result = diceFace16;
            if (result.transform.position.y < diceFace17.transform.position.y) result = diceFace17;
            if (result.transform.position.y < diceFace18.transform.position.y) result = diceFace18;
            if (result.transform.position.y < diceFace19.transform.position.y) result = diceFace19;
            if (result.transform.position.y < diceFace20.transform.position.y) result = diceFace20;
        }
       
      
      

        Debug.Log("Final result: " + result.name);
    }

    public string diceResult()
    {
        return result.name;
    }
}