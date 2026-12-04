using UnityEngine;

public class NPC : MonoBehaviour
{
    int health;

    void Start()
    {
        health = 100;
    }

    public int getHealth()
    {
        return health;
    }

    public void decreaseHealth(int amount)
    {
        setHealth(health - amount);
    }

    public void setHealth(int amount)
    {
        health = amount;
        if (health <= 0)
        {
            destroyNPC();
        }
    }

    public void hitByOpponent(GameObject g, int amount)
    {
        setHealth(health - amount);
        if (health > 0 && g != null)
        {
            TeamMember tm = gameObject.GetComponent<TeamMember>();
            if (tm != null)
            {
                tm.attack(g);
            }
        }
    }

    void destroyNPC()
    {
        Destroy(gameObject);
    }
}