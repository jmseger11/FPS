using UnityEngine;
using System.Collections;

public class ManageCollisionWithPlayer : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        transform.GetChild(0).GetComponent<ManageWeapons>().manageCollisions(hit);
    }
}