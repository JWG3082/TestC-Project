using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public abstract class GameManager : MonoBehaviour, IOperation
{
    private int[] _settingNumbers;
    private List<int> _selectNumbers;
    private int _currentNum;
    protected int _getPoint;
    protected string _yourScoreis;
    
    public static GameManager _instance;
    protected UIManager _uiManager;
    private AudioSource _source;
    
    protected void Start()
    {
        _uiManager = GetComponent<UIManager>();
        _source = GetComponent<AudioSource>();
        _source.Play();
        if (_instance == null)
        {
            _instance = this;
        }
        _selectNumbers = new List<int>();
        StartGame();
        LoadRecord();
    }

    public virtual void StartGame()
    {
        ResetSetting();
        for (int i = 0; i < _uiManager._number_buttons.Length; i++)
        {
            int _index = i;
            _uiManager._number_buttons[i].onClick.AddListener(() => ClickNumberButton(_index+1));
        }
        for (int i = 0; i < _uiManager._StartButton.Length; i++)
        {
            _uiManager._StartButton[i].onClick.AddListener(GameStart);
        }
    }
    
    // 채영이가 좋아하는 랜덤게임 랜덤게임
    public virtual void GameStart()
    {
        // 난이도에 따라 다르게 설정
    }
    
    protected IEnumerator ShowSettingNumber(float _time)
    {
        for (int i = 0; i < _settingNumbers.Length; i++)
        {
            _uiManager._SetText.Invoke(0,_settingNumbers[i].ToString());
            yield return new WaitForSeconds(_time);
            _uiManager._SetText.Invoke(0,"");
            yield return new WaitForSeconds(0.5f);
        }
        _uiManager._Buttonchange.Invoke(true, 1);
        _uiManager._Buttonchange.Invoke(false, 0);
    }
    
    protected void SetNumbers(int number)
    {
        _settingNumbers = new int[number];
        for (int i = 0; i < _settingNumbers.Length; i++)
        {
            _settingNumbers[i] = Random.Range(1,10);
        }
    }
    
    public void ClickNumberButton(int number)
    {
        StartCoroutine(StartCheckNumber(number));
    }

    IEnumerator StartCheckNumber(int number)
    {
        _uiManager._Buttonchange.Invoke(false, 1);
        _uiManager._SetText.Invoke(0, number.ToString());
        yield return new WaitForSeconds(0.5f);
        _selectNumbers.Add(number);
        _currentNum++;
        _uiManager._SetText.Invoke(0,"");
        if (_currentNum == _settingNumbers.Length)
        {
            CheckCorrectAnswer();
        }
        else
        {
            _uiManager._Buttonchange.Invoke(true, 1);
        }
    }
    
    void CheckCorrectAnswer()
    {
        for (int i = 0; i < _settingNumbers.Length; i++)
        {
            if (_settingNumbers[i] == _selectNumbers[i])
            {
                _getPoint++;
            }
        }
        string result = "Your Point is: " + _getPoint.ToString() + "/" + _selectNumbers.Count.ToString();
        _uiManager._SetText.Invoke(0, result);
        SaveRecord();
        ResetSetting();
        _uiManager._Buttonchange.Invoke(true, 0);
    }

    // 초기화
    void ResetSetting()
    {
        _currentNum = 0;
        _getPoint = 0;
        _selectNumbers.Clear();
    }

    public virtual void SaveRecord()
    {
        _yourScoreis = "너의 스코어는: ";
        // 난이도 마다 저장
    }

    public virtual void LoadRecord()
    {
        _yourScoreis = "너의 스코어는: ";
        // 난이도 마다 저장   
    }
}