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
        DontDestroyOnLoad(transform.gameObject);
    }

    void Start()
    {
        GameObject[] clones = GameObject.FindGameObjectsWithTag("Player");
        if (clones.Length > 1) Destroy(clones[1]);
        alpha = 0;
        GameObject.Find("screenFlash").GetComponent<Image>().color = new Color(1, 0, 0, alpha);
        screenFlashBool = false;
    }

    void Update()
    {
        print("Health: " + health);
        GameObject.Find("healthInfo").GetComponent<TextMeshProUGUI>().text = "Health: " + health;
        GameObject.Find("livesInfo").GetComponent<TextMeshProUGUI>().text = "Lives: " + nbLives;

        if (screenFlashBool)
        {
            alpha -= Time.deltaTime;
            GameObject.Find("screenFlash").GetComponent<Image>().color = new Color(1, 0, 0, alpha);
            if (alpha <= 0)
            {
                screenFlashBool = false;
                alpha = 0;
            }
        }
    }

    public void decreaseHealth(int healthIncrement)
    {
        print("Decreasing health by " + healthIncrement);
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void screenFlash()
    {
        screenFlashBool = true;
        alpha = 1.0f;
        print("Screen Flash");
    }
}