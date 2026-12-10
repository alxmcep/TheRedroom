using UnityEngine;

[DisallowMultipleComponent]
public class RedroomComputerInteractable : Interactable
{
    [Header("Computer Screen")]
    [SerializeField] private GameplayHUDController _hud;
    [Tooltip("The computer's index in the HUD Screens list. Element 5 is the sixth screen.")]
    [SerializeField] private int _screenIndex = 5;

    protected override void Awake()
    {
        base.Awake();
        if (string.IsNullOrWhiteSpace(promptMessage))
        {
            promptMessage = "E - Use computer";
        }
    }

    protected override void Interact()
    {
        if (_hud == null)
        {
            Debug.LogError("Assign GameplayHUD to the computer's Hud field.", this);
            return;
        }
        _hud.OpenScreen(_screenIndex);
    }
}
