using System;
using NUnit.Framework.Internal;
using UnityEngine;

public class Sample : MonoBehaviour
{
    void Awake()
    {
        CountDown._event += CountDownFinish;
    }

    void Start()
    {
        StartCoroutine(CountDown.StartCountDown(5));
    }
     
    void CountDownFinish()
    {
        Debug.Log("CountDownFinish");
    }
}