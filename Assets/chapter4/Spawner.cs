using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject npc;
    float timer;
    public float spawningTime = 5.0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawningTime)
        {
            GameObject go = (GameObject)Instantiate(npc, transform.position, Quaternion.identity);
            timer = 0.0f;
        }
    }
}