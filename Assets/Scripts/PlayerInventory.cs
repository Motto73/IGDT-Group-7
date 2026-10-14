using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    public InventorySlot[] Slots;
    public float InventoryPadding = 10;
    [SerializeField] private int InventorySize = 10;
    [SerializeField] private SlotGUI GUI;
    [SerializeField] private RectTransform GUIHolder;

    private void Awake()
    {
        Slots = new InventorySlot[InventorySize];
        for(int i = 0; i < InventorySize; i++)
        {
            var slot = new InventorySlot(GUI, GUIHolder, i, InventorySize, InventoryPadding);
            Slots[i] = slot;
        }
    }

    private void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {

        }
    }

    [System.Serializable]
    public class InventorySlot
    {
        public InventoryItem Item;
        public SlotGUI SlotGUI;

        public InventorySlot(SlotGUI gui, RectTransform holder, int num, int total, float padding)
        {
            SlotGUI =  Instantiate(gui);
            SlotGUI.transform.SetParent(holder);
            SlotGUI.SetPosition(num, total, padding);
            SlotGUI.SetStuff(num, "empty");
        }
    }
    public class InventoryItem
    {
        public InventoryItemType ItemType;
        public GameObject Content;
    }
    
    public enum InventoryItemType
    {
        Turret,
        Consumable,
        Weapon
    }
}
