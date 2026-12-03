using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ManagePlayerHealth : MonoBehaviour
{
    public float alpha;
    public bool screenFlashBool;
    int health = 100;
    int nbLives = 3;

    public void Awake()
    {
        GameObject[] clones = GameObject.FindGameObjectsWithTag("Player");
        if (clones.Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(transform.gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject[] clones = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < clones.Length; i++)
        {
            if (clones[i] != gameObject)
            {
                CharacterController cc = GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                transform.position = clones[i].transform.position;
                transform.rotation = clones[i].transform.rotation;

                if (cc != null) cc.enabled = true;

                Destroy(clones[i]);
            }
        }

        ManageWeapons2 mw = GetComponentInChildren<ManageWeapons2>();
        if (mw != null)
        {
            GameObject panelObj = GameObject.Find("PausePanel");
            if (panelObj != null) mw.pausePanel = panelObj;

            GameObject btnObj = GameObject.Find("PauseButton");
            if (btnObj != null)
            {
                mw.pauseButtonText = btnObj.GetComponentInChildren<TextMeshProUGUI>(true);
                Button btn = btnObj.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(mw.TogglePause);
                }
            }

            GameObject maxDropObj = GameObject.Find("MaxAmmoDropdown");
            if (maxDropObj != null)
            {
                TMP_Dropdown maxDrop = maxDropObj.GetComponent<TMP_Dropdown>();
                if (maxDrop != null)
                {
                    mw.maxAmmoDropdown = maxDrop;
                    maxDrop.onValueChanged.RemoveAllListeners();
                    maxDrop.onValueChanged.AddListener(mw.OnMaxAmmoChanged);
                }
            }

            GameObject reloadDropObj = GameObject.Find("ReloadTimeDropdown");
            if (reloadDropObj != null)
            {
                TMP_Dropdown reloadDrop = reloadDropObj.GetComponent<TMP_Dropdown>();
                if (reloadDrop != null)
                {
                    mw.reloadTimeDropdown = reloadDrop;
                    reloadDrop.onValueChanged.RemoveAllListeners();
                    reloadDrop.onValueChanged.AddListener(mw.OnReloadTimeChanged);
                }
            }

            if (mw.pausePanel != null) mw.pausePanel.SetActive(true);
            if (mw.pauseButtonText != null) mw.pauseButtonText.text = "Resume (P)";
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            mw.UpdateHUD();
        }
    }

    void Start()
    {
        alpha = 0;
        GameObject flashObj = GameObject.Find("screenFlash");
        if (flashObj != null) flashObj.GetComponent<Image>().color = new Color(1, 0, 0, alpha);
        screenFlashBool = false;
    }

    void Update()
    {
        if (GameObject.Find("healthInfo") != null)
            GameObject.Find("healthInfo").GetComponent<TextMeshProUGUI>().text = "Health: " + health;
        if (GameObject.Find("livesInfo") != null)
            GameObject.Find("livesInfo").GetComponent<TextMeshProUGUI>().text = "Lives: " + nbLives;

        if (screenFlashBool)
        {
            alpha -= Time.deltaTime;
            GameObject flashObj = GameObject.Find("screenFlash");
            if (flashObj != null) flashObj.GetComponent<Image>().color = new Color(1, 0, 0, alpha);
            if (alpha <= 0)
            {
                screenFlashBool = false;
                alpha = 0;
            }
        }
    }

    public void decreaseHealth(int healthIncrement)
    {
        health -= healthIncrement;
        if (health <= 0) restartLevel();
        screenFlash();
    }

    public void increaseHealth(int healthIncrement)
    {
        health += healthIncrement;
        if (health > 100) health = 100;
    }

    public void restartLevel()
    {
        nbLives--;
        health = 100;
        if (nbLives >= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("loseScene");
        }
    }

    private void screenFlash()
    {
        screenFlashBool = true;
        alpha = 1.0f;
    }
}