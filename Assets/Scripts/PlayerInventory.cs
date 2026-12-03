using System.Collections.Generic;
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
    [SerializeField] private int selectedSlot = 1;
    [SerializeField] private float turretBlockPlacementRadius = 2f;
    [SerializeField] private GameObject test;
    public GameObject PlacementCube;
    public GameObject PlacementSphere;
    [SerializeField] private Material goodMaterial;
    [SerializeField] private Material badMaterial;

    private void Awake()
    {
        selectedSlot = -1;
        Slots = new InventorySlot[InventorySize];
        for(int i = 0; i < InventorySize; i++)
        {
            var slot = new InventorySlot(GUI, GUIHolder, i, InventorySize, InventoryPadding);
            Slots[i] = slot;
        }
    }

    private void Update()
    {
        SelectSlot();
        TurretPlacement();
    }
    public static List<Turret> spots = new List<Turret>();

    private void TurretPlacement()
    {
        bool show = false;
        if(selectedSlot != -1)
        {
            var slot = Slots[selectedSlot];
            if(slot != null && !slot.IsEmpty() && slot.Item != null && slot.Item.ItemType == InventoryItemType.Turret)
            {
                show = true;
                bool canPlace = false;
                if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit0, 10, LayerMask.GetMask("TurretPlacement", "Default")))
                {
                    PlacementCube.transform.position = hit0.point;
                    PlacementSphere.transform.position = hit0.point;
                    var radius = slot.GetRadius() * 2;
                    PlacementSphere.transform.localScale = new Vector3(radius, radius, radius);
                    if (hit0.collider.gameObject.layer != 9)
                    {
                        PlacementCube.GetComponent<Renderer>().material = badMaterial;
                        canPlace = false;
                    }
                    else
                    {
                        var isDist = true;
                        foreach(var t in spots)
                            if (Vector3.Distance(t.transform.position, hit0.point) < turretBlockPlacementRadius)
                                isDist = false;
                        if (isDist)
                        {
                            PlacementCube.GetComponent<Renderer>().material = goodMaterial;
                            canPlace = true;
                        }
                        else
                        {
                            PlacementCube.GetComponent<Renderer>().material = badMaterial;
                            canPlace = false;
                        }
                    }
                }
                //Yes, we do make 2 raycasts. This is cus I want to make sure it only places on correct spot
                if (Mouse.current.leftButton.wasPressedThisFrame && !GameManager.Singleton.LocalPlayer.IsDisabled && canPlace)
                {
                    if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit, 10, LayerMask.GetMask("TurretPlacement")))
                    {
                        slot.RemoveTurret(hit.point);
                    }
                }
            }
        }
        if (GameManager.Singleton.ShowPlacements != show)
            GameManager.Singleton.ShowTurretPlacements(show);
        if (PlacementCube.activeSelf != show)
        {
            PlacementCube.SetActive(show);
            PlacementSphere.SetActive(show);
        }
    }

    private void SelectSlot()
    {
        var ogSlot = selectedSlot;
        int wantSlot = -2;
        if (Keyboard.current.digit1Key.wasPressedThisFrame) wantSlot = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) wantSlot = 1;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) wantSlot = 2;
        if (Keyboard.current.digit4Key.wasPressedThisFrame) wantSlot = 3;
        if (Keyboard.current.digit5Key.wasPressedThisFrame) wantSlot = 4;
        if (Keyboard.current.digit6Key.wasPressedThisFrame) wantSlot = 5;
        if (Keyboard.current.digit7Key.wasPressedThisFrame) wantSlot = 6;
        if (Keyboard.current.digit8Key.wasPressedThisFrame) wantSlot = 7;
        if (Keyboard.current.digit9Key.wasPressedThisFrame) wantSlot = 8;
        if (Keyboard.current.digit0Key.wasPressedThisFrame) wantSlot = 9;
        if(wantSlot > -2)
        {
            //-1 = none selected
            if (wantSlot == selectedSlot)
                selectedSlot = -1;
            else selectedSlot = wantSlot;
        }
        if(ogSlot != selectedSlot)
        {
            //Slots changed, update the guis
            //Also disable all weapons that are not enabled
            for(int i = 0; i< InventorySize; i++)
            {
                if (i != selectedSlot)
                {
                    Slots[i].SlotGUI.SetScale(1);
                    Slots[i].SetGunActive(false);
                }
                else
                {
                    Slots[i].SlotGUI.SetScale(1.1f);
                    Slots[i].SetGunActive(true);
                }
            }
            //Show sell price
            if (selectedSlot >= 0 && !Slots[selectedSlot].IsEmpty())
            {
                if (Slots[selectedSlot].Item.ItemType == InventoryItemType.Turret)
                    foreach (var t in DisplaySellRpice.Texts)
                        t.text = $"Sell for {(int)Slots[selectedSlot].Item.Content.GetComponent<Turret>().GetSellValue()}";
                else if (Slots[selectedSlot].Item.ItemType == InventoryItemType.Weapon)
                    foreach (var t in DisplaySellRpice.Texts)
                        t.text = $"Sell for {(int)Slots[selectedSlot].Item.Content.GetComponent<Gun>().GetSellValue()}";
            }
            else
                foreach (var t in DisplaySellRpice.Texts)
                    t.text = "";
        }
    }

    public void Sell()
    {
        if(selectedSlot >= 0 && selectedSlot < 10)
        {
            if (!Slots[selectedSlot].IsEmpty())
            {
                Debug.Log("Selling current slot ig");
                if (Slots[selectedSlot].Item.ItemType == InventoryItemType.Turret)
                {
                    var t = Slots[selectedSlot].Item.Content;
                    Slots[selectedSlot].RemoveTurret(Vector3.zero);
                    GameManager.Singleton.AddCash((int)t.GetComponent<Turret>().GetSellValue());
                    Destroy(t.gameObject);
                    selectedSlot = -1;
                }
                else if (Slots[selectedSlot].Item.ItemType == InventoryItemType.Weapon)
                {
                    GameManager.Singleton.AddCash((int)Slots[selectedSlot].Item.Content.GetComponent<Gun>().GetSellValue());
                    Slots[selectedSlot].RemoveWeapon();
                }
            }
        }
    }

    //Some tests to see if set active is enough to "store" the turrets in inventory (yeah seems like it)
    [ContextMenu("TEST")]
    public void testtest()
    {
        var o = Instantiate(test, Camera.main.transform);
        AddWeapon(o);
    }

    public bool AddWeapon(GameObject o)
    {
        for (int i = 0; i < InventorySize; i++)
        {
            if (Slots[i].IsEmpty())
            {
                Slots[i].AddWeapon(o);
                return true;
            }
        }
        return false;
    }

    public bool AddTurret(Turret t)
    {
        for(int i = 0; i< InventorySize; i++)
        {
            if (Slots[i].IsEmpty())
            {
                Slots[i].AddTurret(t);
                return true;
            }
        }
        return false;
    }

    public bool HasRoom()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            if (Slots[i].IsEmpty())
            {
                return true;
            }
        }
        return false;
    }

    [System.Serializable]
    public class InventorySlot
    {
        public InventoryItem Item;
        public SlotGUI SlotGUI;

        public int SlotIndex;

        public InventorySlot(SlotGUI gui, RectTransform holder, int num, int total, float padding)
        {
            SlotGUI =  Instantiate(gui);
            SlotGUI.transform.SetParent(holder);
            SlotGUI.SetPosition(num, total, padding);
            SlotGUI.SetStuff(num, "");
            Item = new InventoryItem();
            Item.ItemType = InventoryItemType.Nothing;
            SlotIndex = num;
        }

        public bool IsEmpty()
        {
            return Item != null && Item.ItemType == InventoryItemType.Nothing;
        }

        public void AddWeapon(GameObject g)
        {
            var gun = g.GetComponent<Gun>();
            Item = new InventoryItem();
            Item.Content = g;
            Item.ItemType = InventoryItemType.Weapon;
            g.transform.position = Camera.main.transform.position;
            g.transform.rotation = Camera.main.transform.rotation;
            g.SetActive(false);
            SlotGUI.SetStuff(SlotIndex, gun.GunName);
        }

        public void SetGunActive(bool active)
        {
            if(Item.ItemType == InventoryItemType.Weapon)
            {
                Item.Content.SetActive(active);
            }
        }

        public void RemoveWeapon()
        {
            Destroy(Item.Content);
            SlotGUI.SetStuff(SlotIndex, "");
            Item.Reset();
        }

        public void AddTurret(Turret t)
        {
            Item = new InventoryItem();
            Item.Content = t.gameObject;
            Item.ItemType = InventoryItemType.Turret;
            //Also! Delete any existing projectile for safety
            t.ClearProjectiles();
            //For now, just disable the turret
            t.gameObject.SetActive(false);
            SlotGUI.SetStuff(SlotIndex, t.TurretName);

            if (spots.Contains(t)) spots.Remove(t);
        }

        public void RemoveTurret(Vector3 pos)
        {
            if(Item != null && Item.ItemType == InventoryItemType.Turret)
            {
                spots.Add(Item.Content.GetComponent<Turret>());
                Item.Content.transform.position = pos;
                Item.Content.SetActive(true);
                SlotGUI.SetStuff(SlotIndex, "");
                Item.Reset();
            }
            else
            {
                Debug.LogError("Trying to place a null turret! OR a non-turret");
            }
        }

        public float GetRadius()
        {
            if(Item.ItemType == InventoryItemType.Turret)
            {
                return Item.Content.GetComponent<Turret>().EngageRange.GetValue();
            }
            return 0;
        }
    }
    public class InventoryItem
    {
        public InventoryItemType ItemType;
        public GameObject Content;

        public void Reset()
        {
            ItemType = InventoryItemType.Nothing;
            Content = null;
        }
    }
    
    public enum InventoryItemType
    {
        Nothing,
        Turret,
        Consumable,
        Weapon
    }
}
