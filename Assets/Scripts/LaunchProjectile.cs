using UnityEngine;

public class LaunchProjectile : MonoBehaviour
{
    public GameObject projectile;
    public GameObject target;
    public static float projectileForce = 1000f;
    public static float fireInterval = 2.0f;
    float time;

    void Update()
    {
        time += Time.deltaTime;
        if (time >= fireInterval)
        {
            time = 0;
            transform.LookAt(target.transform);
            GameObject t = Instantiate(projectile, transform.position, Quaternion.identity);
            t.GetComponent<Rigidbody>().AddForce(transform.forward * projectileForce);
            Destroy(t, 3);
        }
    }
}