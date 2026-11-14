using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SlotGUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Number;
    [SerializeField] private TextMeshProUGUI ItemText;

    private Vector2 ogScale;
    private RectTransform rt;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
        ogScale = rt.localScale;  
    }

    public void SetStuff(int num, string name)
    {
        Number.text = (num + 1).ToString();
        if (num == 9) Number.text = "" + 0;
        ItemText.text = name;
    }

    public void SetPosition(int num, int total, float padding)
    {
        var w = rt.rect.width * rt.localScale.x;
        var n = num;
        //if (num == 0) n = total; 
        rt.position = new Vector3((n + 1) * w + n * padding, 0, 0);
    }

    public void SetScale(float num)
    {
        rt.localScale = ogScale * num;
    }
}
