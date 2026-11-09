using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void OpenBlackJack()
    {
        SceneManager.LoadScene("BlackJack");
    }

    public void OpenWheelOfFortune()
    {
        SceneManager.LoadScene("WheelOfFortune");
    }

    public void OpenCoinFlip()
    {
        SceneManager.LoadScene("CoinFlip");
    }

    public void OpenRockPaperScissors()
    {
        SceneManager.LoadScene("RockPaperScissors");
    }
}