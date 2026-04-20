using UnityEngine;

public class Test02 : MonoBehaviour
{
    private sbyte a;
    byte b;
    short c;
    ushort d;
    private int e;
    uint f;
    long g;
    private ulong h;

    float newfloat01= 3.141592f;
    float newfloat02 = 3.14159265358979323846f; 
    float newfloat03 = 3.141592653589793238462643383279f;
    
    double newdouble01 = 3.141592;
    double newdouble02 = 3.14159265358979323846;
    double newdouble03 = 3.141592653589793238462643383279;

    decimal newdecimal01 = 3.141592m;
    decimal newdecimal02 = 3.14159265358979323846m;
    decimal newdecimal03 = 3.141592653589793238462643383279m;

    private bool korea = true;
    private bool japan = false;

    private char _a = '안';
    private char _b = '녕';
    private char _c = '하';
    private char _d = '세';
    private char _e = '요';
    private string hello = "안녕하세요";
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        a = 100;
        b = 200;
        c = -300;
        d = 400;
        e = 222222222;
        f = 333333333;
        g = 4444444444;
        h = 55555555555;
        Debug.Log(a);
        Debug.Log(b);   
        Debug.Log(c);
        Debug.Log(d);
        Debug.Log(e);
        Debug.Log(f);
        Debug.Log(g);
        Debug.Log(h);
        a = 0;
        b = 0;
        c = 0;
        d = 0;
        e = 0;
        f = 0;
        g = 0;
        h = 0;

        Debug.Log(newfloat01);
        Debug.Log(newfloat02);
        Debug.Log(newfloat03);
        Debug.Log(newdouble01);
        Debug.Log(newdouble02);
        Debug.Log(newdouble03);
        Debug.Log(newdecimal01);
        Debug.Log(newdecimal02);
        Debug.Log(newdecimal03);
        
        Debug.Log(korea);
        Debug.Log(japan);
        
        Debug.Log(_a);
        Debug.Log(_b);
        Debug.Log(_c);
        Debug.Log(_d);
        Debug.Log(_e);
        Debug.Log(hello);

        var r = "abc";
        var blackpink = "라리사,제니,지수,로제";
        var console = 444;
        Debug.Log(r);
        Debug.Log(blackpink);
        Debug.Log(console);
    }
}
