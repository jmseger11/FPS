using UnityEngine;
using UnityEngine.AI;

public class TeamMember : MonoBehaviour
{
    GameObject leader;
    Animator anim;
    AnimatorStateInfo info;
    float distanceToLeader;

    GameObject target;
    float distanceToTarget;
    int lastHitCycle = -1;

    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        if (gameObject.tag == "teamMember")
            leader = GameObject.Find("player");
        else
            leader = GameObject.Find("teamLeader");
    }

    public void attack(GameObject t)
    {
        target = t;
        lastHitCycle = -1;
        anim.SetBool("targetDestroyed", false);
        anim.SetTrigger("respondToAttack");
    }

    public void retreat()
    {
        target = null;
        lastHitCycle = -1;
        anim.SetTrigger("retreat");
    }

    void Update()
    {
        if (leader == null) return;

        info = anim.GetCurrentAnimatorStateInfo(0);
        distanceToLeader = Vector3.Distance(leader.transform.position, gameObject.transform.position);

        if (distanceToLeader < 5.0f)
            anim.SetBool("closeToLeader", true);
        else
            anim.SetBool("closeToLeader", false);

        if (info.IsName("idle"))
        {
            GetComponent<NavMeshAgent>().isStopped = true;
            lastHitCycle = -1;
        }

        if (info.IsName("moveTowardsLeader"))
        {
            GetComponent<NavMeshAgent>().SetDestination(leader.transform.position);
            GetComponent<NavMeshAgent>().isStopped = false;
            lastHitCycle = -1;
        }

        if (info.IsName("goToTarget"))
        {
            lastHitCycle = -1;

            if (target != null)
            {
                GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
                GetComponent<NavMeshAgent>().isStopped = false;
                distanceToTarget = Vector3.Distance(target.transform.position, gameObject.transform.position);

                if (distanceToTarget < 1.8f)
                {
                    anim.SetBool("closeToTarget", true);
                    GetComponent<NavMeshAgent>().isStopped = true;
                }
                else
                {
                    anim.SetBool("closeToTarget", false);
                }
            }
            else
            {
                anim.SetBool("targetDestroyed", true);
            }
        }

        if (info.IsName("attackTarget"))
        {
            GetComponent<NavMeshAgent>().isStopped = true;

            if (target != null)
            {
                Vector3 lookPos = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
                transform.LookAt(lookPos);

                int currentCycle = Mathf.FloorToInt(info.normalizedTime);
                float cycleProgress = info.normalizedTime - currentCycle;

                if (cycleProgress >= 0.85f && currentCycle > lastHitCycle)
                {
                    lastHitCycle = currentCycle;
                    int damage = (gameObject.tag == "team2") ? 10 : 20;
                    NPC targetNPC = target.GetComponent<NPC>();
                    if (targetNPC != null)
                    {
                        targetNPC.hitByOpponent(gameObject, damage);
                    }
                }
            }
            else
            {
                anim.SetBool("targetDestroyed", true);
            }
        }
    }
}