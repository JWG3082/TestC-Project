using UnityEngine;

namespace ChinilMaegukNo_RealBadGoon
{
    public class Dog
    {
        public string name;
        public string color;
        private int age;
    
        public void Bark()
        {
            Debug.Log("멍멍");
        }

        public void Show()
        {
            Debug.Log(name);
            Debug.Log(color);
        }
    }   
}
