using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIWrist : MonoBehaviour
{
    [Header("Prefab dice")]
    public GameObject dice4;
    public GameObject dice6;
    public GameObject dice8;
    public GameObject dice20;
    [Space(10)]
    [Header ("Screen")]
    public GameObject screenD4;
    public GameObject screenD6;
    public GameObject screenD8;
    public GameObject screenD20;
    [Space(10)]

    [Header("Text")]
    public TMP_Text textD4;
    public TMP_Text textD6;
    public TMP_Text textD8;
    public TMP_Text textD20;
    [Space(10)]

    private int numD4 = 0;
    private int numD6 = 0;
    private int numD8 = 0;
    private int numD20 = 0;

    private float time = 0f;
    private float timer = 1f;

    private bool pressingD4 = false;
    private bool pressingD6 = false;
    private bool pressingD8 = false;
    private bool pressingD20 = false;

    private bool restD4 = false;
    private bool restD6 = false;
    private bool restD8 = false;
    private bool restD20 = false;

    // s3
    public void OnClickD4()
    {
        screenD4.SetActive(true);
        numD4 += 1;
        textD4.text = numD4.ToString();
        Debug.Log("Entro 4");
    }

    public void StartPressD4()
    {
        pressingD4 = true;
        time = 0f;
        restD4 = false;
    }

    public void EndPressD4()
    {
        if (pressingD4 && !restD4) OnClickD4();
        pressingD4 = false;
        time = 0f;
        restD4 = false;
    }

    public void QuitD4()
    {
        if (numD4 == 1)
        {
            screenD4.SetActive(false);
            numD4 = 0;
            textD4.text = "0";
        }
        else if (numD4 > 1)
        {
            numD4 -= 1;
            textD4.text = numD4.ToString();
        }
    }

    //d6
    public void OnClickD6()
    {
        screenD6.SetActive(true);
        numD6 += 1;
        textD6.text = numD6.ToString();
        Debug.Log("Entro 6");
    }

    public void StartPressD6()
    {
        pressingD6 = true;
        time = 0f;
        restD6 = false;
    }

    public void EndPressD6()
    {
        if (pressingD6 && !restD6) OnClickD6();
        pressingD6 = false;
        time = 0f;
        restD6 = false;
    }

    public void QuitD6()
    {
        if (numD6 == 1)
        {
            screenD6.SetActive(false);
            numD6 = 0;
            textD6.text = "0";
        }
        else if (numD6 > 1)
        {
            numD6 -= 1;
            textD6.text = numD6.ToString();
        }
    }

    //d8
    public void OnClickD8()
    {
        screenD8.SetActive(true);
        numD8 += 1;
        textD8.text = numD8.ToString();
        Debug.Log("Entro 8");
    }

    public void StartPressD8()
    {
        pressingD8 = true;
        time = 0f;
        restD8 = false;
    }

    public void EndPressD8()
    {
        if (pressingD8 && !restD8) OnClickD8();
        pressingD8 = false;
        time = 0f;
        restD8 = false;
    }

    public void QuitD8()
    {
        if (numD8 == 1)
        {
            screenD8.SetActive(false);
            numD8 = 0;
            textD8.text = "0";
        }
        else if (numD8 > 1)
        {
            numD8 -= 1;
            textD8.text = numD8.ToString();
        }
    }

    //d20
    public void OnClickD20()
    {
        screenD20.SetActive(true);
        numD20 += 1;
        textD20.text = numD20.ToString();
        Debug.Log("Entro 20");
    }

    public void StartPressD20()
    {
        pressingD20 = true;
        time = 0f;
        restD20 = false;
    }

    public void EndPressD20()
    {
        if (pressingD20 && !restD20) OnClickD20();
        pressingD20 = false;
        time = 0f;
        restD20 = false;
    }

    public void QuitD20()
    {
        if (numD20 == 1)
        {
            screenD20.SetActive(false);
            numD20 = 0;
            textD20.text = "0";
        }
        else if (numD20 > 1)
        {
            numD20 -= 1;
            textD20.text = numD20.ToString();
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        //D4
        if (pressingD4 || Keyboard.current.digit4Key.isPressed)
        {
            time += Time.deltaTime;
            if (time >= timer)
            {
                QuitD4();
                restD4 = true;
                time = 0f;
            }
        }
        else if (Keyboard.current.digit4Key.wasReleasedThisFrame)
        {
            if (!restD4) OnClickD4();
            time = 0f;
            restD4 = false;
        }

        //D6
        if (pressingD6 || Keyboard.current.digit6Key.isPressed)
        {
            time += Time.deltaTime;
            if (time >= timer)
            {
                QuitD6();
                restD6 = true;
                time = 0f;
            }
        }
        else if (Keyboard.current.digit6Key.wasReleasedThisFrame)
        {
            if (!restD6) OnClickD6();
            time = 0f;
            restD6 = false;
        }

        //d8
        if (pressingD8 || Keyboard.current.digit8Key.isPressed)
        {
            time += Time.deltaTime;
            if (time >= timer)
            {
                QuitD8();
                restD8 = true;
                time = 0f;
            }
        }
        else if (Keyboard.current.digit8Key.wasReleasedThisFrame)
        {
            if (!restD8) OnClickD8();
            time = 0f;
            restD8 = false;
        }

        //D20
        if (pressingD20 || Keyboard.current.digit0Key.isPressed)
        {
            time += Time.deltaTime;
            if (time >= timer)
            {
                QuitD20();
                restD20 = true;
                time = 0f;
            }
        }
        else if (Keyboard.current.digit0Key.wasReleasedThisFrame)
        {
            if (!restD20) OnClickD20();
            time = 0f;
            restD20 = false;
        }

        if (Keyboard.current.digit9Key.wasPressedThisFrame)
        {
            if (numD4 > 0)
            {
                int i = 1;
                while (i <= numD4)
                {
                    Instantiate(dice4, new Vector3(0*1.5f, 0, 0), Quaternion.identity);
                    i++;
                }
            }

            if (numD6 > 0)
            {
                int i = 1;
                while (i <= numD6)
                {
                    Instantiate(dice6, new Vector3(0 * 1.5f, 0, 0), Quaternion.identity);
                    i++;
                }
            }
            if (numD8 > 0)
            {
                int i = 1;
                while (i <= numD8)
                {
                    Instantiate(dice8, new Vector3(0 * 1.5f, 0, 0), Quaternion.identity);
                    i++;
                }
            }
            if (numD20 > 0)
            {
                int i = 1;
                while (i <= numD20)
                {
                    Instantiate(dice20, new Vector3(0 * 1.5f, 0, 0), Quaternion.identity);
                    i++;
                }
            }
        }
    }
}
