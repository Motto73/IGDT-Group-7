using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class InteractionController : MonoBehaviour
{
    public float interactionRange = 10;
    private InputAction interactButton;
    
    //private TextMeshProUGUI menuText;
    private TextMeshProUGUI popupText;
    //private TMP_Dropdown turretOptions;
    //private Button placeTurretButton;

    //private GameObject menuObject;
    public GameObject turretMenu;
    public GameObject shopMenu;
    public GameObject interactionPopup;
    private GameObject mainCam;

    private PlayerController playerController;
    
    //public List<GameObject> turretList;

    public static bool menuOpen = false;
    private bool isLookingAtTurret = false;
    private bool LookingAtInteractable = false;
    public static bool popupShown = false;
    private string interactText = "Interact (E)";


    public static bool turretPlacementMode = false;


    //public string selectedTurret;
    //private int selectedTurretInt;
    private LayerMask groundMask;


    private void OnEnable()
    {
        interactButton = InputSystem.actions.FindAction("Interact");
        interactButton.Enable();
    }
    private void OnDisable()
    {
        interactButton.Disable();
    }
    private void Awake()
    {
        


    }
    void Start()
    {

        playerController = GetComponent<PlayerController>();

        popupText = interactionPopup.GetComponentInChildren<TextMeshProUGUI>();

        mainCam = GetComponentInChildren<Camera>().gameObject;

        groundMask = LayerMask.GetMask("Ground");
        
        
        //selectedTurretInt = turretOptions.value;
        //turretOptions.onValueChanged.AddListener(SetSelectedValue);
        
        ////Enter turret placement mode when this button is clicked
        //placeTurretButton.onClick.AddListener(PrepareForTurretPlacement);


    }
    private void FixedUpdate()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMenu();
    }
    public void UpdateMenu()
    {
        
        if (popupShown)
        {
            UpdateInteractionPopup(false);
        }
        //if (Keyboard.current.hKey.IsPressed() && !menuOpen)
        //{
        //    ShowMenu(shopMenu);
        //}
        

        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out RaycastHit hit, interactionRange) && !menuOpen && !turretPlacementMode)
        {
            //Debug.DrawRay(mainCam.transform.position, transform.forward * hit.distance, Color.yellow, 2);
            
            //Check if object is interactable
            if (hit.collider.gameObject.TryGetComponent<Interactable>(out Interactable interactableScript))
            {
                LookingAtInteractable = true;
                if (!popupShown) 
                {
                    UpdateInteractionPopup(true);
                }
                if (hit.collider.gameObject.TryGetComponent<Turret>(out Turret turretScript))
                {
                    if (turretScript != null)
                    {
                        isLookingAtTurret = true;

                        //Detect if interaction key is pressed and then show turret menu
                        if (interactButton.IsPressed())
                        {
                            //Debug.Log(hit.collider.gameObject.name + " was interacted with");
                            //menuObject = turretMenu;
                            SoundManager.soundName = "interact";
                            SoundManager.playSound = true;
                            ShowMenu(turretMenu, turretScript);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Turret script is null in found interactable");
                    }
                }
                else
                {
                    isLookingAtTurret = false;
                }
                if (hit.collider.CompareTag("Shop") && interactButton.IsPressed() && !menuOpen)
                {
                    SoundManager.soundName = "interact";
                    SoundManager.playSound = true;
                    ShowMenu(shopMenu);
                }
                if (hit.collider.CompareTag("Trash") && interactButton.WasPressedThisFrame())
                {
                    GameManager.Singleton.Inventory.Sell();
                    SoundManager.soundName = "interact";
                    SoundManager.playSound = true;
                }
                if (hit.collider.TryGetComponent<GambaMachine>(out GambaMachine gambaMachineScript) && interactButton.WasPressedThisFrame())
                {
                    SoundManager.soundName = "interact";
                    SoundManager.playSound = true;
                    gambaMachineScript.Interact();
                }
            }
            else
            {
                LookingAtInteractable = false;
                //UpdatePopup();
                
            }

        }
        else
        {
            LookingAtInteractable = false;
            //UpdatePopup();
            
        }
           //<<< Test shop menu code that is not in use >>>

        ////If popup is not shown and turret menu is not open, activate the shop menu
        //if (!popupShown && !menuOpen && !turretPlacementMode)
        //{
        //    UpdateInteractionPopup(true, "Press (E) to open shop");
        //    if (interactButton.action.IsPressed())
        //    {
        //        menuObject = shopMenu;
        //        ShowMenu("Shop");
        //    }
        //}


        //Places turret in turret placement mode if left click is pressed

        //if (turretPlacementMode)
        //{
        //    isLookingAtTurret = false;
        //    if (Mouse.current.leftButton.wasPressedThisFrame)
        //    {
        //        //Place turret code here
        //    }
        //}


        //Closes a menu
        if (Keyboard.current.tabKey.wasPressedThisFrame && menuOpen)
        {
            HideMenu(turretMenu);
            HideMenu(shopMenu);
        }
    }

    private void UpdatePopup()
    {
        if (popupShown && !LookingAtInteractable && !turretPlacementMode)
        {
            UpdateInteractionPopup(false);
        }
        else
        {
            UpdateInteractionPopup(true);
        }
        
        if (turretPlacementMode && !menuOpen)
        {
            UpdateInteractionPopup(true, "Press (LEFT MOUSE) to place the turret");
        }

    }
    

    //Methods for menu UI
    public void UpdateInteractionPopup(bool show)
    {
        popupText.text = interactText;
        interactionPopup.SetActive(show);
        popupShown = show;
    }

    public void UpdateInteractionPopup(bool show, string text)
    {
        popupText.text = text;
        interactionPopup.SetActive(show);
        popupShown = show;
    }

    public void ShowMenu(GameObject menuObject, Turret turret)
    {
        Cursor.lockState = CursorLockMode.None;
        UpdateInteractionPopup(false);
        menuObject.SetActive(true);
        menuObject.GetComponent<UpgradeGUI>().LoadTurret(turret);
        menuOpen = true;
    }
    public void ShowMenu(GameObject shopMenu)
    {
        Cursor.lockState = CursorLockMode.None;
        UpdateInteractionPopup(false);
        shopMenu.SetActive(true);
        menuOpen = true;
    }

    public void HideMenu(GameObject menuObject)
    {
        SoundManager.soundName = "exit";
        SoundManager.playSound = true;
        Cursor.lockState = CursorLockMode.Locked;
        menuObject.SetActive(false);
        menuOpen = false;
        //Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>
    /// Sets the selected turret value of dropdown menu
    /// </summary>
    /// <param name="index"></param>
    //public void SetSelectedValue(int index)
    //{
    //    selectedTurret = turretOptions.options[index].text;
    //    selectedTurretInt = turretOptions.value;
    //}
    
    /// <summary>
    /// Returns the position to place the turret in
    /// </summary>
    /// <returns></returns>
    /// 

    private Vector3 GetPositionInFront(LayerMask groundMask)
    {
        RaycastHit hit;
        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out hit, interactionRange + 2, groundMask))
        {
            Debug.DrawRay(mainCam.transform.position, transform.forward * hit.distance, Color.blue, 2);
        }
        return hit.point;
    }
    public void PrepareForTurretPlacement()
    {
        HideMenu(turretMenu);
        turretPlacementMode = true;
        
    }
    
    
    //public void PlaceTurret(Turret turret)
    //{
    //    {
    //        Instantiate(turret.gameObject, GetPositionInFront(groundMask), turretList[selectedTurretInt].transform.rotation);
    //        turretPlacementMode = false;
    //    }
    //}


}