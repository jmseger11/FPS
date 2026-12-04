using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuManager : MonoBehaviour
{
    public GameObject pauseMenuGroup;
    public TMP_Dropdown sceneDropdown;
    public string[] sceneNames = { "chapter3", "chapter4", "chapter5" };

    MonoBehaviour fpsControllerScript;
    bool isPaused = true;

    void Start()
    {
        GameObject player = GameObject.Find("FPSController");
        if (player != null)
        {
            fpsControllerScript = player.GetComponent("FirstPersonController") as MonoBehaviour;
        }

        if (sceneDropdown != null)
        {
            string currentScene = SceneManager.GetActiveScene().name;
            for (int i = 0; i < sceneNames.Length; i++)
            {
                if (sceneNames[i] == currentScene)
                {
                    sceneDropdown.SetValueWithoutNotify(i);
                    break;
                }
            }
        }

        PauseGame();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (fpsControllerScript != null) fpsControllerScript.enabled = false;
        if (pauseMenuGroup != null) pauseMenuGroup.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (fpsControllerScript != null) fpsControllerScript.enabled = true;
        if (pauseMenuGroup != null) pauseMenuGroup.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnSceneSelected(int index)
    {
        if (index >= 0 && index < sceneNames.Length)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneNames[index]);
        }
    }
}