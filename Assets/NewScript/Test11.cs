using UnityEngine;

public class Test11 : MonoBehaviour
{
    public enum ANIMAL
    {
        DOG,
        CAT,
        LION,
        TIGER,
        BEAR
    }
    [field: SerializeField]
    private ANIMAL animal{get;set;}

    public void Click()
    {
        animal = (ANIMAL)Random.Range(0,5);
        switch (animal)
        {
            case ANIMAL.DOG:
                Debug.Log("이완용");
                break;
            case ANIMAL.CAT:
                Debug.Log("Meow");
                break;
            case ANIMAL.LION:
                Debug.Log("삼성라이온즈");
                break;
            case ANIMAL.TIGER:
                Debug.Log("기아타이거즈");
                break;
            case ANIMAL.BEAR:
                Debug.Log("두산베어즈");
                break;
        }
    }
}
