using System.Collections.Generic;
using UnityEngine;

//Look up table 
//Lista de todas las skins que hay en el juego, para poder acceder a ellas por id


[CreateAssetMenu(fileName = "SkinDatabase", menuName = "Shop/Skin Database")]


public class SkinDatabase : ScriptableObject
{
    [SerializeField] private List<SkinData> skins = new List<SkinData>();



    // Checkear IDs duplicados y construir un diccionario para acceder a las skins por ID
    private Dictionary<string, SkinData> lookup;


    // Para cuando se edita la lista en el inspector se actualize el diccionario
    private void OnValidate()
    {

        lookup = null;

    }

    private void BuildLookup()
    {
        lookup = new Dictionary<string, SkinData>();

        foreach (SkinData skin in skins)
        {
            if (skin == null) continue; // Vacia espacios en la lista

            if (lookup.ContainsKey(skin.skinId))
            {
                Debug.LogError($"Duplicate skin ID '{skin.skinId}' in {name}", this);
                continue;
            }

            lookup.Add(skin.skinId, skin);
        }
    }



    // Devuelve la skin con este ID, o null si ninguna skin lo tiene 
    public SkinData Get(string skinId)
    {
        if (lookup == null) BuildLookup();

        lookup.TryGetValue(skinId, out SkinData skin);
        return skin;
    }
}

