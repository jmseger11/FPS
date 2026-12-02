using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class ControlNPCFSM : MonoBehaviour
{
    private Animator anim;
    private NavMeshAgent agent;
    private Ray ray;
    private RaycastHit hit;
    private AnimatorStateInfo info;
    private string objectInSight;
    private float distance;
    private GameObject gun;

    public Vector3 direction;
    public bool isInTheFieldOfView;
    public bool noObjectBetweenNPCAndPlayer = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        gun = transform.Find("hand_gun").gameObject;
        gun.SetActive(false);
    }

    void Update()
    {
        Vector3 playerPos = GameObject.Find("FPSController").transform.position;
        Vector3 flatPlayerPos = new Vector3(playerPos.x, transform.position.y, playerPos.z);
        direction = (flatPlayerPos - transform.position).normalized;

        isInTheFieldOfView = (Vector3.Dot(transform.forward, direction) > .7f);

        Vector3 rayStart = transform.position + Vector3.up + transform.forward * 0.6f;
        Debug.DrawRay(rayStart, direction * 100, Color.green);
        Debug.DrawRay(rayStart, transform.forward * 100, Color.blue);

        if (Physics.Raycast(rayStart, direction, out hit, 100f))
        {
            if (hit.collider.gameObject.tag == "Player") noObjectBetweenNPCAndPlayer = true;
            else noObjectBetweenNPCAndPlayer = false;
        }
        else noObjectBetweenNPCAndPlayer = false;

        if (noObjectBetweenNPCAndPlayer && isInTheFieldOfView)
        {
            anim.SetBool("canSeePlayer", true);
            transform.LookAt(GameObject.Find("playerMiddle").transform);
        }
        else anim.SetBool("canSeePlayer", false);

        distance = Vector3.Distance(gameObject.transform.position, GameObject.Find("FPSController").transform.position);
        bool withinReach = (distance < 1.5f);
        anim.SetBool("withinArmsReach", withinReach);

        ray.origin = transform.position + Vector3.up;
        ray.direction = transform.forward;
        info = anim.GetCurrentAnimatorStateInfo(0);

        /*
        objectInSight = "";
        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);

        if (Physics.Raycast(ray.origin, ray.direction * 100, out hit))
        {
            objectInSight = hit.collider.gameObject.tag;
            print("Object in Sight " + objectInSight);

            if (objectInSight == "Player")
            {
                anim.SetBool("canSeePlayer", true);
                print("Just saw the Player");
            }
        }
        */

        if (info.IsName("IDLE"))
        {
            agent.isStopped = true;
            print("We are in the IDLE state");
        }
        else if (info.IsName("ATTACK_CLOSE_RANGE"))
        {
            agent.isStopped = true;
            if (info.normalizedTime % 1.0 >= .98)
            {
                GameObject.Find("FPSController").GetComponent<ManagePlayerHealth>().decreaseHealth(5);
            }
        }
        else if (info.IsName("HIT"))
        {
            agent.isStopped = true;
        }
        else if (info.IsName("SHOOT"))
        {
            agent.isStopped = true;
            if (anim.IsInTransition(0) && anim.GetNextAnimatorStateInfo(0).IsName("FOLLOW_PLAYER")) gun.SetActive(false);
            else gun.SetActive(true);
            transform.LookAt(GameObject.Find("playerMiddle").transform);
            if (info.normalizedTime % 1.0 >= .98)
            {
                GameObject.Find("FPSController").GetComponent<ManagePlayerHealth>().decreaseHealth(5);
            }
        }
        else if (info.IsName("DIE"))
        {
            agent.isStopped = true;
            gun.SetActive(false);
        }
        else if (info.IsName("FOLLOW_PLAYER"))
        {
            agent.destination = GameObject.Find("playerMiddle").transform.position;
            agent.isStopped = false;
            print("We are in the FOLLOW_PLAYER state");
        }
    }

    public void setGotHitParameter()
    {
        anim.SetTrigger("gotHit");
    }

    public void setLowHealthParameter()
    {
        anim.SetBool("lowHealth", true);
    }
}