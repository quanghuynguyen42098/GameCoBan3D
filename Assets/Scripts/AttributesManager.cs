using UnityEngine;

public class AttributesManager : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 100;   // Máu tối đa
    public int health;            // Máu hiện tại
    public int attack = 10;       // Damage mỗi hit

    [Header("Critical")]
    public float critDamage = 1.5f;
    public float critChance = 0.5f;

    void Start()
    {
        // Khi spawn → máu = 100
        health = maxHealth;
    }

    // ====== NHẬN DAMAGE ======
    public void TakeDamage(int amount)
    {
        health -= amount;

        Debug.Log(gameObject.name + " took " + amount + " damage. HP: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " is Dead");

        // 👉 Sau này bạn có thể thêm animation chết ở đây
        Destroy(gameObject);
    }

    // ====== GÂY DAMAGE ======
    public void DealDamage(GameObject target)
    {
        AttributesManager targetAttr = target.GetComponent<AttributesManager>();

        if (targetAttr == null) return;

        float totalDamage = attack;

        // Crit
        if (Random.Range(0f, 1f) < critChance)
        {
            totalDamage *= critDamage;
            Debug.Log("Critical Hit!");
        }

        targetAttr.TakeDamage((int)totalDamage);
    }
}