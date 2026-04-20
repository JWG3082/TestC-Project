using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Test14 : MonoBehaviour
{
     [SerializeField]
     List<int> a = new List<int>();
     
     private void Start()
     {
          int setNum = 0;
          int totalSum = 0;
          a.Clear();
          for (int i = 0; i < 20; i++)
          {
               setNum = Random.Range(0, 10);
               a.Add(setNum);
               totalSum += setNum;
          }    
          Debug.Log(totalSum);
     }
}
