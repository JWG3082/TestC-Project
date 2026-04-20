using UnityEngine;

public class Triangle: Figure
{
    private float width = Random.Range(0, 100);
    private float height = Random.Range(0, 100);
    
    public override void Show()
    {
        Debug.Log("Show Triangle");
        Debug.Log(width);
        Debug.Log(height);
        float result = width * height / 2;
        Debug.Log(result);
    }
}