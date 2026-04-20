using UnityEngine;

public class Circle: Figure
{
    private float radius = Random.Range(0, 100);
    
    public override void Show()
    {
        Debug.Log("Show Circle");
        Debug.Log(radius);
        float result = radius * radius;
        Debug.Log(result);
    }
}
