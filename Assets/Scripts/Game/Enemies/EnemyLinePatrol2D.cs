using UnityEngine;

public class EnemyLinePatrol2D : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float waitTimeAtEnds = 0.5f;

    private Vector2 target;
    private float waitTimer;

    void Start()
    {
  
        transform.position = pointA.position;
        target = pointB.position;
    }

    void Update()
    {
        // Pausa
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

       
        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        // Cambiar al otro punto
        if (Vector2.Distance(transform.position, target) < 0.01f)
        {
            target = (target == (Vector2)pointA.position) ? pointB.position : pointA.position;
            waitTimer = waitTimeAtEnds;
        }
    }

    // -1 vida jugador
    private void OnTriggerEnter2D(Collider2D other)
    {
      


        if (!other.CompareTag("Player")) return;

        // Llamar al método LoseLife() del LivesManager para restar una vida al jugador
        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.LoseLife();
        }
    }



    void OnDrawGizmos()
    {
        if (pointA == null || pointB == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pointA.position, pointB.position);
        Gizmos.DrawWireSphere(pointA.position, 0.2f);
        Gizmos.DrawWireSphere(pointB.position, 0.2f);
    }
}


