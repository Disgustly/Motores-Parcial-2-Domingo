using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    //Los precios y nombres los sacamos de DataBase, y los botones del shop se asignan en el inspector
    [Serializable]
    public class ShopButton
    {

        public string skinId;      // Id igual al SkinDatabase

        public Button buyButton;   // Botón como tal

        public TMP_Text label;     // Texto dentro del botón


    }



    [SerializeField] private SkinDatabase database;
    [SerializeField] private ShopButton[] shopButtons;

    private void Start()
    {
        // Llama a cada boton y le asigna el evento de click, pasando la referencia del botón actual


        foreach (ShopButton shopButton in shopButtons)
        {

            ShopButton current = shopButton; // Copy, so each button keeps its own entry
            current.buyButton.onClick.AddListener(() => OnShopButtonClicked(current));

        }

        RefreshAll();

    }



    private void OnShopButtonClicked(ShopButton shopButton)
    {

        // Busca los datos de la skin por su ID

        SkinData skin = database.Get(shopButton.skinId);
        if (skin == null)
        {

            Debug.LogError($"No skin with ID '{shopButton.skinId}' in the database.", this);
            return;

        }

        // Ya equipada: no hacer nada
        if (SkinSave.GetEquipped() == skin.skinId) return;


        if (SkinSave.IsOwned(skin.skinId))
        {
            // Equipar la skin, y desequipa la anterior si hay alguna
            SkinSave.SetEquipped(skin.skinId);
        }
        else
        {

            // Si no la tenemos la intentamos comprar, si no se puede no pasa nada (Para el final agregar un sonidito o algo)
            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.Spend(skin.price)) return;

            SkinSave.SetOwned(skin.skinId);

        }

        RefreshAll();
    }




    // Actualiza cada etiqueta desde el mismo valor guardado, para que siempre coincidan
    private void RefreshAll()
    {

        string equipped = SkinSave.GetEquipped();

        foreach (ShopButton shopButton in shopButtons)
        {

            if (shopButton.label == null) continue;


            SkinData skin = database.Get(shopButton.skinId);
            if (skin == null) continue;


            if (skin.skinId == equipped)
                shopButton.label.text = "Equipped";
            else if (SkinSave.IsOwned(skin.skinId))
                shopButton.label.text = "Equip";
            else
                shopButton.label.text = $"Buy = {skin.price}";
        }

    }
}


