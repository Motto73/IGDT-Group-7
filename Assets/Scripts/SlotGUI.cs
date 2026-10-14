using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SlotGUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Number;
    [SerializeField] private TextMeshProUGUI ItemText;

    public void SetStuff(int num, string name)
    {
        Number.text = num.ToString();
        ItemText.text = name;
    }

    public void SetPosition(int num, int total, float padding)
    {
        var r = GetComponent<RectTransform>();
        var w = r.rect.width;

        r.position = new Vector3(num * w + num * padding, 0, 0);
    }
}
