using UnityEngine;
using ChinilMaegukNo_RealBadGoon;

public class Manager : MonoBehaviour
{
    void Start()
    {
        // Dog dog =  new Dog();
        // dog.color = "red";
        // dog.name = "이완용";
        // dog.Show();
        Slime slime = new Slime
        {
            Name = "메이플슬라임"
        };
        Debug.Log(slime.Name);
        slime.Name = "슬라임";
        slime.Show();
    }
}
