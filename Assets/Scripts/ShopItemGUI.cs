using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemGUI : MonoBehaviour
{
    [SerializeField] private Button buyButton;
    [SerializeField] private Image previewImage;
    [SerializeField] private float Price;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Turret turret;



    void Start()
    {
        buyButton.onClick.AddListener(Buy);
        if (turret)
            LoadTurret(turret);
    }

    void LoadTurret(Turret t)
    {
        previewImage.sprite = t.TurretSprite;
        Price = t.GetSellValue();
        Price = 0; //for testing
        priceText.text = "$" + Price;
        nameText.text = t.TurretName;
    }

    void Buy()
    {
        if(Price <= GameManager.Singleton.GetCash())
        {
            if (GameManager.Singleton.Inventory.HasRoom())
            {
                GameManager.Singleton.AddCash(-(int)Price);
                var t = Instantiate(turret);
                t.gameObject.SetActive(false);
                GameManager.Singleton.Inventory.AddTurret(t);
                GameManager.Singleton.PlayButtonSound();
            }
        }
    }
}
