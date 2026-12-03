using UnityEngine;
using UnityEngine.AI;

public class ControlNPC : MonoBehaviour
{
    public GameObject target;
    public GameObject WP1, WP2, WP3, WP4;
    int WPCount;
    GameObject[] WayPoints;

    bool isWandering = true;
    bool isFollowingWayPoints = false;
    float timer;
    GameObject wanderingTarget;

    void Start()
    {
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
        checkAhead();

        timer += Time.deltaTime;
        if (timer > 4)
        {
            timer = 0;
            wander();
        }

        if (isFollowingWayPoints)
        {
            target = WayPoints[WPCount];
            if (Vector3.Distance(transform.position, target.transform.position) < 1.0f)
            {
                //moveToNextWP();
                moveToRandomWP();
            }
            GetComponent<NavMeshAgent>().SetDestination(target.transform.position);
        }
    }
}