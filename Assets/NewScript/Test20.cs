using UnityEngine;

public class Test20 : MonoBehaviour
{
    private Wolf wolf;
    private Slime _slime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wolf = new Wolf();
        _slime = new Slime();
        wolf.Move();
        _slime.Move();
        wolf.FastMove();
        _slime.FastMove();
    }
}