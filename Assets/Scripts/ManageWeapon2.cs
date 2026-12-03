using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityStandardAssets.Characters.FirstPerson;

public class ManageWeapons2 : MonoBehaviour
{
    private const int WEAPON_GUN = 0;
    private const int WEAPON_AUTO_GUN = 1;
    private const int WEAPON_GRENADE = 2;

    private int activeWeapon = WEAPON_GUN;
    private float timer;
    private bool timerStarted;
    private bool canShoot = true;
    private int currentWeapon;
    private int score = 0;

    private bool[] hasWeapon;
    private int[] ammos;
    private int[] baseMaxAmmos;
    private int[] maxAmmos;
    private float[] baseReloadTime;
    private float[] reloadTime;
    private string[] weaponName;

    private bool isPaused = true;

    Camera playersCamera;
    Ray rayFromPlayer;
    RaycastHit hit;
    public GameObject sparksAtImpact;
    public GameObject grenade;

    [Header("UI References")]
    public GameObject pausePanel;
    public TextMeshProUGUI pauseButtonText;
    public TextMeshProUGUI gunAmmoText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI maxAmmoText;
    public TMP_Dropdown maxAmmoDropdown;
    public TMP_Dropdown reloadTimeDropdown;

    void Start()
    {
        playersCamera = GetComponent<Camera>();
        score = 0;

        if (pausePanel == null)
        {
            pausePanel = GameObject.Find("PausePanel");
        }

        ammos = new int[3];
        hasWeapon = new bool[3];
        baseMaxAmmos = new int[3];
        maxAmmos = new int[3];
        baseReloadTime = new float[3];
        reloadTime = new float[3];
        weaponName = new string[3];

        hasWeapon[WEAPON_GUN] = true;
        hasWeapon[WEAPON_AUTO_GUN] = true;
        hasWeapon[WEAPON_GRENADE] = true;

        weaponName[WEAPON_GUN] = "GUN";
        weaponName[WEAPON_AUTO_GUN] = "AUTOMATIC GUN";
        weaponName[WEAPON_GRENADE] = "GRENADE";

        ammos[WEAPON_GUN] = 10;
        ammos[WEAPON_AUTO_GUN] = 10;
        ammos[WEAPON_GRENADE] = 10;

        baseMaxAmmos[WEAPON_GUN] = 20;
        baseMaxAmmos[WEAPON_AUTO_GUN] = 20;
        baseMaxAmmos[WEAPON_GRENADE] = 10;

        maxAmmos[WEAPON_GUN] = 40;
        maxAmmos[WEAPON_AUTO_GUN] = 40;
        maxAmmos[WEAPON_GRENADE] = 20;

        currentWeapon = WEAPON_GUN;

        baseReloadTime[WEAPON_GUN] = 2.0f;
        baseReloadTime[WEAPON_AUTO_GUN] = 0.5f;
        baseReloadTime[WEAPON_GRENADE] = 3.0f;

        reloadTime[WEAPON_GUN] = 1.0f;
        reloadTime[WEAPON_AUTO_GUN] = 0.25f;
        reloadTime[WEAPON_GRENADE] = 1.5f;

        if (maxAmmoDropdown != null) OnMaxAmmoChanged(maxAmmoDropdown.value);
        if (reloadTimeDropdown != null) OnReloadTimeChanged(reloadTimeDropdown.value);

        SetPauseState(true);
        UpdateHUD();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }

        if (isPaused) return;

        if (timerStarted)
        {
            timer += Time.deltaTime;
            if (timer >= reloadTime[currentWeapon])
            {
                timerStarted = false;
                canShoot = true;
            }
        }

