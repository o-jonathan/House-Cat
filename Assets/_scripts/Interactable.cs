using UnityEngine;
using UnityEngine.Events;

public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private bool isInteractable = true;
    [SerializeField] private GameObject popup;

    public bool IsInteractable => isInteractable;

    public virtual void Interact(GameObject interactor)
    {
        if (!isInteractable) return;
    }

    public void SetInteractable(bool state)
    {
        isInteractable = state;
    }

    public void SetPopupVisible(bool state) { popup.SetActive(state); }

    public void OnFocus() { }
    public void OnLoseFocus() { }
}
