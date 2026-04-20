using UnityEngine;

public class Test03 : MonoBehaviour
{
    private int a;
    private int b;
    private int c;
    private int d;
    private int e;
    private int f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        a = 14 + 25;
        b = a - 10;
        c = a + b;
        d = a * b;
        e = d / b;
        f = d % b;
        Debug.Log(a);
        Debug.Log(b);
        Debug.Log(c);
        Debug.Log(d);
        Debug.Log(e);
        Debug.Log(f);
        int bts = 10;
        Debug.Log("bts : " + bts);
        Debug.Log("bts++ : " + bts++);
        Debug.Log("bts : " + bts);
        Debug.Log("++bts : " + ++bts);
        Debug.Log("bts : " + bts);
        Debug.Log("bts-- : " + bts--);
        Debug.Log("bts : " + bts);
        Debug.Log("--bts : " + --bts);
        int korea = 20;
        int china = 10;
        Debug.Log($"korea<china : {korea<china}");
    }
}
