using UnityEngine;

public class CloudGlow : MonoBehaviour
{
    [Header("Glow Settings")]
    public float glowSpeed = 3f;

    [Header("Renderer")]
    public Renderer cloudRenderer;

    private float currentGlow = 0f;
    private float targetGlow = 0f;

    private MaterialPropertyBlock propertyBlock;

    private static readonly int GlowOnOffID =
        Shader.PropertyToID("_GlowON_OFF");

    void Start()
    {
        propertyBlock = new MaterialPropertyBlock();

        if (cloudRenderer == null)
        {
            cloudRenderer = GetComponentInParent<Renderer>();
        }

        if (cloudRenderer == null)
        {
            Debug.LogError("CloudGlow: No Renderer assigned!");
            enabled = false;
            return;
        }

        ApplyGlow();
    }

    void Update()
    {
        currentGlow = Mathf.MoveTowards(
            currentGlow,
            targetGlow,
            glowSpeed * Time.deltaTime
        );

        ApplyGlow();
    }

    void ApplyGlow()
    {
        if (cloudRenderer == null)
            return;

        cloudRenderer.GetPropertyBlock(propertyBlock);

        // Only changes _GlowON/OFF from 0 to 1.
        propertyBlock.SetFloat(
            GlowOnOffID,
            currentGlow
        );

        cloudRenderer.SetPropertyBlock(propertyBlock);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetGlow = 1f;
            Debug.Log("Cloud Glow ON");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetGlow = 0f;
            Debug.Log("Cloud Glow OFF");
        }
    }
}