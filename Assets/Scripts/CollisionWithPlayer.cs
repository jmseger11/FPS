using UnityEngine;
using TMPro;

public class CollisionWithPlayer : MonoBehaviour
{
    public static int targetScore = 4;
    int score = 0;
    TextMeshProUGUI scoreText;
    TextMeshProUGUI messageText;

    void Start()
    {
        score = 0;
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        messageText = GameObject.Find("message").GetComponent<TextMeshProUGUI>();
        messageText.text = "";
        UpdateScoreUI();
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.collider.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        HandleHit(other.gameObject);
    }

    void HandleHit(GameObject hitObject)
    {
        if (hitObject.CompareTag("pick_me"))
        {
            Destroy(hitObject);
            score++;
            UpdateScoreUI();
        }

        if (hitObject.name == "end" && score >= targetScore)
        {
            messageText.text = "Congratulations!";
        }
    }

    public void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + " / " + targetScore;
    }
}