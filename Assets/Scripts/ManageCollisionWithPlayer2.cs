using UnityEngine;
using System.Collections;

public class ManageCollisionWithPlayer2 : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        transform.GetChild(0).GetComponent<ManageWeapons2>().manageCollisions(hit);
    }
}