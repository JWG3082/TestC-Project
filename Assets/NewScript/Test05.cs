using System;
using UnityEngine;

public class Test05 : MonoBehaviour
{
   public int s = 0;
   private int sum = 0;
   string x = "";

   private void Start()
   {
      // while
      // while (s <= 100)
      // {
      //    sum = sum+s;
      //    s++;
      //    if (s % 2 == 1)
      //    {
      //       Debug.Log(s);
      //    }
      // }
      
      // Do While문
      // do
      // {
      //    sum = sum + s;
      //    s++;
      //    if (s % 3 == 0)
      //    {
      //       Debug.Log(s);
      //    }
      // } while (s <= 100);
      
      // for 문
      for (int i = 1; i <= 100; i++)
      {
         sum = sum + i;
         if (i % 3 == 0)
         {
            continue;
         }
         Debug.Log(i);
      }
      Debug.Log(sum);
      // for 문
      // for (int i = 0; i < 5; i++)
      // {
      //    x = x + "*";
      //    Debug.Log(x);
      // }
      
      // do while문
      // do
      // {
      //    x = x + "*";
      //    Debug.Log(x);
      //    s++;
      // } while (s < 5);
      
      // while
      while (s > 0)
      {
         s--;
         x = x + "*";
         Debug.Log(x);
      }
   }
}