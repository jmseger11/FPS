using UnityEngine;
using UnityEngine.AI;

public class ControlNPC3 : MonoBehaviour
{
    public GameObject target;
    public GameObject gun;
    public Vector3 direction;
    public bool isInTheFieldOfView;
    public bool noObjectBetweenNPCAndPlayer = false;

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
    float shootTimer = 0;

    void Start()
    {
        anim = GetComponent<Animator>();

        Transform gunTransform = transform.Find("hand_gun");
        if (gunTransform != null)
        {
            gun = gunTransform.gameObject;
            gun.SetActive(false);
        }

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
        float ammos = GetComponent<ManageNPC3>().getAmmos();
        anim.SetFloat("ammos", ammos);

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

            shootTimer += Time.deltaTime;
            if (shootTimer >= 3)
            {
                if (anim.GetBool("canSeePlayer") && GetComponent<ManageNPC3>().getAmmos() > 0)
                {
                    anim.SetTrigger("startToShoot");
                    shootTimer = 0;
                    GetComponent<ManageNPC3>().decreaseAmmo();
                }
            }
        }

        if (info.IsName("lookForHealth"))
        {
            GameObject[] healthPacks = GameObject.FindGameObjectsWithTag("healthPack");
            if (healthPacks.Length == 0)
            {
                anim.SetBool("healthPackAvailable", false);
            }
            else
            {
                anim.SetBool("healthPackAvailable", true);
                float distanceToClosestPack = 1000f;
                int rankOfClosestPack = 0;

                for (int i = 0; i < healthPacks.Length; i++)
                {
                    float distanceToCurrentPack = Vector3.Distance(gameObject.transform.position, healthPacks[i].transform.position);
                    if (distanceToCurrentPack < distanceToClosestPack)
                    {
                        distanceToClosestPack = distanceToCurrentPack;
                        rankOfClosestPack = i;
                    }
                }

                target = healthPacks[rankOfClosestPack];
                if (target != null)
                {
                    GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
                    if (Vector3.Distance(gameObject.transform.position, target.transform.position) < 2f)
                    {
                        GetComponent<ManageNPC3>().setHealth(100);
                        Destroy(target);
                    }
                }
            }
        }

        if (info.IsName("flee"))
        {
            GameObject[] healthPacks = GameObject.FindGameObjectsWithTag("healthPack");
            if (healthPacks.Length == 0)
                anim.SetBool("healthPackAvailable", false);
            else
                anim.SetBool("healthPackAvailable", true);

            GameObject player = GameObject.Find("FPSController");
            if (player != null)
            {
                float minimumDistanceBetweenThem = 25f;
                Vector3 awayFromPlayer = (transform.position - player.transform.position);
                awayFromPlayer.y = 0f;
                awayFromPlayer = awayFromPlayer.normalized;

                Vector3 fleeDestination = transform.position + (awayFromPlayer * minimumDistanceBetweenThem);
                GetComponent<NavMeshAgent>().SetDestination(fleeDestination);
            }
        }

        if (info.IsName("lookForAmmos"))
        {
            target = GameObject.Find("ammoPack");
            GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
            if (Vector3.Distance(gameObject.transform.position, target.transform.position) < 2)
            {
                GetComponent<ManageNPC3>().setAmmos(100);
            }
        }

        if (info.IsName("dies"))
        {
            GetComponent<NavMeshAgent>().isStopped = true;
            Destroy(gameObject, 3);
        }

        if (info.IsName("goToAmbushSpot"))
        {
            target = GameObject.Find("ambush_start");
            GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
            GetComponent<NavMeshAgent>().speed = 5.5f;
            float distance = Vector3.Distance(gameObject.transform.position, target.transform.position);
            if (distance < 2.5f)
            {
                anim.SetTrigger("reachedAmbush");
            }
        }
        else
        {
            GetComponent<NavMeshAgent>().speed = 3.5f;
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
        GameObject player = GameObject.Find("FPSController");
        if (player == null) return;

        Vector3 flatNPC = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatPlayer = new Vector3(player.transform.position.x, 0f, player.transform.position.z);
        direction = (flatPlayer - flatNPC).normalized;

        isInTheFieldOfView = (Vector3.Dot(transform.forward.normalized, direction) > 0.7f);
        Debug.DrawRay(transform.position + Vector3.up * 0.7f, direction * 20f, Color.green);
        Debug.DrawRay(transform.position + Vector3.up * 0.7f, transform.forward * 20f, Color.blue);

        Vector3 rayOrigin = transform.position + Vector3.up * 0.7f;
        Vector3 rayTarget = player.transform.position + Vector3.up * 0.7f;
        Vector3 rayDir = (rayTarget - rayOrigin).normalized;

        RaycastHit hit;
        float castingDistance = 20f;
        if (Physics.Raycast(rayOrigin, rayDir, out hit, castingDistance))
        {
            string objectInSight = hit.collider.gameObject.name;
            if (objectInSight == "FPSController" && isInTheFieldOfView)
            {
                noObjectBetweenNPCAndPlayer = true;
                anim.SetBool("canSeePlayer", true);
            }
            else
            {
                noObjectBetweenNPCAndPlayer = false;
                anim.SetBool("canSeePlayer", false);
            }
        }
        else
        {
            noObjectBetweenNPCAndPlayer = false;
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

    public void playerEnteredAmbushArea()
    {
        anim.SetTrigger("goToAmbush");
    }
}