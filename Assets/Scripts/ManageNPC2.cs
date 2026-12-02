using UnityEngine;
using System.Collections;

public class ManageNPC2 : MonoBehaviour
{
    private int health;
    private bool isDead;
    public GameObject smoke;

    void Start()
    {
        health = 100;
        isDead = false;
    }

    public void gotHit()
    {
        if (isDead) return;
        print("Got hit by bullet");
        GetComponent<ControlNPCFSM>().setGotHitParameter();
        health -= 50;
    }

    public void gotHitByGrenade()
    {
        if (isDead) return;
        print("Got hit by Grenade");
        GetComponent<ControlNPCFSM>().setGotHitParameter();
        health = 0;
    }

    public void Destroy()
    {
        isDead = true;
        /*print("Destroying " + gameObject.name);
        GameObject lastSmoke = (GameObject)(Instantiate(smoke, transform.position, Quaternion.identity));
        Destroy(lastSmoke, 3);
        Destroy(gameObject);*/
        GetComponent<ControlNPCFSM>().setLowHealthParameter();
        Destroy(gameObject, 5);
    }

    void Update()
    {
        if (health <= 0 && !isDead) Destroy();
    }
}