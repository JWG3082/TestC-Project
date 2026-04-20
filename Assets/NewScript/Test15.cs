using UnityEngine;

public class Test15 : MonoBehaviour
{
   public float a;
   
   void Start()
   {
      a = Calculator.Add(1, 2);
      a = Calculator.Square(a);
   }
}
