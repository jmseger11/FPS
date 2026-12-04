using UnityEngine;

public class SpawnHealthPacks : MonoBehaviour
{
    float timer = 0;
    GameObject[] healthPacks;
    public GameObject healthPack;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 10)
        {
            checkPacks();
            timer = 0;
        }
    }

    void checkPacks()
    {
        healthPacks = GameObject.FindGameObjectsWithTag("healthPack");
        if (healthPacks.Length == 0)
        {
            int randomPosition = Random.Range(1, 5);
            GameObject spawnPoint = GameObject.Find("HPSpawn" + randomPosition);
            if (spawnPoint != null)
            {
                GameObject t = Instantiate(healthPack, spawnPoint.transform.position, Quaternion.identity);
                t.tag = "healthPack";
                t.name = "healthPack";
            }
        }
    }
}