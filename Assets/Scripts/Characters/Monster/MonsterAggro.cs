using UnityEngine;

public class MonsterAggro : MonoBehaviour
{
    [Header("Player Detection")]
    public LayerMask player;
    public Collider2D PlayerChecker;
    public Rigidbody2D playerRb;
    public float detectRadius = 8f;
    public float loseSightRadius = 12f;

    [Header("Memory")]
    public float memoryDuration = 3f;
    public float provokeDuration = 8f;

    [Header("Runtime State")]
    [SerializeField] private float memoryTimer;
    [SerializeField] private float provokeTimer;
    [SerializeField] private bool provokedForever;

    private void Update()
    {
        if (provokeTimer > 0f) provokeTimer -= Time.deltaTime;
        FindPlayer();
    }

    public bool FindPlayer()
    {

        float radius = playerRb != null ? loseSightRadius : detectRadius;
        PlayerChecker = Physics2D.OverlapCircle(this.transform.position, radius, player);

        if (PlayerChecker != null)
        {
            playerRb = PlayerChecker.transform.root.GetComponent<Rigidbody2D>();
            memoryTimer = memoryDuration;
            return true;
        }
        memoryTimer = Mathf.Max(0f, memoryTimer - Time.deltaTime);

        bool isProvoked = provokeTimer > 0f || provokedForever;
        if ((memoryTimer > 0f || isProvoked) && playerRb != null) return true;

        playerRb = null;
        return false;
    }

    public void Provoke()
    {
        if (provokeDuration <= 0f) provokedForever = true;
        else provokeTimer = Mathf.Max(provokeTimer, provokeDuration);

        if (playerRb != null) return;

        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null) playerRb = found.transform.root.GetComponent<Rigidbody2D>();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, detectRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(this.transform.position, loseSightRadius);
    }

}
