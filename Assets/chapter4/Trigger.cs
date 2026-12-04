using UnityEngine;

public class Trigger : MonoBehaviour
{
    void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.name == "FPSController")
        {
            GameObject.Find("NPC3").GetComponent<ControlNPC3>().playerEnteredAmbushArea();
        }
    }
}