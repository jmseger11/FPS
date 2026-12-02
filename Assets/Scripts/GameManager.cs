using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Button pauseButton;
    public TextMeshProUGUI pauseButtonText;
    public Slider intensitySlider;
    public TextMeshProUGUI intensityLabel;
    public Slider intervalSlider;
    public TextMeshProUGUI intervalLabel;
    public TMP_Dropdown goalDropdown;
    public TextMeshProUGUI timerText;

    private bool isPaused = true;
    private float runningTime = 0f;

    void Start()
    {
        SetPaused(true);

        pauseButton.onClick.AddListener(TogglePause);
        intensitySlider.onValueChanged.AddListener(OnIntensityChanged);
        intervalSlider.onValueChanged.AddListener(OnIntervalChanged);
        goalDropdown.onValueChanged.AddListener(OnGoalChanged);

        OnIntensityChanged(intensitySlider.value);
        OnIntervalChanged(intervalSlider.value);
        OnGoalChanged(goalDropdown.value);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }

        if (!isPaused)
        {
            runningTime += Time.deltaTime;
            timerText.text = "Time: " + runningTime.ToString("F1") + "s";
        }
    }

    public void TogglePause()
    {
        SetPaused(!isPaused);
    }

    void SetPaused(bool pauseState)
    {
        isPaused = pauseState;
        Time.timeScale = isPaused ? 0f : 1f;
        pauseButtonText.text = isPaused ? "Resume (P)" : "Pause (P)";
    }

    void OnIntensityChanged(float val)
    {
        float force = val * 100f;
        LaunchProjectile.projectileForce = force;
        intensityLabel.text = "Force: " + force;
    }

    void OnIntervalChanged(float val)
    {
        LaunchProjectile.fireInterval = val;
        intervalLabel.text = "Interval: " + val + "s";
    }

    void OnGoalChanged(int index)
    {
        CollisionWithPlayer.targetScore = index + 1;
        var player = FindFirstObjectByType<CollisionWithPlayer>();
        if (player != null) player.UpdateScoreUI();
    }
}