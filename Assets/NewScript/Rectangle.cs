using UnityEngine;

public class Rectangle: Figure
{
    private float width = Random.Range(0, 100);
    private float height = Random.Range(0, 100);
    
    public override void Show()
    {
        Debug.Log("Show Rectangle");
        Debug.Log(width);
        Debug.Log(height);
        float result =  width * height;
        Debug.Log(result);
    }
}