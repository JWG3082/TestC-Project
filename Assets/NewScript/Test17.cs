using Unity.VisualScripting;
using UnityEngine;
using System;

public class Test17 : MonoBehaviour
{
    public delegate T CalculatorDelegate<T> (T x, T y);
    public static CalculatorDelegate<float> call;
    
    private float x;
    private float y;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 선생님이 알려준거
        Debug.Log(call(1,4));
        
        // 내가 작성한거
        //Calculator calc = new Calculator();
        //CalculatorDelegate<float> cal;
        //cal = (x, y) => calc.NewAdd(x, y);
        //Debug.Log(cal(10, 20));
        //Func<float, float, float> funcAdd = (x, y) => x + y;
        //Debug.Log(funcAdd(1, 2));
        //cal = (x,y) => calc.NewSubtract(x, y);
        //Debug.Log(cal(10, 20));
        //Func<float, float, float> funcMinus = (x, y) => x - y;
        //Debug.Log(funcMinus(1, 2));
        //cal = (x,y) => calc.NewMultiply(x, y);
        //Debug.Log(cal(10, 20));
        //Func<float, float, float> funcMultiply = (x, y) => x * y;
        //Debug.Log(funcMultiply(1, 2));
        //cal = (x,y) => calc.NewDivide(x, y);
        //Debug.Log(cal(10, 20));
        //Func<float, float, float> funcDivide = (x, y) => x / y;
        //Debug.Log(funcDivide(1, 2));
    }
}
