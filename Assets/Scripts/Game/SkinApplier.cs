using UnityEngine;

//Poner al jugador
public class SkinApplier : MonoBehaviour
{
    [SerializeField] private SkinDatabase database;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        // SpriteRenderer en el Player
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        // Leer el ID de la skin equipada guardada por la shop
        string equippedId = SkinSave.GetEquipped();
        SkinData skin = database.Get(equippedId);

        if (skin == null)
        {
            Debug.LogWarning($"Equipped skin '{equippedId}' not found. Using the default look.", this);
            return;
        }

        // Placeholder: color del Player.
        // Más adelante, cuando tengas modelos reales, también intercambia el sprite aquí, por ejemplo:
        // if (skin.previewSprite != null) spriteRenderer.sprite = skin.someGameSprite;
        spriteRenderer.color = skin.tint;
    }
}

