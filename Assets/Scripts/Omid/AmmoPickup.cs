using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Ammo Reward")]
    [SerializeField] private int ammoAmount = 3;

    [Header("Drop & Magnet Movement")]
    [SerializeField] private float popUpHeight = 0.6f;
    [SerializeField] private float hoverDelay = 0.35f;      // Brief pause/pop after headshot before flying
    [SerializeField] private float flySpeed = 14f;        // Speed as it travels to the player
    [SerializeField] private float spinSpeed = 120f;      // Visual rotation while flying
    [SerializeField] private float collectDistance = 0.8f;

    private Transform playerTransform;
    private PlayerShoot playerShoot;
    private Vector3 startPos;
    private Vector3 popTargetPos;
    private float spawnTime;

    private void Start()
    {
        spawnTime = Time.time;
        startPos = transform.position;
        popTargetPos = startPos + Vector3.up * popUpHeight;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerShoot = player.GetComponentInParent<PlayerShoot>();
            if (playerShoot == null)
            {
                playerShoot = player.GetComponentInChildren<PlayerShoot>();
            }
        }
    }

    private void Update()
    {
        // Spin smoothly while popping and flying
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        if (playerTransform == null)
            return;

        float elapsed = Time.time - spawnTime;

        // Phase 1: Pop slightly upward at the zombie's location so the player sees the drop
        if (elapsed < hoverDelay)
        {
            float t = elapsed / hoverDelay;
            transform.position = Vector3.Lerp(startPos, popTargetPos, Mathf.Sin(t * Mathf.PI * 0.5f));
            return;
        }

        // Phase 2: Fly straight toward the player in the truck
        Vector3 targetPos = playerTransform.position + Vector3.up * 0.5f;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, flySpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) <= collectDistance)
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (playerShoot != null)
        {
            playerShoot.AddReserveAmmo(ammoAmount);
        }

        Destroy(gameObject);
    }
}