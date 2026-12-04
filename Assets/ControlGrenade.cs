using UnityEngine;

public class ControlGrenade : StateMachineBehaviour
{
    public GameObject grenade;

    void Start()
    {
    }

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.gameObject.transform.LookAt(GameObject.Find("FPSController").gameObject.transform.position);
        GameObject clone = Instantiate(grenade, animator.rootPosition, Quaternion.identity) as GameObject;
        Rigidbody rb = clone.GetComponent<Rigidbody>();
        rb.AddForce(animator.gameObject.transform.forward * 1000);
    }
}