using UnityEngine;

// Un asset por skin. Ids tienen que matchear con todo lo demas

[CreateAssetMenu(fileName = "NewSkin", menuName = "Shop/Skin")]
public class SkinData : ScriptableObject
{

    public string skinId = "Skin2"; // Id unico de la skin, tiene que matchear con el id de la skin en el juego


    public string displayName = "Skin"; // Nombre que se muestra en la tienda
    public int price = 10;              // Precio

    public Sprite previewSprite;        // La imagen que se muestra en Shop


    public Color tint = Color.white;
}


