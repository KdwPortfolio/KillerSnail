using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    bool isGameOver = false;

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
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("GameScene");
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        isGameOver = true;
        Debug.Log("게임 오버 (R로 재시작)");
    }

    public void KilledSnail()
    {
        // 달팽이 사망 시 코드
    }
}
