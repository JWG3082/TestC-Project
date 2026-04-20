using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConfigureResult : Test12_5
{
    AudioSource source;
    // 이겼을때는 0 졌을땐 1 비길때는 2
    [SerializeField] 
    protected AudioClip[] _clips;
    // 텍스트 이길때 0 졌을때 1 비길때 2 본인상태 3 NPC 상태 4 카운트 5
    public TextMeshProUGUI[] texts;
    public Image image;
    // 이겼을때는 0 졌을땐 1 비길때는 2
    [SerializeField]
    protected Sprite[] _sprites;
    // button Setting
    [SerializeField] 
    private GameObject buttonObj;
    private Button[] buttons;
    
    private void Awake()
    {
        source = GetComponent<AudioSource>();
        LoadScore();
        buttons = buttonObj.GetComponentsInChildren<Button>();
    }

    public void ResetScore()
    {
        PlayerPrefs.SetInt("DrawCount", 0);
        PlayerPrefs.SetInt("WinCount", 0);
        PlayerPrefs.SetInt("LoseCount", 0);
        LoadScore();
    }

    void LoadScore()
    {
        winCount = PlayerPrefs.GetInt("WinCount");
        loseCount = PlayerPrefs.GetInt("LoseCount");
        drawCount = PlayerPrefs.GetInt("DrawCount");
        texts[0].text = "Win: " + winCount.ToString();
        texts[1].text = "Lose: " + loseCount.ToString();
        //texts[2].text = "Draw: " + drawCount.ToString();
    }
    
    public void GameStart(int num)
    {
        if (isGameStart)
        {
            return;
        }

        if (!Enum.IsDefined(typeof(Dice), num))
        {
            return;
        }
        isGameStart = true;
        // 가위바위보
        // state = (RockPaperScissors)num;
        
        // 주사위 게임
        state = (Dice)num;
        texts[3].text = state.ToString();
        foreach (Button button in buttons)
        {
            button.interactable = false;
        }

        image.sprite = null;
        Game();
    }
    
    public void Win()
    {
        winCount++;
        PlayerPrefs.SetInt("WinCount", winCount);
        texts[0].text = "Win: " + winCount.ToString();
        SetUI(0);
    }

    public void Lose()
    {
        loseCount++;
        PlayerPrefs.SetInt("LoseCount", loseCount);
        texts[1].text = "Lose: " + loseCount.ToString();
        SetUI(1);
    }

    // 주사위게임은 무승부가 없어요.
    public void DrawGame()
    {
        drawCount++;
        PlayerPrefs.SetInt("DrawCount", drawCount);
        texts[2].text = "Draw: " + drawCount.ToString();
        SetUI(2);
    }

    void SetUI(int num)
    {
        source.clip = _clips[num];
        source.Play();
        image.sprite = _sprites[num];
        foreach (Button button in buttons)
        {
            button.interactable = true;
        }
    }
}