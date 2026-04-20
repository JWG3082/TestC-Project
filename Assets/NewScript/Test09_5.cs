using UnityEngine;

public class Test09_5 : MonoBehaviour
{
    void Start()
    {
        Figure[] figures = new Figure[300];
        for (int i = 0; i < 100; i++)
        {
            figures[i] = new Triangle();
            figures[i].Show();
        }
        for (int i = 100; i < 200; i++)
        {
            figures[i] = new Rectangle();
            figures[i].Show();
        }
        for (int i = 200; i < 300; i++)
        {
            figures[i] = new Circle();
            figures[i].Show();
        }
    }
}
