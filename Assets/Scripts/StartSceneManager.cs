using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField widthInput, heightInput, lengthInput;

    public static int Width { get; private set; }
    public static int Height { get; private set; }
    public static int Length { get; private set; }

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        try
        {
            int width = int.Parse(widthInput.text);
            int height = int.Parse(heightInput.text);
            int length = int.Parse(lengthInput.text);
            if (width > 0 && height > 0 && length > 0)
            {
                Width = width;
                Height = height;
                Length = length;
                SceneManager.LoadScene("Maze Scene");
            }
        } catch (FormatException) { }
    }
}