        rayFromPlayer = playersCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 1000));
        Debug.DrawRay(rayFromPlayer.origin, rayFromPlayer.direction * 100, Color.red);

        if (Input.GetKey(KeyCode.F))
        {
            if ((currentWeapon == WEAPON_GUN || currentWeapon == WEAPON_AUTO_GUN) && ammos[currentWeapon] >= 1 && canShoot)
            {
                ammos[currentWeapon]--;
                GetComponent<AudioSource>().Play();

                if (Physics.Raycast(rayFromPlayer, out hit, 100))
                {
                    Vector3 positionOfImpact = hit.point;
                    Instantiate(sparksAtImpact, positionOfImpact, Quaternion.identity);

                    if (hit.collider.gameObject.tag == "target")
                    {
                        hit.collider.gameObject.GetComponent<ManageNPC2>().gotHit();
                    }
                }

                canShoot = false;
                timer = 0.0f;
                timerStarted = true;
            }

            if (currentWeapon == WEAPON_GRENADE && ammos[WEAPON_GRENADE] >= 1 && canShoot)
            {
                ammos[currentWeapon]--;
                GameObject launcher = GameObject.Find("launcher");
                GameObject grenadeF = (GameObject)(Instantiate(grenade, launcher.transform.position, Quaternion.identity));
                grenadeF.GetComponent<Rigidbody>().AddForce(launcher.transform.forward * 25);
                canShoot = false;
                timer = 0.0f;
                timerStarted = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (hasWeapon[WEAPON_GUN] && hasWeapon[WEAPON_AUTO_GUN] && hasWeapon[WEAPON_GRENADE])
            {
                currentWeapon++;
                if (currentWeapon > 2) currentWeapon = 0;
            }
            else if (hasWeapon[WEAPON_GUN] && hasWeapon[WEAPON_AUTO_GUN])
            {
                if (currentWeapon == WEAPON_GUN) currentWeapon = WEAPON_AUTO_GUN;
                else currentWeapon = WEAPON_GUN;
            }
            else if (hasWeapon[WEAPON_GUN] && hasWeapon[WEAPON_GRENADE])
            {
                if (currentWeapon == WEAPON_GUN) currentWeapon = WEAPON_GRENADE;
                else currentWeapon = WEAPON_GUN;
            }
            else if (hasWeapon[WEAPON_AUTO_GUN] && hasWeapon[WEAPON_GRENADE])
            {
                if (currentWeapon == WEAPON_AUTO_GUN) currentWeapon = WEAPON_GRENADE;
                else currentWeapon = WEAPON_AUTO_GUN;
            }
        }

        UpdateHUD();
    }

    public void TogglePause()
    {
        SetPauseState(!isPaused);
    }

    public void SetPauseState(bool paused)
    {
        isPaused = paused;
        Time.timeScale = isPaused ? 0f : 1f;

        FirstPersonController fps = GetComponentInParent<FirstPersonController>();
        if (fps != null)
        {
            fps.enabled = !isPaused;
        }

        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;

        if (pausePanel != null) pausePanel.SetActive(isPaused);
        if (pauseButtonText != null) pauseButtonText.text = isPaused ? "Resume (P)" : "Pause (P)";
    }

    public void OnMaxAmmoChanged(int index)
    {
        int multiplier = 2;
        if (index == 1) multiplier = 5;
        else if (index == 2) multiplier = 10;

        for (int i = 0; i < 3; i++)
        {
            maxAmmos[i] = baseMaxAmmos[i] * multiplier;
        }
        UpdateHUD();
    }

    public void OnReloadTimeChanged(int index)
    {
        float multiplier = 0.5f;
        if (index == 1) multiplier = 1.0f;
        else if (index == 2) multiplier = 2.0f;

        for (int i = 0; i < 3; i++)
        {
            reloadTime[i] = baseReloadTime[i] * multiplier;
        }
        UpdateHUD();
    }

    public void ResetScore()
    {
        score = 0;
        UpdateHUD();
    }

    public void UpdateHUD()
    {
        GameObject userInfoObj = GameObject.Find("userInfo");
        if (userInfoObj != null)
        {
            userInfoObj.GetComponent<TextMeshProUGUI>().text = weaponName[currentWeapon] + " (" + ammos[currentWeapon] + "/" + maxAmmos[currentWeapon] + ")";
        }

        GameObject scoreInfoObj = GameObject.Find("scoreInfo");
        if (scoreInfoObj != null)
        {
            scoreInfoObj.GetComponent<TextMeshProUGUI>().text = "Spheres: " + score + "/10";
        }

        if (gunAmmoText != null)
        {
            gunAmmoText.text = "Gun Ammo: " + ammos[WEAPON_GUN];
        }

        if (maxAmmoText != null)
        {
            maxAmmoText.text = "Max Ammo: " + maxAmmos[currentWeapon];
        }
    }

    public void manageCollisions(ControllerColliderHit hit)
    {
        string pickupTag = hit.collider.gameObject.tag;
        int weaponIndex = -1;

        if (pickupTag == "ammo_gun")
        {
            weaponIndex = WEAPON_GUN;
        }
        else if (pickupTag == "ammo_automatic_gun")
        {
            weaponIndex = WEAPON_AUTO_GUN;
        }
        else if (pickupTag == "ammo_grenade")
        {
            weaponIndex = WEAPON_GRENADE;
        }
        else if (pickupTag == "health_pack")
        {
            GameObject.Find("FPSController").GetComponent<ManagePlayerHealth>().increaseHealth(50);
            Destroy(hit.collider.gameObject);
            return;
        }
        else if (pickupTag == "pick_me")
        {
            Destroy(hit.collider.gameObject);
            score++;
            UpdateHUD();
            if (score >= 10)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                SceneManager.LoadScene("winScene");
            }
            return;
        }

        if (weaponIndex != -1)
        {
            ammos[weaponIndex] = Mathf.Min(ammos[weaponIndex] + 5, maxAmmos[weaponIndex]);
            Destroy(hit.collider.gameObject);
            UpdateHUD();
        }
    }
}