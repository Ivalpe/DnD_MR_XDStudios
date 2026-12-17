using System.Collections.Specialized;
using UnityEngine;

public class EnemyFigure : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int hp = 10;
    public string name = "";

    [SerializeField] Vector3 targetRot = Vector3.up;

    bool firstGrab = false;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!firstGrab && !rb.useGravity)
        {
            transform.Rotate(targetRot);
        }
    }

    public void OnRelease()
    {
        if (!firstGrab)
        {
            firstGrab = true;
            rb.useGravity = true;
            transform.SetParent(null);
        }
    }
}
