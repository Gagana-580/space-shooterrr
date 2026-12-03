using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public Vector2 minBounds = new Vector2(-8f, -4.5f);
    public Vector2 maxBounds = new Vector2(8f, 4.5f);

    [Header("Combat Settings")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;

    [Header("Health Settings")]
    public int maxHealth = 4;
    private int currentHealth;

    [Header("Special Abilities")]
    public float doubleBulletOffset = 0.25f;
    private float shieldTimer = 0f;
    private float doubleBulletTimer = 0f;
    private bool isShieldActive = false;
    private bool isDoubleBulletActive = false;

    private UIManager uiManager;

    void Start()
    {
        currentHealth = maxHealth;
        uiManager = FindFirstObjectByType<UIManager>();
    }

    void Update()
    {
        Move();
        HandleAbilityTimers();

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    void HandleAbilityTimers()
    {
        if (isShieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f)
            {
                isShieldActive = false;
                SoundManager.Instance?.PlaySpecialAbilityEnd();
            }
        }

        if (isDoubleBulletActive)
        {
            doubleBulletTimer -= Time.deltaTime;
            if (doubleBulletTimer <= 0f)
            {
                isDoubleBulletActive = false;
                SoundManager.Instance?.PlaySpecialAbilityEnd();
            }
        }
    }

    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(moveX, moveY, 0).normalized;
        transform.position += movement * moveSpeed * Time.deltaTime;

        float clampedX = Mathf.Clamp(transform.position.x, minBounds.x, maxBounds.x);
        float clampedY = Mathf.Clamp(transform.position.y, minBounds.y, maxBounds.y);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    void Shoot()
    {
        nextFireTime = Time.time + fireRate;

        if (fireballPrefab != null && firePoint != null)
        {
            if (isDoubleBulletActive)
            {
                Vector3 leftPos = firePoint.position + Vector3.left * doubleBulletOffset;
                Vector3 rightPos = firePoint.position + Vector3.right * doubleBulletOffset;
                Instantiate(fireballPrefab, leftPos, Quaternion.identity);
                Instantiate(fireballPrefab, rightPos, Quaternion.identity);
            }
            else
            {
                Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
            }

            SoundManager.Instance?.PlayPlayerShoot();
        }
    }

    // --- Reward Methods ---
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (uiManager != null)
        {
            uiManager.UpdateHealthDisplay(currentHealth);
        }
    }

    public void ActivateShield(float duration)
    {
        isShieldActive = true;
        shieldTimer = duration;
    }

    public void ActivateDoubleBullet(float duration)
    {
        isDoubleBulletActive = true;
        doubleBulletTimer = duration;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            TakeDamage();
            Destroy(other.gameObject);
        }
    }

    public void TakeDamage()
    {
        if (isShieldActive)
            return;

        currentHealth--;
        SoundManager.Instance?.PlayPlayerHit();

        if (uiManager != null)
        {
            uiManager.UpdateHealthDisplay(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        SoundManager.Instance?.PlayGameOver();
        Destroy(gameObject);

        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }
}