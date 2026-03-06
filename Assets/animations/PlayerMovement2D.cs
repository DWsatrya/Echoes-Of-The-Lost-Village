using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveX;        // input akhir
    private float buttonInput;  // input dari button

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // INPUT KEYBOARD
        float keyboardInput = Input.GetAxisRaw("Horizontal");

        // GABUNG INPUT (keyboard + button)
        moveX = keyboardInput + buttonInput;
        moveX = Mathf.Clamp(moveX, -1, 1);

        // ANIMASI
        anim.SetBool("isRun", moveX != 0);

        // FLIP KARAKTER
        if (moveX > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveX < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveX * speed, rb.velocity.y);
    }

    // ===== DIPANGGIL BUTTON =====
    public void MoveRight()
    {
        buttonInput = 1;
    }

    public void MoveLeft()
    {
        buttonInput = -1;
    }

    public void StopMove()
    {
        buttonInput = 0;
    }
}
