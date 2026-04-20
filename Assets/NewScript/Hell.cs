using UnityEngine;

public class Hell : GameManager
{
    int _settingNumber = 1;
    protected float score;
    public override void StartGame()
    {
        base.StartGame();
        SetNumbers(8);
    }

    public override void GameStart()
    {
        base.GameStart();
        StartCoroutine(ShowSettingNumber(_settingNumber));
    }
    
    public override void SaveRecord()
    {
        base.SaveRecord();
        score = _getPoint * 12.5f;
        _yourScoreis += score.ToString();
        PlayerPrefs.SetFloat("Hell_score", score);
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }

    public override void LoadRecord()
    {
        base.LoadRecord();
        score = PlayerPrefs.GetFloat("Hell_score");
        _yourScoreis += score.ToString();
        _uiManager._SetText.Invoke(1, _yourScoreis);
    }
}