using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private int lives = 3;
    private bool isGrounded = false;
    private bool isCollision = false;
    private Animator animator;
    public float knockbackForce = 6f;
    public float knockbackDuration = 0.2f;
    public GameObject explosionPrefab;
    private Vector3 positionBeforeHit;
    private bool isKnockback = false;
    public float returnDuration = 0.3f;
    public HeartUI heartUI;
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip hitSound;
    public GameUIManager gameUIManager;
    private Vector3 startPosition;
    private int startLives;

    private float fireRate = 0.5f;
    private float nextShootTime = 0f;
    [SerializeField] private float gravityMultiplier = 2f;

    private Vector3 originalGravity;
    private bool isHolding = false;

    private void FixedUpdate()
    {
        if (isHolding)
        {
            Vector2 extraGravity =
                Physics2D.gravity * (gravityMultiplier - 1f);

            rb.AddForce(extraGravity, ForceMode2D.Force);
        }
    }

    public void OnPointerDown()
    {
        isHolding = true;
    }

    public void OnPointerUp()
    {
        isHolding = false;
    }

    void Start()
    {
        originalGravity = Physics.gravity;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        heartUI.UpdateHearts(lives);
        startPosition = transform.position;
        startLives = lives;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            animator.SetBool("isGrounded", isGrounded);
            audioSource.PlayOneShot(jumpSound);
        }
    }

    public void Shoot()
    {
        if (Time.time >= nextShootTime)
        {
            Debug.Log("shoot");
            nextShootTime = Time.time + fireRate;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isGrounded", isGrounded);

        } else if (collision.gameObject.CompareTag("Eagle"))
        {
            collsionWithEagle(collision);
            audioSource.PlayOneShot(hitSound);
        }
    }

    private void collsionWithEagle(Collision2D collision)
    {
        isCollision = true;
        positionBeforeHit = transform.position;
        if (!isGrounded)
        {
            positionBeforeHit.y = 0.0f;
        }
        Instantiate(explosionPrefab, collision.contacts[0].point, Quaternion.identity);
        lives--;
        heartUI.UpdateHearts(lives);
        StartCoroutine(KnockbackAndReturn(collision.transform));
        ResetCollisionBool(0.5f);
        collision.gameObject.SetActive(false);
        if (lives <= 0)
        {
            GameOver();
        }
    }

    IEnumerator KnockbackAndReturn(Transform enemy)
    {
        isKnockback = true;

        rb.linearVelocity = Vector2.zero;

        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        rb.linearVelocity = Vector2.zero;

        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            transform.position = Vector3.Lerp(startPos, positionBeforeHit, t);
            yield return null;
        }

        transform.position = positionBeforeHit;

        isKnockback = false;
    }


    void GameOver()
    {
        gameUIManager.ShowStartScreen();

    }

    IEnumerator ResetCollisionBool(float delay)
    {
        yield return new WaitForSeconds(delay);
        isCollision = false;
    }

    public void ResetPlayer()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;

        lives = startLives;
        heartUI.UpdateHearts(lives);

        isGrounded = true;
        isCollision = false;
        isKnockback = false;

        animator.SetBool("isGrounded", true);
        animator.SetBool("isCollision", false);
        animator.Play("Idle", 0, 0f);
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
