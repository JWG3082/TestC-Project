using UnityEngine;

public class Test06 : MonoBehaviour
{
    int[] score = new int[10];
    private int[] numbers = new int[100];
    private int sum = 0;
    private int wholeSome = 0;
    
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            score[i] = Random.Range(0, 10);
        }
        foreach (int i in score)
        {
            sum += i;
        }
        Debug.Log(sum);
        for (int i = 1; i <= 100; i++)
        {
            wholeSome += i;
            numbers[i - 1] = wholeSome;
        }
    }
}
