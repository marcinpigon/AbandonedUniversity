using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyZombie : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("AI Settings")]
    [Tooltip("The player to chase. Will auto-find if left null.")]
    public Transform target;
    [Tooltip("Distance at which the infected notices the player.")]
    public float chaseRange = 10f;
    [Tooltip("Distance at which it stops to attack.")]
    public float attackRange = 1.5f;
    [Tooltip("If true, the zombie must have a clear line of sight to start chasing.")]
    public bool requireLineOfSight = true;
    [Tooltip("The layers that act as walls/obstacles and block the zombie's vision.")]
    public LayerMask visionBlockingLayers;

    [Header("Components")]
    [Tooltip("Drag the child object with the Animator here. Auto-finds if null.")]
    public Animator animator;

    [Header("Patrol Settings")]
    [Tooltip("Empty game objects outlining a patrol route. Leave empty for random wandering.")]
    public Transform[] patrolPoints;
    private int currentPatrolIndex = 0;
    private Vector3 startPosition;

    private NavMeshAgent agent;
    private float timeSinceLastPathUpdate = 0f;
    private float pathUpdateInterval = 0.25f; // How often to recalculate path

    // Simple State Machine
    private enum ZombieState { Idle, Patrolling, Chasing, Attacking, Dead }
    private ZombieState currentState = ZombieState.Idle;

    private float attackCooldown = 1.5f; // Wait time for the attack animation to finish
    private float currentAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        // Horror tuning: Zombies should generally lumber slowly
        agent.speed = 1.5f;
        agent.stoppingDistance = attackRange - 0.2f;

        startPosition = transform.position;
    }

    void Update()
    {
        if (currentState == ZombieState.Dead || target == null) return;

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        switch (currentState)
        {
            case ZombieState.Idle:
                // ... (Existing Idle logic)
                if (distanceToTarget <= chaseRange)
                {
                    bool canSeePlayer = true;

                    if (requireLineOfSight)
                    {
                        // Cast a ray from the zombie's chest to the player's chest
                        Vector3 eyePosition = transform.position + Vector3.up * 1.5f;
                        Vector3 targetPosition = target.position + Vector3.up * 1f;
                        Vector3 directionToTarget = targetPosition - eyePosition;

                        // Check if a wall or solid object is in the way
                        if (Physics.Raycast(eyePosition, directionToTarget.normalized, distanceToTarget, visionBlockingLayers))
                        {
                            canSeePlayer = false; // Blocked by a wall
                        }
                    }

                    if (canSeePlayer)
                    {
                        ChangeState(ZombieState.Chasing);
                    }
                }
                break;

            case ZombieState.Chasing:
                bool playerLost = distanceToTarget > chaseRange * 1.5f;

                // Check if path got blocked (e.g. they locked the door on you)
                if (!playerLost && !agent.pathPending)
                {
                    if (agent.pathStatus == NavMeshPathStatus.PathPartial || agent.pathStatus == NavMeshPathStatus.PathInvalid)
                    {
                        playerLost = true;
                    }
                }

                if (distanceToTarget <= attackRange)
                {
                    ChangeState(ZombieState.Attacking);
                }
                else if (playerLost) // Player escaped or locked Zombie out
                {
                    ChangeState(ZombieState.Patrolling);
                }
                else
                {
                    UpdatePathfinding();
                }
                break;

            case ZombieState.Patrolling:
                // Look for the player again
                if (distanceToTarget <= chaseRange)
                {
                    bool canSeePlayer = true;
                    if (requireLineOfSight)
                    {
                        Vector3 eyePosition = transform.position + Vector3.up * 1.5f;
                        Vector3 targetPosition = target.position + Vector3.up * 1f;
                        if (Physics.Raycast(eyePosition, (targetPosition - eyePosition).normalized, distanceToTarget, visionBlockingLayers))
                        {
                            canSeePlayer = false;
                        }
                    }

                    if (canSeePlayer)
                    {
                        // Make sure we can actually reach them now (is door unlocked?)
                        NavMeshPath path = new NavMeshPath();
                        agent.CalculatePath(target.position, path);
                        if (path.status == NavMeshPathStatus.PathComplete)
                        {
                            ChangeState(ZombieState.Chasing);
                            break;
                        }
                    }
                }

                // Keep moving between patrol points or wandering
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    GetNextPatrolPoint();
                }
                break;

            case ZombieState.Attacking:
                // Wait for the attack animation to physically finish before doing anything else
                currentAttackTime += Time.deltaTime;

                if (currentAttackTime >= attackCooldown)
                {
                    if (distanceToTarget > attackRange)
                    {
                        ChangeState(ZombieState.Chasing);
                    }
                    else
                    {
                        // If they are still close, attack again!
                        ChangeState(ZombieState.Attacking);
                    }
                }
                break;
        }
    }

    private void ChangeState(ZombieState newState)
    {
        currentState = newState;

        if (animator != null)
        {
            // Reset common triggers to prevent animation bugs
            animator.ResetTrigger("Attack");

            switch (newState)
            {
                case ZombieState.Idle:
                    animator.SetBool("IsChasing", false);
                    break;
                case ZombieState.Patrolling:
                    animator.SetBool("IsChasing", true); // Reuse walk anim
                    agent.speed = 0.8f; // Move slowly when searching
                    agent.isStopped = false;
                    GetNextPatrolPoint(); // Instantly start walking
                    break;
                case ZombieState.Chasing:
                    animator.SetBool("IsChasing", true);
                    agent.speed = 1.5f; // Return to standard chase speed
                    agent.isStopped = false; // Ensure agent is moving
                    break;
                case ZombieState.Attacking:
                    // Crucial: We do NOT set IsChasing to false here! 
                    // Setting it to false causes the Animator to instantly cancel the attack and go to Idle.
                    animator.SetTrigger("Attack");
                    agent.isStopped = true; // Stop moving while attacking
                    currentAttackTime = 0f; // Reset our timer
                    Debug.Log("Zombie triggered Attack animation!");
                    break;
            }
        }
    }

    private void UpdatePathfinding()
    {
        timeSinceLastPathUpdate += Time.deltaTime;
        if (timeSinceLastPathUpdate >= pathUpdateInterval)
        {
            agent.SetDestination(target.position);
            timeSinceLastPathUpdate = 0f;
        }
    }

    public void TakeDamage(float amount)
    {
        if (currentState == ZombieState.Dead) return;

        currentHealth -= amount;
        Debug.Log($"Zombie took {amount} damage! HP left: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Flinch animation makes guns feel powerful
            if (animator != null) animator.SetTrigger("Hit");

            // If shot while idle, instantly start chasing the player!
            if (currentState == ZombieState.Idle)
            {
                ChangeState(ZombieState.Chasing);
            }
        }
    }

    private void Die()
    {
        currentState = ZombieState.Dead;
        agent.isStopped = true;
        agent.enabled = false; // Disable NavMeshAgent so player can walk over the body

        Collider coll = GetComponent<Collider>();
        if (coll != null) coll.enabled = false; // Disable collision

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        Debug.Log("Zombie defeated.");
    }

    private void GetNextPatrolPoint()
    {
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        }
        else
        {
            // If no path is assigned, wander randomly around its spawn location!
            Vector2 rand = Random.insideUnitCircle * 8f;
            Vector3 randomTarget = startPosition + new Vector3(rand.x, 0, rand.y);
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomTarget, out hit, 10f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
    }
}