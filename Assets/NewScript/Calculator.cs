using UnityEngine;

public class Calculator: MonoBehaviour
{
    public float x;
    public float y;

    void Start()
    {
        // 계산하는곳에서 델리게이트 선언한거 등록 할 수 있게 설정해야함.
        Test17.call += NewAdd;
    }
    
    delegate float calculatorDelegate(float x, float y);
    public float NewAdd(float x, float y)
    {
        float result = x + y;
        return result;
    }
    
    public static float Add(float x, float y)
    {
        float result = x + y;
        return result;
    }

    public float NewSubtract(float x, float y)
    {
        float result = x - y;
        return result;
    }
    
    public static float Subtract(float x, float y)
    {
        float result = x - y;
        return result;
    }

    public float NewMultiply(float x, float y)
    {
        float result = x * y;
        return result;
    }
    
    public static float Multiply(float x, float y)
    {
        float result = x * y;
        return result;
    }

    public float NewDivide(float x, float y)
    {
        float result = x / y;
        return result;
    }
    
    public static float Divide(float x, float y)
    {
        float result = x / y;
        return result;
    }

    public float NewSquare(float x)
    {
        float result = x * x;
        return result;
    }
    
    public static float Square(float x)
    {
        float result = x * x;
        return result;
    }
}