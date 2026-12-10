using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    // message to display when the player can interact with this object
    public string promptMessage;

    [Header("Existing World-Space Prompt")]
    [Tooltip("Assign a copy of your door's PromptCanvas. Leave empty to use only a HUD prompt.")]
    [SerializeField] private GameObject _worldPrompt;

    protected virtual void Awake()
    {
        if (_worldPrompt != null)
        {
            foreach (UnityEngine.UI.Graphic graphic in
                _worldPrompt.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
            {
                graphic.raycastTarget = false;
            }
            _worldPrompt.SetActive(false);
        }
    }

    protected virtual void OnDisable()
    {
        SetPromptVisible(false);
    }

    public void SetPromptVisible(bool visible, Camera playerCamera = null)
    {
        if (_worldPrompt == null)
        {
            return;
        }

        if (visible && playerCamera != null)
        {
            _worldPrompt.transform.rotation = playerCamera.transform.rotation;
        }

        if (_worldPrompt.activeSelf != visible)
        {
            _worldPrompt.SetActive(visible);
        }
    }

    // this function will be called from the player
    public void BaseInteract()
    {
        Interact();
    }

    protected virtual void Interact()
    {
        // NO CODE HERE
        // Template function meant to be overridden by other subclasses
    }
}
