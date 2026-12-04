using UnityEngine;

public static class SkinSave
{
    // The skin everyone starts with. Its Skin Id in the shop must be exactly this.
    public const string DefaultSkinId = "Skin1";

    private const string EquippedKey = "EquippedSkin";

    // The default skin is always owned. Other skins are owned once bought.
    public static bool IsOwned(string skinId)
    {
        return skinId == DefaultSkinId || PlayerPrefs.GetInt("Owned_" + skinId, 0) == 1;
    }

    public static void SetOwned(string skinId)
    {
        PlayerPrefs.SetInt("Owned_" + skinId, 1);
        PlayerPrefs.Save();
    }

    // Returns the one equipped skin. If nothing is saved yet, the default skin is equipped.
    public static string GetEquipped()
    {
        return PlayerPrefs.GetString(EquippedKey, DefaultSkinId);
    }

    // Only one skin can be stored here, so only one can be equipped
    public static void SetEquipped(string skinId)
    {
        PlayerPrefs.SetString(EquippedKey, skinId);
        PlayerPrefs.Save();
    }
}

