using UnityEngine;

public class GrenadeAmbush : MonoBehaviour
{
    public GameObject explosion;
    float time;
    bool hasExploded = false;

    void Update()
    {
        time += Time.deltaTime;
        if (time >= 3f && !hasExploded)
        {
            hasExploded = true;
            if (explosion != null)
            {
                Instantiate(explosion, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}