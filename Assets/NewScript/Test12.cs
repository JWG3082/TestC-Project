using UnityEngine;
using System.Collections;

public class Test12 : MonoBehaviour
{
    bool isGameOver = false;

    void Start()
    {
        StartCoroutine(TestCoroutine());
        Invoke("Bark", 2f);
        Invoke("Screem", 5f);
        InvokeRepeating("WhatTimeIs", 1f, 1f);
    }

    void Bark()
    {
        Debug.Log("멍멍");
    }

    void Screem()
    {
        Debug.Log("으악");
    }

    void WhatTimeIs()
    {
        Debug.Log(System.DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));
    }

    IEnumerator TestCoroutine()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("야옹");
        yield return new WaitForSeconds(1f);
        Debug.Log("어흥");
        while (!isGameOver)
        {
            //Debug.Log(System.DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));
            Debug.Log("얍");
            yield return new WaitForSeconds(0.5f);
        }
    }
}