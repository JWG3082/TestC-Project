using UnityEngine;

public class Slime: BaseObject, IBaseObject 
{
    //private string name;
    public string Name
    {
        // get { return name; }
        // set { name = value; }
        // 자동구현
        get; 
        set;
        // set에 private 붙이면 에러납니다. 당연하지 데이터를 읽어야하는데 막아버리면 무슨수로 봄 너가 해커 아닌이상은.
        //private set;
    }

    public void Show()
    {
        Debug.Log(Name);
    }

    public void Move()
    {
        Debug.Log("Slime Move");
    }

    public override void FastMove()
    {
        Debug.Log("Slime Fast Move");
    }
}