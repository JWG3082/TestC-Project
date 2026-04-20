using UnityEngine;

public class Easy : GameManager
{    
    int _settingNumber = 4;
    protected int score;
    public override void StartGame()
    {
        SetNumbers(2);
        base.StartGame();
    }

    public override void GameStart()
    {
        base.GameStart();
        StartCoroutine(ShowSettingNumber(_settingNumber));
    }

    public override void SaveRecord()
    {
        base.SaveRecord();
        score = _getPoint * 50;
        _yourScoreis += score.ToString();
        PlayerPrefs.SetInt("Easy_score", score);
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }

    public override void LoadRecord()
    {
        base.LoadRecord();
        score = PlayerPrefs.GetInt("Easy_score");
        _yourScoreis += score.ToString();
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }
}
