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
    public InputActionReference interactButton;
    
    public TextMeshProUGUI menuText;
    private TextMeshProUGUI popupText;
    public TMP_Dropdown turretOptions;
    public Button placeTurretButton;

    private GameObject menuObject;
    public GameObject turretMenu;
    public GameObject shopMenu;
    public GameObject interactionPopup;
    private GameObject mainCam;

    private PlayerController playerController;
    
    public List<GameObject> turretList;

    public static bool menuOpen;
    public static bool popupShown;
    public static bool turretPlacementMode = false;
    private string interactText = "Interact (E)";

    public string selectedTurret;
    private int selectedTurretInt;
    private LayerMask groundMask;


    private void OnEnable()
    {
        interactButton.action.Enable();
    }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }
    void Start()
    {
        popupText = interactionPopup.GetComponentInChildren<TextMeshProUGUI>();
        mainCam = GetComponentInChildren<Camera>().gameObject;

        groundMask = LayerMask.GetMask("Ground");
        selectedTurretInt = turretOptions.value;
        turretOptions.onValueChanged.AddListener(SetSelectedValue);
        
        //Enter turret placement mode when this button is clicked
        placeTurretButton.onClick.AddListener(PrepareForTurretPlacement);


    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();

    }
    public void UpdateUI()
    {

        if (popupShown)
        {
            UpdateInteractionPopup(false);
        }

        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out RaycastHit hit, interactionRange) && !menuOpen)
        {

            //Debug.DrawRay(mainCam.transform.position, transform.forward * hit.distance, Color.yellow, 2);

            //Check if object is interactable
            if (hit.collider.gameObject.TryGetComponent<Interactable>(out Interactable interactableScript))
            {

                if (!popupShown)
                {
                    UpdateInteractionPopup(true);
                }

                //Detect if interaction key is pressed and then show corresponding menu
                if (interactButton.action.IsPressed())
                {
                    Debug.Log(hit.collider.gameObject.name + " was interacted with");
                    if (hit.collider.gameObject.TryGetComponent<Turret>(out Turret turretScript))
                    {
                        menuObject = turretMenu;
                        ShowMenu(interactableScript.objectType, turretScript);
                    }
                }
            }
            //Hide popup if object is not interactable
            //else if (popupShown)
            //{
            //    UpdateInteractionPopup(false);
            //}
        }
        //If popup is not shown and turret menu is not open, activate the shop menu
        //if (!popupShown && !menuOpen && !turretPlacementMode)
        //{
        //    //UpdateInteractionPopup(true, "Press (E) to open shop");
        //    //if (interactButton.action.IsPressed())
        //    //{
        //    //    menuObject = shopMenu;
        //    //    ShowMenu("Shop");
        //    //}
        //}
        //Places turret in turret placement mode if left click is pressed
        if (turretPlacementMode)
        {
            UpdateInteractionPopup(true, "Press (LEFT MOUSE) to place the turret");
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                PlaceTurret();
            }
        }
        //Closes a menu
        if (Keyboard.current.tabKey.wasPressedThisFrame && menuOpen)
        {
            HideMenu();
            playerController.Enable();
        }
        
        if (menuOpen)
        {
            playerController.Disable();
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
    public void ShowMenu(string title, Turret turret)
    {
        UpdateInteractionPopup(false);
        menuText.text = title;
        menuObject.SetActive(true);
        menuObject.GetComponent<UpgradeGUI>().LoadTurret(turret);
        //Cursor.lockState = CursorLockMode.None;
        menuOpen = true;
    }
    public void HideMenu()
    {
        menuObject.SetActive(false);
        menuOpen = false;
        //Cursor.lockState = CursorLockMode.Locked;
    }
    /// <summary>
    /// Sets the selected turret value of dropdown menu
    /// </summary>
    /// <param name="index"></param>
    public void SetSelectedValue(int index)
    {
        selectedTurret = turretOptions.options[index].text;
        selectedTurretInt = turretOptions.value;
    }
    
    /// <summary>
    /// Returns the position to place the turret in
    /// </summary>
    /// <returns></returns>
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
        HideMenu();
        turretPlacementMode = true;
        
    }
    public void PlaceTurret()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Instantiate(turretList[selectedTurretInt], GetPositionInFront(groundMask), turretList[selectedTurretInt].transform.rotation);
            turretPlacementMode = false;
        }
    }


}