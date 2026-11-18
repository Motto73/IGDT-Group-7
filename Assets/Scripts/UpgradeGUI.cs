using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UpgradeGUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI turretTitle;
    [SerializeField] private Image turretIcon;
    [SerializeField] private TextMeshProUGUI turretExplanation;
    [SerializeField] private TextMeshProUGUI TotalStars;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button pickupButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private RectTransform statPanel;
    [SerializeField] private UpgradeableStatGUI upgradeableStatGUI;
    [SerializeField] private Turret TESTTURRET;
    private TextMeshProUGUI sellButtonText;
    private List<UpgradeableStatGUI> uguis = new List<UpgradeableStatGUI>();
    private Turret targetTurret;

    private void Awake()
    {
        sellButtonText = sellButton.GetComponentInChildren<TextMeshProUGUI>();
        sellButton.onClick.AddListener(Sell);
        exitButton.onClick.AddListener(Exit);
        pickupButton.onClick.AddListener(Pickup);
    }

    public void LoadTurret(Turret t)
    {
        //Remove old uguis
        for(int i = uguis.Count -1; i >= 0; i--)
        {
            Destroy(uguis[i].gameObject);
        }
        uguis.Clear();
        //Create new ones
        AddUSGUI(t.DirectDamage, "Damage", -1.5f);
        AddUSGUI(t.FireRate, "Fire Rate", -0.5f); 
        AddUSGUI(t.EngageRange, "Range", 0.5f);
        AddUSGUI(t.PierceCount, "Pierce", 1.5f);
        //Set other texts
        turretTitle.text = t.TurretName;
        turretIcon.sprite = t.TurretSprite;
        sellButtonText.text = "SELL: " + t.GetSellValue();
        targetTurret = t;
        //And
        turretExplanation.text = t.Explanation;
        TotalStars.text = "Total Stars: " + t.GetTotalStars();
    }


    void AddUSGUI(UpgradeableStat stat, string name, float yoffset)
    {
        var ug = Instantiate(upgradeableStatGUI, statPanel);
        ug.LoadStats(stat, name);
        ug.transform.position = statPanel.position + new Vector3(0, 46 *  yoffset, 0);
        ug.OwnerGUI = this;
        uguis.Add(ug);
    }

    public void RefreshPrice()
    {
        sellButtonText.text = "SELL: " + targetTurret.GetSellValue();
    }

    private void OnEnable()
    {
        OpenGUI();
    }

    private void OnDisable()
    {
        CloseGUI();
        InteractionController.menuOpen = false;
    }

    public void OpenGUI()
    {

        Cursor.lockState = CursorLockMode.None;
        GameManager.Singleton.LocalPlayer.Disable();
    }

    public void CloseGUI()
    {

        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Singleton.LocalPlayer.Enable();
    }

    void Pickup()
    {
        if (GameManager.Singleton.Inventory.HasRoom() && targetTurret != null)
        {
            GameManager.Singleton.Inventory.AddTurret(targetTurret);
            gameObject.SetActive(false);
            GameManager.Singleton.PlayButtonSound();
        }
    }

    void Sell()
    {
        if (targetTurret)
        {
            targetTurret.Sell();
            Exit();
        }
    }

    void Exit()
    {
        gameObject.SetActive(false);
        //GameManager.Singleton.PlayButtonSound();
        SoundManager.soundName = "exit";
        SoundManager.playSound = true;
        InteractionController.menuOpen = false;
    }

    [ContextMenu("TEST")]
    void TEST()
    {
        LoadTurret(TESTTURRET);
    }
}
