using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeSceneManager : MonoBehaviour
{
    [SerializeField]
    private GameObject backButton;
    [SerializeField]
    private GameObject gameOverPanel;
    [SerializeField]
    private TMP_Text dimensionText, timeText;
    [SerializeField]
    private FirstPersonController controller;
    [SerializeField]
    private GameObject target;

    private float startTime;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        dimensionText.text = StartSceneManager.Width + " × " + StartSceneManager.Height + " × " + StartSceneManager.Length;
        startTime = Time.time;
    }

    void GameOver()
    {
        controller.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        backButton.SetActive(false);
        gameOverPanel.SetActive(true);
    }

    void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            if (backButton.activeSelf)
                backButton.SetActive(false);
        }
        else if (!gameOverPanel.activeSelf && !backButton.activeSelf)
            backButton.SetActive(true);
        if (target.transform.position.x < 0 || target.transform.position.z < 0)
            GameOver();
        if (!gameOverPanel.activeSelf)
        {
            int time = (int)(Time.time - startTime);
            timeText.text = (time / 60).ToString("00") + ":" + (time % 60).ToString("00");
        }
    }

    public void Back()
    {
        SceneManager.LoadScene("Start Scene");
        Cursor.lockState = CursorLockMode.None;
    }
}
