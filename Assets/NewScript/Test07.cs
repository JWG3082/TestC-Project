using UnityEngine;

public class Test07 : MonoBehaviour
{
    void Start()
    {
        int a = Add(1, 2);
        int b = Sub(1, 2);
        int c = Mul(1, 2);
        int d = Div(1, 2);
        float e = Add(a, b);
        float f = Sub(a, b);
        float g = Mul(a, b);
        float h = Div(a, b);
    }

    public int SuperX(int[] numbers)
    {
        int result = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            result *= numbers[i];
        }
        return result;
    }
    
    public int Add(int a, int b)
    {
        int result = a + b;
        return result;
    }

    public float Add(float a, float b)
    {
        float result = a + b;
        return result;
    }
    
    public int Sub(int a, int b)
    {
        int result = a - b;
        return result;
    }

    public float Sub(float a, float b)
    {
        float result = a - b;  
        return result;
    }

    public int Mul(int a, int b)
    {
        int result = a * b;
        return result;
    }

    public float Mul(float a, float b)
    {
        float result = a * b;
        return result;
    }
    
    public int Div(int a, int b)
    {
        int result = a / b;
        return result;
    }

    public float Div(float a, float b)
    {
        float result = a / b;
        return result;
    }
    
    public int TripleAdd(int a, int b, int c)
    {
        int result = a + b + c;
        return result;
    }

    public float TripleAdd(float a, float b, float c)
    {
        float result = a + b + c;
        return result;
    }
}
