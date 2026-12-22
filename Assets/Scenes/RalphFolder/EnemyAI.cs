using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;        // drag the Player in

    [Header("Behaviour")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackRange = 2f;  // "close enough" to punch
    [SerializeField] private float attackCooldown = 2f;

    private Animator animator;
    private float attackTimer;

    private static readonly int SpeedHash  = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p == null) p = GameObject.Find("Player");   // your Player is Untagged, so find by name
            if (p != null) player = p.transform;
        }
    }

    private void Update()
    {
        attackTimer -= Time.deltaTime;
        if (player == null || animator == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;                       // ignore height, stay on the floor
        float dist = toPlayer.magnitude;

        if (dist > attackRange)
        {
            // Chase
            Vector3 dir = toPlayer.normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dir);   // face the player
            animator.SetFloat(SpeedHash, 1f);                    // -> Jogging
        }
        else
        {
            // In range: stop and punch
            animator.SetFloat(SpeedHash, 0f);                    // -> Idle
            if (attackTimer <= 0f)
            {
                animator.SetTrigger(AttackHash);                 // -> Punching
                attackTimer = attackCooldown;
            }
        }
    }
}