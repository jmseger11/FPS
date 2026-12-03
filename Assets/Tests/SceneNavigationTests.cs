using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class SceneNavigationTests
{
    // =========================================================
    // SCENE 1: offmesh (2 PlayMode Tests)
    // =========================================================

    [UnityTest]
    public IEnumerator Offmesh_SceneLoadsWithPlayerAndNavMeshAgent()
    {
        SceneManager.LoadScene("offmesh");
        yield return null; // Wait one frame for scene initialization

        Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("offmesh"));

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Assert.That(player, Is.Not.Null, "Player with tag 'Player' should exist in offmesh.");

        NavMeshAgent agent = Object.FindFirstObjectByType<NavMeshAgent>();
        Assert.That(agent, Is.Not.Null, "At least one NavMeshAgent should exist in offmesh.");
        Assert.That(agent.isOnNavMesh, Is.True, "NavMeshAgent should be placed on a baked NavMesh.");
    }

    [UnityTest]
    public IEnumerator Offmesh_NpcNavMeshAgentMovesTowardDestination()
    {
        SceneManager.LoadScene("offmesh");
        yield return null;

        // Unpause in case ManageWeapons2 starts the scene paused
        Time.timeScale = 1f;

        NavMeshAgent agent = Object.FindFirstObjectByType<NavMeshAgent>();
        Assert.That(agent, Is.Not.Null, "NavMeshAgent not found in offmesh.");

        Vector3 startPosition = agent.transform.position;

        // Wait 1.5 seconds of PlayMode time for AI movement / Off-Mesh Link traversal
        yield return new WaitForSeconds(1.5f);

        float distanceMoved = Vector3.Distance(startPosition, agent.transform.position);
        Assert.That(distanceMoved, Is.GreaterThan(0.1f), "NavMeshAgent should move across the scene over time.");
    }

    // =========================================================
    // SCENE 2: paths (2 PlayMode Tests)
    // =========================================================

    [UnityTest]
    public IEnumerator Paths_SceneLoadsWithPlayerAndPatrolAgent()
    {
        SceneManager.LoadScene("paths");
        yield return null;

        Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("paths"));

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Assert.That(player, Is.Not.Null, "Player with tag 'Player' should exist in paths.");

        NavMeshAgent agent = Object.FindFirstObjectByType<NavMeshAgent>();
        Assert.That(agent, Is.Not.Null, "At least one NavMeshAgent should exist in paths.");
        Assert.That(agent.isOnNavMesh, Is.True, "NavMeshAgent in paths should start on a valid NavMesh.");
    }

    [UnityTest]
    public IEnumerator Paths_NpcNavMeshAgentFollowsPathOverTime()
    {
        SceneManager.LoadScene("paths");
        yield return null;

        // Unpause in case ManageWeapons2 starts the scene paused
        Time.timeScale = 1f;

        NavMeshAgent agent = Object.FindFirstObjectByType<NavMeshAgent>();
        Assert.That(agent, Is.Not.Null, "NavMeshAgent not found in paths.");

        Vector3 initialPos = agent.transform.position;

        // Wait 1.5 seconds of PlayMode time for waypoint/path movement
        yield return new WaitForSeconds(1.5f);

        float distanceMoved = Vector3.Distance(initialPos, agent.transform.position);
        Assert.That(distanceMoved, Is.GreaterThan(0.1f), "NavMeshAgent should advance along its path over time.");
    }
}