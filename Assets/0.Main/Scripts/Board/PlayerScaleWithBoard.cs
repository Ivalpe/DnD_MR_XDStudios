using UnityEngine;

public class PlayerScaleWithBoard : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //MOMENTARY FIX NOT PERMANENT
    bool changedScale = false;
    CreateSockets cs;
    void Start()
    {
        cs = GameObject.FindAnyObjectByType<CreateSockets>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!cs) 
            cs = GameObject.FindAnyObjectByType<CreateSockets>();

        if (!cs) return;
        ////MOMENTARY FIX NOT PERMANENT
        //if (!changedScale && cs.boardDone)
        //{
        //    SetScale();
        //    changedScale = true;
        //}
    }

    public void SetScale()
    {
        float scale = cs.PlayerScale();
        this.transform.localScale = new Vector3(scale, scale, scale);
    }
}
