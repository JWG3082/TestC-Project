using UnityEngine;

public class Test04 : MonoBehaviour
{
    //public int num = 30;
    private int score = 150;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // if (num % 2 == 0)
        // {
        //     Debug.Log("이거는 짝수입니다.");
        // }
        // else
        // {
        //     Debug.Log("이거는 홀수입니다.");
        // }
        // if (score <= 100 && score >= 90)
        // {
        //     Debug.Log("your score is A");
        // }   
        // else if (score < 90 && score >= 80)
        // {
        //     Debug.Log("your score is B");
        // }
        // else if (score < 80 && score >= 70)
        // {
        //     Debug.Log("your score is C");
        // }
        // else if (score < 70 && score >= 60)
        // {
        //     Debug.Log("your score is D");
        // }
        // else if (score < 60 && score >= 0)
        // {
        //     Debug.Log("your score is F");
        // }
        // else
        // {
        //     Debug.Log("쓰잘때기 없는 숫자 적지 마셈");
        // }
        if (score > 100 || score < 0)
        {
            Debug.Log("쓰잘때기 없는 숫자 적지 마셈");
        }
        switch (score/10)
        {
            case 10:
            case 9:
                Debug.Log("your score is A");
                break;
            case 8:
                Debug.Log("your score is B");
                break;
            case 7:
                Debug.Log("your score is C");
                break;
            case 6:
                Debug.Log("your score is D");
                break;
            default:
                Debug.Log("your score is F");
                break;
        }
    }

    // void Update()
    // {
    //     if (num % 2 == 0)
    //     {
    //         Debug.Log("이거는 짝수입니다.");
    //     }
    //     else
    //     {
    //         Debug.Log("이거는 홀수입니다.");
    //     }
    // }
}
