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
    [SerializeField] private Gun gun;



    void Start()
    {
        buyButton.onClick.AddListener(Buy);
        if (turret)
            LoadTurret(turret);
        if(gun)
            LoadGun(gun);
    }

    void LoadGun(Gun g)
    {
        previewImage.sprite = g.GunSprite;
        Price = g.GetSellValue();
        Price = 0; //for testing
        priceText.text = "" + Price;
        nameText.text = g.GunName;
    }

    void LoadTurret(Turret t)
    {
        previewImage.sprite = t.TurretSprite;
        Price = t.GetSellValue();
        Price = 0; //for testing
        priceText.text = "" + Price;
        nameText.text = t.TurretName;
    }

    void Buy()
    {
        if(Price <= GameManager.Singleton.GetCash())
        {
            if (GameManager.Singleton.Inventory.HasRoom())
            {
                if (turret)
                {
                    GameManager.Singleton.AddCash(-(int)Price);
                    var t = Instantiate(turret);
                    t.gameObject.SetActive(false);
                    GameManager.Singleton.Inventory.AddTurret(t);
                    GameManager.Singleton.PlayButtonSound();
                }
                else if (gun)
                {
                    GameManager.Singleton.AddCash(-(int)Price);
                    GameManager.Singleton.Inventory.AddWeapon(Instantiate(gun, Camera.main.transform).gameObject);
                    GameManager.Singleton.PlayButtonSound();
                }
            }
        }
    }
}
