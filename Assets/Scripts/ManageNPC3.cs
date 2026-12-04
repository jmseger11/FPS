using UnityEngine;

public class ManageNPC3 : MonoBehaviour
{
    Animator anim;
    float health = 100;
    int ammos = 100;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public float getHealth()
    {
        return health;
    }

    public void setHealth(float newHealth)
    {
        health = newHealth;
        anim.SetFloat("health", health);
    }

    public void decreaseAmmo()
    {
        // Note: For faster testing of lookForAmmos, the book temporarily uses: ammos -= 40;
        ammos--;
        if (ammos <= 0) ammos = 0;
    }

    public void setAmmos(int newAmmos)
    {
        ammos = newAmmos;
    }

    public int getAmmos()
    {
        return ammos;
    }

    void Update()
    {
        setHealth(health - Time.deltaTime * 0.5f);
        if (health < 0) setHealth(0);
    }
}