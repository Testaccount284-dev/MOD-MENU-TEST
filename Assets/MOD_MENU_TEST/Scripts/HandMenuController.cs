using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Shows a World Space Canvas directly on the assigned left-hand/controller anchor.
/// Bind Toggle Menu Action to the left controller's X button (primaryButton).
/// </summary>
public sealed class HandMenuController : MonoBehaviour
{
    [Header("Input — bind to LeftHand / primaryButton (X on Quest)")]
    [SerializeField] private InputActionReference toggleMenuAction;

    [Header("Hand and Menu")]
    [SerializeField] private Transform leftHand;
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private Vector3 handLocalPosition = Vector3.zero;
    [SerializeField] private Vector3 handLocalEulerAngles = Vector3.zero;

    [Header("Test Notification")]
    [SerializeField] private GameObject testNotification;

    private bool isOpen;

    private void Awake()
    {
        if (menuRoot != null && leftHand != null)
            menuRoot.transform.SetParent(leftHand, false);

        SetMenuOpen(false);
        UpdateMenuPose();
    }

    private void OnEnable()
    {
        if (toggleMenuAction != null && toggleMenuAction.action != null)
        {
            toggleMenuAction.action.performed += OnTogglePerformed;
            toggleMenuAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (toggleMenuAction != null && toggleMenuAction.action != null)
        {
            toggleMenuAction.action.performed -= OnTogglePerformed;
            toggleMenuAction.action.Disable();
        }
    }

    private void LateUpdate()
    {
        if (isOpen)
            UpdateMenuPose();
    }

    private void UpdateMenuPose()
    {
        if (menuRoot == null || leftHand == null)
            return;

        // Parent and pose the menu in the hand's local space, not beside the hand.
        if (menuRoot.transform.parent != leftHand)
            menuRoot.transform.SetParent(leftHand, false);

        menuRoot.transform.localPosition = handLocalPosition;
        menuRoot.transform.localRotation = Quaternion.Euler(handLocalEulerAngles);
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        SetMenuOpen(!isOpen);
    }

    public void SetMenuOpen(bool open)
    {
        isOpen = open;

        if (menuRoot != null)
            menuRoot.SetActive(isOpen);

        if (isOpen)
            UpdateMenuPose();
    }

    /// <summary>Wire a UI Button's OnClick event to this method.</summary>
    public void ShowTestNotification()
    {
        if (testNotification != null)
            testNotification.SetActive(true);

        Debug.Log("[MOD MENU TEST] Test notification button pressed.");
    }
}
