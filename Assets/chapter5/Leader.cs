using UnityEngine;
using UnityEngine.AI;

public class Leader : MonoBehaviour
{
    GameObject[] teamMembers;
    int nbTeamMembers, nbTargets;

    Animator anim;
    AnimatorStateInfo info;
    float distanceToTarget;
    float patrolTimer = 0.0f;
    int WPIndex;
    GameObject[] WPs;

    void Start()
    {
        WPIndex = 0;
        WPs = new GameObject[] {
            GameObject.Find("WP0"),
            GameObject.Find("WP1"),
            GameObject.Find("WP2"),
            GameObject.Find("WP3")
        };

        anim = gameObject.GetComponent<Animator>();

        if (gameObject.name == "player")
            teamMembers = GameObject.FindGameObjectsWithTag("teamMember");
        else
            teamMembers = GameObject.FindGameObjectsWithTag("team2");

        nbTeamMembers = teamMembers.Length;
    }

    public void attack()
    {
        GameObject[] allTargets;
        if (gameObject.name == "teamLeader")
            allTargets = GameObject.FindGameObjectsWithTag("teamMember");
        else
            allTargets = GameObject.FindGameObjectsWithTag("team2");

        nbTargets = allTargets.Length;
        int count = Mathf.Min(nbTeamMembers, nbTargets);

        for (int i = 0; i < count; i++)
        {
            if (teamMembers[i] != null && allTargets[i] != null)
            {
                teamMembers[i].GetComponent<TeamMember>().attack(allTargets[i]);
            }
        }
    }

    void retreat()
    {
        for (int i = 0; i < nbTeamMembers; i++)
        {
            if (teamMembers[i] != null)
            {
                teamMembers[i].GetComponent<TeamMember>().retreat();
            }
        }
    }

    void detectEnnemies()
    {
        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null && Vector3.Distance(gameObject.transform.position, playerObj.transform.position) < 10f)
        {
            anim.SetTrigger("closeToEnnemy");
            return;
        }

        GameObject[] playerSquad = GameObject.FindGameObjectsWithTag("teamMember");
        for (int i = 0; i < playerSquad.Length; i++)
        {
            if (Vector3.Distance(gameObject.transform.position, playerSquad[i].transform.position) < 10f)
            {
                anim.SetTrigger("closeToEnnemy");
                return;
            }
        }
    }

    void Update()
    {
        if (gameObject.name == "player")
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                attack();
            }

            if (Input.GetKeyDown(KeyCode.O))
            {
                retreat();
            }
        }
        else
        {
            patrolTimer += Time.deltaTime;
            info = anim.GetCurrentAnimatorStateInfo(0);

            if (info.IsName("idle"))
            {
                if (patrolTimer >= 5)
                {
                    patrolTimer = 0.0f;
                    anim.SetTrigger("startPatrolling");
                }
            }

            if (info.IsName("patrol"))
            {
                if (Vector3.Distance(gameObject.transform.position, WPs[WPIndex].transform.position) < 1.0f)
                {
                    WPIndex++;
                    if (WPIndex > 3) WPIndex = 0;
                }
                GetComponent<NavMeshAgent>().SetDestination(WPs[WPIndex].transform.position);
                GetComponent<NavMeshAgent>().isStopped = false;

                if (patrolTimer >= 4)
                {
                    detectEnnemies();
                    patrolTimer = 0.0f;
                }
            }

            if (info.IsName("attack"))
            {
                GetComponent<NavMeshAgent>().isStopped = true;
            }
        }
    }
}