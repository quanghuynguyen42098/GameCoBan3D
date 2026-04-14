using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class AttributesManager : MonoBehaviour
{
    [Header("STATS")]
    public int health;
    public int attack;

    [Header("CRITICAL")]
    public float critDamage = 1.5f;
    public float critChance = 0.5f;

    [Header("ENEMY DIE")]
    public bool isDead = false;
    public GameObject gemPrefab;

    // UI (chỉ dùng cho Enemy)
    private Slider healthSlider;
    private Transform healthCanvas;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        // CHỈ ENEMY MỚI CÓ HEALTH BAR
        if (!CompareTag("Enemy")) return;

        healthCanvas = transform.Find("Canvas");

        if (healthCanvas == null)
        {
            Debug.LogError("Không tìm thấy Canvas trong Enemy: " + gameObject.name);
            return;
        }

        Transform bar = healthCanvas.Find("HealthBar");

        if (bar == null)
        {
            Debug.LogError("Không tìm thấy HealthBar trong Canvas: " + gameObject.name);
            return;
        }

        healthSlider = bar.GetComponent<Slider>();

        if (healthSlider == null)
        {
            Debug.LogError("HealthBar không có Slider");
            return;
        }

        healthSlider.maxValue = health;
        healthSlider.value = health;
    }

    void Update()
    {
        // Chỉ Enemy mới xoay health bar
        if (CompareTag("Enemy") && healthCanvas != null && mainCamera != null)
        {
            healthCanvas.LookAt(
                healthCanvas.position + mainCamera.transform.forward
            );
        }
    }

    // =========================
    // NHẬN DAMAGE (QUAN TRỌNG)
    // =========================
    public void TakeDamage(int amount)
    {
        health -= amount;

        Debug.Log(gameObject.name + " take damage: " + amount);

        // Update UI nếu là Enemy
        if (CompareTag("Enemy") && healthSlider != null)
        {
            healthSlider.value = health;
        }

        // Chết
        if (health <= 0)
        {
            if (CompareTag("Enemy"))
                EnemyDie();
            else
                PlayerDie();
        }
    }

    // =========================
    // ENEMY CHẾT
    // =========================
    void EnemyDie()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log(gameObject.name + " Dead");

        // Tắt AI
        EnemyController enemyController = GetComponent<EnemyController>();
        if (enemyController != null)
            enemyController.enabled = false;

        // NavMesh
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Character Controller
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null)
            cc.enabled = false;

        // Collider
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        // Animation
        Animator animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.SetBool("isDead", true);
        }

        // Spawn gem
        if (gemPrefab != null)
        {
            Vector3 spawnPos = transform.position;

            GameObject gem = Instantiate(
                gemPrefab,
                spawnPos + Vector3.up * 2.5f,
                Quaternion.identity
            );

            gem.SetActive(true);

            // Optional: làm gem bật lên cho đẹp
            //Rigidbody rb = gem.GetComponent<Rigidbody>();
            //if (rb != null)
            //{
             //   rb.isKinematic = false;
             //   rb.AddForce(Vector3.up * 2f, ForceMode.Impulse);
           // }
        }

        Destroy(gameObject, 2f);
    }

    // =========================
    // PLAYER CHẾT
    // =========================
    void PlayerDie()
    {
        Debug.Log("Player Dead");

        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Tắt toàn bộ script khác
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (var s in scripts)
        {
            if (s != this) s.enabled = false;
        }

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
            anim.SetTrigger("Dead");

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        Destroy(gameObject, 3f);
    }

    // =========================
    // GÂY DAMAGE
    // =========================
    public void DealDamage(GameObject target)
    {
        AttributesManager atm = target.GetComponent<AttributesManager>();
        if (atm == null) return;

        float totalDamage = attack;

        // Crit
        if (Random.Range(0f, 1f) < critChance)
        {
            totalDamage *= critDamage;
            Debug.Log(gameObject.name + " Critical Hit!");
        }

        atm.TakeDamage((int)totalDamage);
    }
}