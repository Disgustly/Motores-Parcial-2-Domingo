using UnityEngine;

// Put this on the Player root in the Level scene
public class SkinApplier : MonoBehaviour
{
    [SerializeField] private SkinDatabase database; // The same asset the shop uses

    private void Start()
    {
        // The skin the player equipped in the shop
        string equippedId = SkinSave.GetEquipped();
        SkinData skin = database != null ? database.Get(equippedId) : null;

        if (skin == null)
        {
            Debug.LogWarning($"SkinApplier: equipped skin '{equippedId}' not found. Using the default look.", this);
            return;
        }

        // Tint every renderer under the Player: a 3D model (MeshRenderer) or a sprite (SpriteRenderer)
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.material.color = skin.tint;
        }
    }
}


