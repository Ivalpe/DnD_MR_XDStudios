using UnityEngine;

public class PlayerScaleWithBoard : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //MOMENTARY FIX NOT PERMANENT
    bool changedScale = false;
    public CreateSockets cs;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //MOMENTARY FIX NOT PERMANENT
        if (!changedScale && cs.boardDone)
        {
            SetScale();
            changedScale = true;
        }
    }

    void SetScale()
    {
        float scale = cs.PlayerScale();
        this.transform.localScale = new Vector3(scale, scale, scale);
    }
}
