using UnityEngine;

public class RewardPickup : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float pickupDistance = 0.4f;

    [Header("Reward")]
    // Match these exact names in the Inspector: "Health", "Shield", or "DoubleBullet"
    public string rewardName = "Health";
    public float abilityDuration = 6f;

    private Transform player;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, player.position) <= pickupDistance)
        {
            PlayerController playerScript = player.GetComponent<PlayerController>();

            if (playerScript != null)
            {
                if (rewardName == "Health")
                    playerScript.Heal(1);
                else if (rewardName == "Shield")
                    playerScript.ActivateShield(abilityDuration);
                else if (rewardName == "DoubleBullet")
                    playerScript.ActivateDoubleBullet(abilityDuration);
            }

            SoundManager.Instance?.PlayItemCollect();
            Destroy(gameObject);
        }
    }
}