using UnityEngine;

public class YarnBallIdle : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 90f;   // Grados por segundo
    [SerializeField] private float bobHeight = 0.15f; // Altura de la flotación
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 startLocalPos;

    private void Start()
    {
        startLocalPos = transform.localPosition;
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);

        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = startLocalPos + Vector3.up * offset;
    }
}


