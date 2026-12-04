using UnityEngine;
using UnityEngine.VFX;

public class ActivarParticulas : MonoBehaviour
{
    [SerializeField] VisualEffect[] efectos;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            foreach (VisualEffect efecto in efectos)
            {
                efecto.Play();
            }
        }
    }
}
