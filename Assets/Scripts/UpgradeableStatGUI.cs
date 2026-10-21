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
    private List<Button> buttons = new List<Button>();

    public void LoadStats(UpgradeableStat stat, string name)
    {
        nameDisplay.text = name;
        statDisplay.text = stat.GetValue().ToString();
        priceDisplay.text = "$" + stat.GetCurrentPrice().ToString();
        //Delete old buttons 
        for(int i = buttons.Count - 1; i >= 0;  i--)
        {
            Destroy(buttons[i]);
        }
        buttons.Clear();
        //Create new ones
        for(int i = 0; i < stat.MaxUpgrades; i++)
        {
            var b = Instantiate(exampleButton, transform);
            b.GetComponent<RectTransform>().position = exampleButton.transform.position + new Vector3(25 * -i, 0, 0);
            b.gameObject.SetActive(true);
            buttons.Add(b);
        }
    }
}
