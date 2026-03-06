using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private float moveInput;
    private float keyboardInput;
    private bool isButtonMoving = false; // 🔥 KUNCI UTAMA

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Attack")]
    public int attackDamage = 20;
    public float attackRange = 1.2f;
    public LayerMask enemyLayer;

    [Header("UI")]
    public PlayerUIController uiController;

    [Header("Sound Effect")]
    public AudioSource audioSource;
    public AudioClip attackSFX;
    public AudioClip deathSFX;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;
        uiController?.UpdateHealth(currentHealth);
    }

    void Update()
    {
        if (isDead) return;

        // ===== KEYBOARD INPUT =====
        keyboardInput = Input.GetAxisRaw("Horizontal");

        if (!isButtonMoving) // 🔥 keyboard hanya aktif jika button tidak ditekan
        {
            moveInput = keyboardInput;
        }

        // flip sprite
        if (moveInput != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);

        anim.SetBool("isRun", moveInput != 0);

        if (Input.GetKeyDown(KeyCode.J))
            Attack();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    // ================= BUTTON INPUT =================

    public void MoveLeft()
    {
        if (isDead) return;
        isButtonMoving = true;
        moveInput = -1;
    }

    public void MoveRight()
    {
        if (isDead) return;
        isButtonMoving = true;
        moveInput = 1;
    }

    public void StopMove()
    {
        isButtonMoving = false;
        moveInput = 0;
    }

    public void Attack()
    {
        if (isDead) return;

        anim.SetTrigger("isAttack");

        if (attackSFX != null)
            audioSource.PlayOneShot(attackSFX);

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            10f,
            enemyLayer
        );

        foreach (Collider2D enemy in enemies)
        {
            EnemyAI enemyAI = enemy.GetComponentInParent<EnemyAI>();
            if (enemyAI != null && enemyAI.attackPoint != null)
            {
                float dist = Vector2.Distance(transform.position, enemyAI.attackPoint.position);
                if (dist <= attackRange)
                    enemyAI.TakeDamage(attackDamage);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        uiController?.UpdateHealth(currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        if (deathSFX != null)
            audioSource.PlayOneShot(deathSFX);

        anim.SetBool("isDie", true);
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        uiController?.ShowGameOver();
        uiController?.HideControlButtons();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
