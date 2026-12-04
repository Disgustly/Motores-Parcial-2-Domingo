
using UnityEngine;

public class AreaDarknessTrigger : MonoBehaviour
{
    [SerializeField] private Material darknessMaterial;

    [SerializeField, Range(0f, 1f)]
    private float normalBrightness = 1f;

    [SerializeField, Range(0f, 1f)]
    private float darkBrightness = 0.9f;

    [SerializeField]
    private float transitionSpeed = 2f;

    private float targetBrightness;

    private void Start()
    {
        targetBrightness = normalBrightness;
        darknessMaterial.SetFloat("_Darkness", normalBrightness);
    }

    private void Update()
    {
        float current = darknessMaterial.GetFloat("_Darkness");

        float next = Mathf.Lerp(
            current,
            targetBrightness,
            Time.deltaTime * transitionSpeed
        );

        darknessMaterial.SetFloat("_Darkness", next);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetBrightness = darkBrightness;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetBrightness = normalBrightness;
        }
    }
}

