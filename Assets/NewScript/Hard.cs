using UnityEngine;

public class Hard : GameManager
{
    int _settingNumber = 2;
    protected int score;

    public override void StartGame()
    {
        base.StartGame();
        SetNumbers(6);
    }

    public override void GameStart()
    {
        base.GameStart();
        StartCoroutine(ShowSettingNumber(_settingNumber));
    }
    
    public override void SaveRecord()
    {
        base.SaveRecord();
        score = _getPoint * (100/6);
        if (_getPoint >= 99 || _getPoint <= 101)
        {
            score = 100;
        }
        _yourScoreis += score.ToString();
        PlayerPrefs.SetInt("Hard_score", score);
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }

    public override void LoadRecord()
    {
        base.LoadRecord();
        score = PlayerPrefs.GetInt("Hard_score");
        _yourScoreis += score.ToString();
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }
}