using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Toggles an in-world World Space Canvas beside the left VR hand.
/// Attach this component to a scene object and assign the references in the Inspector.
/// </summary>
public sealed class HandMenuController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference toggleMenuAction;

    [Header("Hand and Menu")]
    [SerializeField] private Transform leftHand;
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private Vector3 localPosition = new Vector3(0.12f, 0.02f, 0.16f);
    [SerializeField] private Vector3 localEulerAngles = new Vector3(0f, 0f, 0f);

    [Header("Test Notification")]
    [SerializeField] private GameObject testNotification;

    private bool isOpen;

    private void Awake()
    {
        SetMenuOpen(false);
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
        if (!isOpen || leftHand == null || menuRoot == null)
            return;

        // Keep the panel positioned relative to the tracked left controller.
        menuRoot.transform.SetPositionAndRotation(
            leftHand.TransformPoint(localPosition),
            leftHand.rotation * Quaternion.Euler(localEulerAngles));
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
    }

    /// <summary>Wire a UI Button's OnClick event to this method.</summary>
    public void ShowTestNotification()
    {
        if (testNotification != null)
            testNotification.SetActive(true);

        Debug.Log("[MOD MENU TEST] Test notification button pressed.");
    }
}
