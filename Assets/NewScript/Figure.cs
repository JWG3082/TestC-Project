using UnityEngine;

public class Figure
{
    public float x = Random.Range(0, 100);
    public float y = Random.Range(0, 100);
    
    public virtual void Show()
    {
        Debug.Log(x);
        Debug.Log(y);
    }
}
