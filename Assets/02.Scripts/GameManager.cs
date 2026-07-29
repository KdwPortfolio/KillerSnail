using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    bool isGameOver = false;
    bool isVictory = false;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Update()
    {
        if ((isGameOver || isVictory) && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("GameScene");
        }
    }

    public void GameOver()
    {
        if (isGameOver || isVictory)
            return;

        Time.timeScale = 0f;
        isGameOver = true;
        Debug.Log("게임 오버 (R로 재시작)");
    }

    public void KilledSnail()
    {
        if (isGameOver || isVictory)
            return;

        Time.timeScale = 0f;
        isVictory = true;
        Debug.Log("게임 클리어 (R로 재시작)");
        // 승리 컷씬
    }
}
