using UnityEngine;
using UnityEngine.AI;

public class ControlNPC2 : MonoBehaviour
{
    public GameObject target;
    public GameObject WP1, WP2, WP3, WP4;
    int WPCount;
    GameObject[] WayPoints;

    bool isWandering = true;
    bool isFollowingWayPoints = false;
    float timer;
    GameObject wanderingTarget;

    Animator anim;
    AnimatorStateInfo info;
    float patrolTimer;
    int nbWPReached = 0;
    Vector3 startingPosition;

    void Start()
    {
        anim = GetComponent<Animator>();
        target = new GameObject();
        patrolTimer = 0.0f;
        startingPosition = gameObject.transform.position;

        isWandering = false;
        isFollowingWayPoints = false;

        WP1 = GameObject.Find("WP1");
        WP2 = GameObject.Find("WP2");
        WP3 = GameObject.Find("WP3");
        WP4 = GameObject.Find("WP4");
        WayPoints = new GameObject[] { WP1, WP2, WP3, WP4 };
        WPCount = 0;

        for (int i = 0; i < WayPoints.Length; i++)
        {
            if (WayPoints[i] != null)
            {
                WayPoints[i].GetComponent<Renderer>().enabled = false;
            }
        }

        if (isWandering)
        {
            wanderingTarget = new GameObject("WanderingTarget");
            wanderingTarget.transform.position = new Vector3(20, 0, 20);
            target = wanderingTarget;
            GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
        }
    }

    void moveToNextWP()
    {
        WPCount++;
        if (WPCount > WayPoints.Length - 1) WPCount = 0;
    }

    void moveToRandomWP()
    {
        int previous = WPCount;
        int random = 0;
        do
        {
            random = Random.Range(0, WayPoints.Length);
        } while (random == previous);
        WPCount = random;
    }

    void wander()
    {
        Ray ray = new Ray();
        RaycastHit hit;
        ray.origin = transform.position + Vector3.up * 0.7f;
        float distanceToObstacle = 0;
        float castingDistance = 20;

        do
        {
            float randomDirectionX = Random.Range(-1.0f, 1.0f);
            float randomDirectionZ = Random.Range(-1.0f, 1.0f);
            ray.direction = transform.forward * randomDirectionZ + transform.right * randomDirectionX;
            Debug.DrawRay(ray.origin, ray.direction, Color.red);

            if (Physics.Raycast(ray.origin, ray.direction, out hit, castingDistance))
            {
                distanceToObstacle = hit.distance;
            }
            else
            {
                distanceToObstacle = castingDistance;
            }
        } while (distanceToObstacle < 1.0f);

        wanderingTarget.transform.position = ray.origin + ray.direction * (distanceToObstacle - 1);
        target = wanderingTarget;
        GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
    }

    void checkAhead()
    {
        Ray ray = new Ray();
        RaycastHit hit;
        float castingDistance = 2;
        ray.origin = transform.position + Vector3.up * 0.7f;
        ray.direction = transform.forward * castingDistance;
        Debug.DrawRay(ray.origin, ray.direction, Color.red);

        if (Physics.Raycast(ray.origin, ray.direction, out hit, castingDistance))
        {
            print("object in sight at " + hit.distance);
            wander();
        }
    }

    void Update()
    {
        info = anim.GetCurrentAnimatorStateInfo(0);
        listen();
        look();
        smell();

        //checkAhead();

        if (isWandering)
        {
            timer += Time.deltaTime;
            if (timer > 4)
            {
                timer = 0;
                //wander();
            }
        }

        if (info.IsName("patrol"))
        {
            target = WayPoints[WPCount];
            if (Vector3.Distance(transform.position, target.transform.position) < 1.5f)
            {
                moveToNextWP();
                //moveToRandomWP();
                nbWPReached++;
                if (nbWPReached >= 4)
                {
                    nbWPReached = 0;
                    anim.SetTrigger("startToGoBackToStart");
                }
            }
            GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
        }

        if (info.IsName("idle"))
        {
            patrolTimer += Time.deltaTime;
            if (patrolTimer > 5)
            {
                patrolTimer = 0;
                anim.SetTrigger("startPatrol");
            }
        }

        if (info.IsName("backToStart"))
        {
            GetComponent<NavMeshAgent>().SetDestination(startingPosition);
            if (Vector3.Distance(transform.position, startingPosition) < 1.5f)
            {
                anim.SetTrigger("hasReachedStart");
            }
        }

        if (info.IsName("followPlayer"))
        {
            target = GameObject.Find("FPSController");
            GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
        }
    }

    void listen()
    {
        float distance = Vector3.Distance(gameObject.transform.position, GameObject.Find("FPSController").transform.position);
        if (distance < 3)
        {
            anim.SetBool("canHearPlayer", true);
        }
        else
        {
            anim.SetBool("canHearPlayer", false);
        }
    }

    void look()
    {
        Ray ray = new Ray();
        RaycastHit hit;
        ray.origin = transform.position + Vector3.up * 0.7f;
        string objectInSight = "";
        float castingDistance = 20;
        ray.direction = transform.forward * castingDistance;
        Debug.DrawRay(ray.origin, ray.direction * castingDistance, Color.red);

        if (Physics.Raycast(ray.origin, ray.direction, out hit, castingDistance))
        {
            objectInSight = hit.collider.gameObject.name;
            if (objectInSight == "FPSController") anim.SetBool("canSeePlayer", true);
            else anim.SetBool("canSeePlayer", false);
        }
        else
        {
            anim.SetBool("canSeePlayer", false);
        }
    }

    void smell()
    {
        GameObject[] allBCs = GameObject.FindGameObjectsWithTag("BC");
        float minDistance = 2;
        bool detectedBC = false;

        for (int i = 0; i < allBCs.Length; i++)
        {
            if (Vector3.Distance(gameObject.transform.position, allBCs[i].transform.position) < minDistance)
            {
                detectedBC = true;
                break;
            }
        }

        if (detectedBC)
        {
            anim.SetBool("canSmellPlayer", true);
        }
        else
        {
            anim.SetBool("canSmellPlayer", false);
        }
    }
}