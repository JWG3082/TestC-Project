using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct Data
{
    public int number;
    public int score;
    public string name;
}

public class Test14_5 : MonoBehaviour
{
    [SerializeField]
    public List<Data> data;
    bool isGameOver = false;
    
    void Start()
    { 
        data.Clear();
        for (int i =0; i < 100; i++)
        {
            Data newData = new Data
            {
                number = i,
                score = Random.Range(0, 100),
                name ="jms"
            };
            data.Add(newData);
        }
        // 리스트를 점수 기준으로 내림차순 정렬
        data.Sort((a, b) => b.score.CompareTo(a.score));
        // 리스트를 번호 기준으로 오름차순 정령
        data.Sort((a, b) => a.number.CompareTo(b.number));
        StartCoroutine(RecordNewScore());
        StartCoroutine(ResetRecord());
    }

    // 1초마다 새로운 데이터 3개 추가하기
    IEnumerator RecordNewScore()
    {
        while (isGameOver == false)
        {
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < 3; i++)
            {
                Data newData = new Data
                {
                    number = data.Count - 1,
                    score = Random.Range(0, 100),
                    name = "jms"
                };
                data.Add(newData);
            }
        }
    }

    float averageScore = 0;
    IEnumerator ResetRecord()
    {
        while (!isGameOver)
        {
            yield return new WaitForSeconds(10f);
            data.Sort((a, b) => b.score.CompareTo(a.score));
            if (data.Count > 100)
            {
                // 100 이상 리스트를 삭제하는 명령어
                data.RemoveRange(100, data.Count - 100);
            }

            if (data.Count > 0)
            {
                int total = 0;
                foreach (Data data2 in data)
                {
                    total += data2.score;
                }
                averageScore = total / data.Count;
            }
            Debug.Log("평균점수: "+ averageScore);
        }
    }
}