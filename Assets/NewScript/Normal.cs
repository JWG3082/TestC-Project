using UnityEngine;

public class Normal : GameManager
{
    int _settingNumber = 3;
    protected int score;
    public override void StartGame()
    {
        base.StartGame();
        SetNumbers(4);
    }

    public override void GameStart()
    {
        base.GameStart();
        StartCoroutine(ShowSettingNumber(_settingNumber));
    }
    
    public override void SaveRecord()
    {
        base.SaveRecord();
        score = _getPoint * 25;
        _yourScoreis += score.ToString();
        PlayerPrefs.SetInt("Normal_score", score);
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }

    public override void LoadRecord()
    {
        base.LoadRecord();
        score = PlayerPrefs.GetInt("Normal_score");
        _yourScoreis += score.ToString();
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }
}