using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SetLobby : MonoBehaviour
{
    public void EnterGame(int i)
    {
        SceneManager.LoadScene(i);
    }
}
