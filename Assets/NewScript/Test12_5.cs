using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;
using System;

public class Test12_5 : MonoBehaviour
{
    [SerializeField]
    public ConfigureResult result;
    protected int winCount;
    protected int loseCount;
    protected int drawCount;
    protected bool isGameStart = false;
    
    // 가위 바위 보
    // protected enum RockPaperScissors
    // {
    //     Rock,
    //     Paper,
    //     Scissors
    // }

    //protected RockPaperScissors state = RockPaperScissors.Rock;
    //protected RockPaperScissors NPCstate = RockPaperScissors.Rock;

    void OnEnable()
    {
        CountDown._event += DecideResult;
    }

    void OnDisable()
    {
        CountDown._event -= DecideResult;
    }
    
    // 주사위 게임
    protected enum Dice
    {
        One,
        Two,
        Three,
        Four,
        Five,
        Six
    }

    protected Dice state = Dice.One;
    protected Dice NPCstate = Dice.One;
    
    protected void Game()
    {
        // 가위 바위 보 게임 
        //StartCoroutine(RockPaperScissorsStart());
        // 주사위 게임
        StartCoroutine(DiceGame());
    }
    
    // 가위 바위 보 코루틴
    // IEnumerator RockPaperScissorsStart()
    // {
    //     for (int i = 5; i >= 0; i--)
    //     {
    //         yield return new WaitForSeconds(1f);
    //         result.texts[5].text = i.ToString();
    //         if (i == 0)
    //         {
    //             NPCstate = (RockPaperScissors)Random.Range(0, 3);
    //             result.texts[4].text = NPCstate.ToString();
    //         }
    //     }
    //     DecideResult();
    //     isGameStart = false;
    //     yield break;
    // }

    IEnumerator DiceGame()
    {
        result.texts[4].text = "NPC State";
        yield return CountDown.StartCountDown(5);
        isGameStart = false;
    }
    
    // Count 메소드
    // IEnumerator CountDown(int num)
    // {
    //     for(int i = num; i > 0; i--)
    //     {
    //         result.texts[5].text = i.ToString();
    //         yield return new WaitForSeconds(1f);
    //     }
    // }

    void DecideResult()
    {
        NPCstate = (Dice)Random.Range(0, 6);
        result.texts[4].text = NPCstate.ToString();
        result.texts[5].text = " ";
        // 가위바위 보 로직
        // switch (state, NPCstate)
        // {
        //     case var (player, npc) when player == npc:
        //         result.DrawGame();
        //         break;
        //     case (RockPaperScissors.Rock, RockPaperScissors.Scissors):
        //     case (RockPaperScissors.Paper, RockPaperScissors.Rock):
        //     case (RockPaperScissors.Scissors, RockPaperScissors.Paper):
        //         result.Win();
        //         break;
        //     default:
        //         result.Lose();
        //         break;
        // }
        // 주사위 게임
        switch (state, NPCstate)
        {
            case var (player, npc) when player == npc:
                result.Win();
                break;
            default:
                result.Lose();
                break;
        }
    }
}