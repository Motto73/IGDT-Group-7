using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UpgradeableStatGUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameDisplay;
    [SerializeField] private TextMeshProUGUI statDisplay;
    [SerializeField] private TextMeshProUGUI priceDisplay;
    [SerializeField] private Button exampleButton;
    [SerializeField] private TextMeshProUGUI starText;
    [SerializeField] private Image starImage;
    [SerializeField] private Sprite star_unc;
    [SerializeField] private Sprite star_rare;
    [SerializeField] private Sprite star_epic;
    [SerializeField] private Sprite star_leg;
    [SerializeField] private Sprite star_none;
    private List<Button> buttons = new List<Button>();
    private UpgradeableStat theStat;
    public UpgradeGUI OwnerGUI;

    public void LoadStats(UpgradeableStat stat, string name)
    {
        theStat = stat;
        UpdateTexts();
        nameDisplay.text = name;
        //Delete old buttons 
        for(int i = buttons.Count - 1; i >= 0;  i--)
        {
            Destroy(buttons[i].gameObject);
        }
        buttons.Clear();
        //Create new ones
        for(int i = 0; i < stat.MaxUpgrades; i++)
        {
            var b = Instantiate(exampleButton, transform);
            b.GetComponent<RectTransform>().position = exampleButton.transform.position + new Vector3(25 * -i, 0, 0);
            b.gameObject.SetActive(true);
            buttons.Add(b);
            var ID = stat.MaxUpgrades - i;
            b.gameObject.name = ID.ToString();
            if (ID <= stat.Upgrades)
                b.interactable = false;
            else b.interactable = true;
            b.onClick.AddListener(UpgradePressed);
        }
        if(stat.Stars > 0)
        {
            starText.text = "+" + stat.Stars;
            if (stat.Stars == 1) starImage.sprite = star_unc;
            if (stat.Stars == 2) starImage.sprite = star_rare;
            if (stat.Stars == 3) starImage.sprite = star_epic;
            if (stat.Stars > 3) starImage.sprite = star_leg;
        }
        else
        {
            starImage.sprite = star_none;
            starText.text = "";
        }
    }

    public void UpgradePressed()
    {
        if (OwnerGUI) OwnerGUI.RefreshPrice();
        if(theStat.CanUpgrade() && GameManager.Singleton.GetCash() >= theStat.GetCurrentPrice())
        {
            GameManager.Singleton.AddCash(-(int)theStat.GetCurrentPrice());
            theStat.Upgrade();
            SetButtons();
            Debug.Log("Upgraded!");
            UpdateTexts();
            GameManager.Singleton.PlayButtonSound();
        } Debug.Log($"Can't upgrade! Cash:{GameManager.Singleton.GetCash()}, Price:{(int)theStat.GetCurrentPrice()}, CanUpgrade:{theStat.CanUpgrade()}");
    }

    private void UpdateTexts()
    {
        var val = theStat.GetValue();
        if (val == -1)
            statDisplay.text = "Infinite";
        else
            statDisplay.text = theStat.GetValue().ToString();
        if (theStat.CanUpgrade())
            priceDisplay.text = theStat.GetCurrentPrice().ToString();
        else priceDisplay.text = "MAX";
    }

    private void SetButtons()
    {
        for(int i =0; i<buttons.Count; i++)
        {
            var ID = theStat.MaxUpgrades - i;
            if (ID <= theStat.Upgrades)
                buttons[i].interactable = false;
            else buttons[i].interactable = true;
        }
    }
}
