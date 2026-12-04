using UnityEngine;

public class MeleeMouse : MonoBehaviour
{
    [SerializeField] private string typeName = "Melee"; //Comando para compartir stats entre todos los ratones del mismo tipo
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float waitTimeAtEnds = 0.5f;

    private MeleeMouseStats stats; 
    private int currentLife;       
    private bool movingToB = true;
    private float waitTimer;

    public int CurrentLife => currentLife;

    private void Awake()
    {
        stats = MeleeMouseFactory.Get(typeName);
        currentLife = stats.MaxLife;
    }

    private void Start()
    {
        transform.position = pointA.position;
    }







    private void Update()
    {
        //Pausa de patrulla
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }


        Vector3 target = movingToB ? pointB.position : pointA.position;


        // Velocidad de factory
        transform.position = Vector3.MoveTowards(transform.position, target, stats.Speed * Time.deltaTime);

        //da la vuelta
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            movingToB = !movingToB;
            waitTimer = waitTimeAtEnds;
        }
    }

    
    public void TakeDamage(int amount)
    {
        currentLife -= amount;          //Daño

        if (currentLife <= 0)
        {
            Destroy(gameObject);
        }
    }

    //Tocar al jugador - 1 vida
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.LoseLife();
        }
    }

















    //test
    //[ContextMenu("Take 1 Damage (Test)")]
   // private void TakeTestDamage()
    //{
      //  TakeDamage(1);
    //}
}

