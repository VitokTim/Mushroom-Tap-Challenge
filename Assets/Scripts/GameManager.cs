using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool isGameOver = false;
    public int score = 0;
    public Text textScore;
    public int winScore = 50; // очки для победы
    public GameObject panelWin;
    public GameObject panelLose;
    [SerializeField] private AudioSource audioSource;
    //[SerializeField] private AudioClip winClip;
    //[SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip pickupClip;

    private void Awake()
    {
        Instance = this;
    }

    public void AddScore(int value)
    {
        if (isGameOver) return;
        score += value;
        audioSource.PlayOneShot(pickupClip);
        //Debug.Log("Score: " + score);
        textScore.text = score.ToString();
        if (score >= winScore)
        {
            LevelManager.instance.CompleteLevel();
            GameWin();
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        panelLose.SetActive(true);
        //audioSource.PlayOneShot(loseClip);
        //Instantiate(panelLose, transform.position, Quaternion.identity);
    }

    public void GameWin()
    {
        if (isGameOver) return;
        isGameOver = true;
        panelWin.SetActive(true);
        //audioSource.PlayOneShot(winClip);
        //Instantiate(panelWin, transform.position, Quaternion.identity);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
