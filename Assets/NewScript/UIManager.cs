using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    GameObject buttonPrefab;
    public Button[] _number_buttons;
    public Button[] _StartButton;
    // 보여주는 Text
    [SerializeField]
    TextMeshProUGUI _number_text;

    [SerializeField] private TextMeshProUGUI _RecordScore;
    
    // 버튼은 0번은 게임 시작 버튼 1번은 버튼 숫자들.
    public delegate void SetButtonChange(bool isTrue, int index);
    public SetButtonChange _Buttonchange;
    public delegate void SetText(int index, string text);
    public SetText _SetText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _number_buttons = buttonPrefab.GetComponentsInChildren<Button>();
        _Buttonchange += ButtonsSetting;
        _Buttonchange.Invoke(false, 1);
        _SetText += TextSetting;
        _SetText.Invoke(0,"채영이가 좋아하는 랜덤게임 렌덤게임");
    }

    void TextSetting(int index, string text)
    {
        // 채영이는(오프닝) 0, 레코드는 1
        switch (index)
        {
            case 0:
                TextSetting(text, _number_text);
                break;
            case 1:
                TextSetting(text, _RecordScore);
                break;
        }
    }
    
    // Text 설정
    void TextSetting(string text, TextMeshProUGUI setText)
    {
        setText.text = text;
    }
    
    // 버튼 설정
    void ButtonsSetting(bool isTrue , int index)
    {
        switch (index)
        {
            case 0:
                SetButtonStyle(isTrue, _StartButton);
                break;
            case 1:
                SetButtonStyle(isTrue, _number_buttons);
                break;
        }
    }

    void SetButtonStyle(bool isTrue, Button[] buttons)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = isTrue;
        }
    }
}