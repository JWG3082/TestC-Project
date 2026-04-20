using System;
using System.Collections;
using UnityEngine;
using Random = System.Random;

public class Game : MonoBehaviour
{
    /*
     •NPC와의 가위/바위/보 게임을 만들어 보기
        •진행
        •내가 낼 가위/바위/보를 선택할 enum을 만들기
        •가위 : scissors, 바위 : rock, 보 : paper
        •이 enum을 public 필드로 만들어서, Inspector에서 수정할 수 있게 하기
        •코루틴을 이용하여, 5/4/3/2/1초를 카운트 다운하기
        •마지막 1초가 지나는 순간, Random.Range를 이용하여
        NPC가 enum의 세가지 중 하나를 선택하도록 하기
        •그 때, 내가 Inspector에서 선택한 enum값과 비교해서 승패를 화면에 출력하기
        
        1. 열거형 타입 생성
        2. 열거형 선택 변수 생성 (나, NPC)
        3. 카운트다운 기능 추가 (시간 설정)
        4. NPC 선택 기능 추가 (무작위, UnityEngine.Random.Range -> 열거형)
        5. 승패/무승부 판정 (나, NPC [열거형] 비교 기능)
        6. 결과 출력 (승패/무승부 출력)
        
        
        라운드 진행
        1. 카운트다운 시작
        2. 내 선택을 (인스펙터에서) 대기 
        3. 카운트다운 완료
        4. 판정
        5. 결과 출력
     */
    
    
    // 1. 열거형 타입 생성
    public enum Select
    {
        가위, 바위, 보
    }

    // 2. 열거형 선택 변수 생성 (나, NPC)
    [field: SerializeField]
    private Select My { get; set; }
    
    [field: SerializeField]
    [field: Header("Debug values")]
    private Select Npc { get; set; }

    private string result;

    private void Start()
    {
        StartCoroutine(PlayGame());
    }

    /// <summary>
    /// 게임 진행
    /// - 라운드 반복
    /// - 잠깐 대기
    /// </summary>
    private IEnumerator PlayGame()
    {
        Debug.Log("게임 시작");
        int roundLimit = 1000;
        for (int i = 0; i < roundLimit; i++)
        {
            Debug.Log("라운드 시작");
            yield return PlayRound();
            yield return new WaitForSeconds(1f);
            Debug.Log("라운드 종료");
        }
        Debug.Log("게임 종료");
    }

    private IEnumerator PlayRound()
    {
        yield return Countdown(2);
        NpcChoice();
        Judge();
        ShowResult();
    }
    
    // 3. 카운트다운 기능 추가 (시간 설정)
    private IEnumerator Countdown(int count = 5)
    {
        for (int t = count; t > 0; --t)
        {
            Debug.Log(t);
            yield return new WaitForSeconds(1f);
        }
    }

    // 4. NPC 선택 기능 추가 (무작위, UnityEngine.Random.Range -> 열거형)
    private void NpcChoice()
    {
        int npc = UnityEngine.Random.Range(0, 3);
        Npc = (Select)npc;
        Debug.Log($"NPC 선택 : {Npc}");
    }

    // 5. 승패/무승부 판정 (나, NPC [열거형] 비교 기능)
    private void Judge()
    {
        result = string.Empty;
        // 나 : 승리, 패배, 무승부
        // 무승부 : My == Npc
        if (My == Npc)
        {
            result = "비김";
        }
        // 가위 > 보
        else if (My == Select.가위 && Npc == Select.보)
        {
            result = "이김";
        }
        // 바위 > 가위
        else if (My == Select.바위 && Npc == Select.가위)
        {
            result = "이김";
        }
        // 보 > 바위
        else if (My == Select.보 && Npc == Select.바위)
        {
            result = "이김";
        }
        // 그 외 : 패배
        else
        {
            result = "패배";
        }
        
        Debug.Log("판정");
    }

    // 6. 결과 출력 (승패/무승부 출력)
    private void ShowResult()
    {
        Debug.Log("출력");
        Debug.Log(result);
        result = string.Empty;
    }
}
