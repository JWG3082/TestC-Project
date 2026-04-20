using System;
using System.Collections;
using UnityEngine;

public class CountDown : MonoBehaviour
{
    public delegate void Event();
    public static Event _event;
    public static ConfigureResult result;

    private void Awake()
    {
        //_event = CountDownEnd;
        result = GetComponent<ConfigureResult>();
    }

    public static IEnumerator StartCountDown(int num)
    {
        for (int i = num; i > 0; i--)
        {
            result.texts[5].text = i.ToString();
            yield return new WaitForSeconds(1f);
            if (i == 1)
            {
                if (_event != null)
                {
                    _event.Invoke();
                }
            }
        }
    }

    public void CountDownEnd()
    {
        Debug.Log("CountDownEnd");     
    }
}
