using UnityEngine;
using TMPro;

public class Test04_5 : MonoBehaviour
{
   public TextMeshProUGUI int01;
   public TextMeshProUGUI int02;
   public TextMeshProUGUI result;
   public float a;
   public float b;
   public float c;
   
   public void AddNumber()
   {
      a = float.Parse(int01.text);
      b = float.Parse(int02.text);
      c = a + b;
      result.text = c.ToString();
   }
}
