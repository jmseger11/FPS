using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneSwitcher : MonoBehaviour
{
    public TMP_Dropdown sceneDropdown;

    void Start()
    {
        if (sceneDropdown != null)
        {
            string currentSceneName = SceneManager.GetActiveScene().name;
            for (int i = 0; i < sceneDropdown.options.Count; i++)
            {
                if (sceneDropdown.options[i].text == currentSceneName)
                {
                    sceneDropdown.SetValueWithoutNotify(i);
                    break;
                }
            }
        }
    }

    public void OnSceneSelected(int index)
    {
        Time.timeScale = 1f;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Destroy(player);
        }

        string selectedScene = sceneDropdown.options[index].text;
        SceneManager.LoadScene(selectedScene);
    }
}