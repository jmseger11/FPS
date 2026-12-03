using UnityEngine;

public class GenerateMaze : MonoBehaviour
{
    public GameObject wall, player, npc_guard;
    public GameObject ammoGunPrefab;
    public GameObject ammoAutoGunPrefab;
    public GameObject ammoGrenadePrefab;
    public GameObject healthPackPrefab;

    // 0 = empty, 1 = wall, 2 = player, 3 = guard
    // 4 = gun ammo, 5 = auto gun ammo, 6 = grenade ammo, 7 = health pack
    private int[,] worldMap = new int[,]
    {
        {1,1,1,1,1,1,1,1,1,1},
        {1,2,0,4,0,7,0,3,0,1},
        {1,0,0,0,0,0,0,0,5,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,0,0,0,1,1,0,6,0,1},
        {1,3,0,5,1,1,0,0,7,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,4,0,0,0,6,0,0,0,1},
        {1,3,0,0,7,0,4,5,3,1},
        {1,1,1,1,1,1,1,1,1,1},
    };

    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                GameObject t;
                Vector3 pickupPos = new Vector3(50 - i * 10, 1.0f, 50 - j * 10);

                if (worldMap[i, j] == 1)
                {
                    t = (GameObject)Instantiate(wall, new Vector3(50 - i * 10, 1.5f, 50 - j * 10), Quaternion.identity);
                    t.SetActive(true);
                }
                else if (worldMap[i, j] == 2)
                {
                    Vector3 spawnPos = new Vector3(50 - i * 10, 1.5f, 50 - j * 10);
                    GameObject existingPlayer = GameObject.Find("FPSController");
                    if (existingPlayer != null)
                    {
                        CharacterController cc = existingPlayer.GetComponent<CharacterController>();
                        if (cc != null) cc.enabled = false;
                        existingPlayer.transform.position = spawnPos;
                        existingPlayer.transform.rotation = Quaternion.identity;
                        if (cc != null) cc.enabled = true;
                    }
                    else
                    {
                        t = (GameObject)Instantiate(player, spawnPos, Quaternion.identity);
                        t.name = "FPSController";
                    }
                }
                else if (worldMap[i, j] == 3)
                {
                    t = (GameObject)Instantiate(npc_guard, new Vector3(50 - i * 10, 0.5f, 50 - j * 10), Quaternion.identity);
                }
                else if (worldMap[i, j] == 4 && ammoGunPrefab != null)
                {
                    Instantiate(ammoGunPrefab, pickupPos, Quaternion.identity);
                }
                else if (worldMap[i, j] == 5 && ammoAutoGunPrefab != null)
                {
                    Instantiate(ammoAutoGunPrefab, pickupPos, Quaternion.identity);
                }
                else if (worldMap[i, j] == 6 && ammoGrenadePrefab != null)
                {
                    Instantiate(ammoGrenadePrefab, pickupPos, Quaternion.identity);
                }
                else if (worldMap[i, j] == 7 && healthPackPrefab != null)
                {
                    Instantiate(healthPackPrefab, pickupPos, Quaternion.identity);
                }
            }
        }
    }
}