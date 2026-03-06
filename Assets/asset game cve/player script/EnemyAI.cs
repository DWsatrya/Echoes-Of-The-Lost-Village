using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol")]
    public float patrolSpeed = 2f;
    public float patrolDistance = 3f;

    [Header("Chase")]
    public float chaseSpeed = 3.5f;
    public float detectRange = 5f;

    [Header("Attack")]
    public float attackRange = 1.2f;
    public float attackCooldown = 1.5f;
    public int attackDamage = 10;

    [Header("Health")]
    public int maxHealth = 40;

    [Header("Layer")]
    public LayerMask playerLayer;

    [Header("Point")]
    public Transform attackPoint; // pastikan assign di inspector

    private int currentHealth;
    private Transform player;
    private Animator anim;
    private Rigidbody2D rb;

    private bool movingRight = true;
    private bool isDead = false;
    private bool isAttacking = false;

    private float leftLimit;
    private float rightLimit;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;

        float startX = transform.position.x;
        leftLimit = startX - patrolDistance;
        rightLimit = startX + patrolDistance;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            if (!isAttacking)
                StartAttack();
        }
        else if (!isAttacking && dist <= detectRange)
        {
            Chase();
        }
        else if (!isAttacking)
        {
            Patrol();
        }
    }

    // ================= PATROL =================

    void Patrol()
    {
        anim.SetBool("isRun", true);
        anim.SetBool("isAttack", false);

        float dir = movingRight ? 1 : -1;
        rb.velocity = new Vector2(dir * patrolSpeed, 0);

        if (transform.position.x >= rightLimit)
        {
            movingRight = false;
            SetFacing(-1);
        }
        else if (transform.position.x <= leftLimit)
        {
            movingRight = true;
            SetFacing(1);
        }
    }

    // ================= CHASE =================

    void Chase()
    {
        anim.SetBool("isRun", true);
        anim.SetBool("isAttack", false);

        float dir = player.position.x > transform.position.x ? 1 : -1;
        rb.velocity = new Vector2(dir * chaseSpeed, 0);

        SetFacing(dir);
    }

    // ================= ATTACK =================

    void StartAttack()
    {
        isAttacking = true;
        rb.velocity = Vector2.zero;

        anim.SetBool("isRun", false);
        anim.SetBool("isAttack", true);

        Invoke(nameof(DoAttack), 0.3f);
    }

    void DoAttack()
    {
        if (isDead) return;

        Collider2D hit = Physics2D.OverlapCircle(
            attackPoint.position,
            attackRange,
            playerLayer
        );

        if (hit != null)
            hit.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);

        Invoke(nameof(EndAttack), attackCooldown);
    }

    void EndAttack()
    {
        isAttacking = false;
        anim.SetBool("isAttack", false);
    }

    // ================= HEALTH =================

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;
        rb.velocity = Vector2.zero;

        anim.SetBool("isRun", false);
        anim.SetBool("isAttack", false);
        anim.SetBool("isDie", true);

        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 1.2f);
    }

    // ================= UTILITY =================

    void SetFacing(float dir)
    {
        transform.localScale = new Vector3(dir, 1, 1);

        if (attackPoint != null)
            attackPoint.localPosition = new Vector3(
                Mathf.Abs(attackPoint.localPosition.x) * dir,
                attackPoint.localPosition.y,
                attackPoint.localPosition.z
            );
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}
