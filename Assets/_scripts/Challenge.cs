using UnityEngine;
using UnityEngine.Events;

public class Challenge : Interactable
{
    [SerializeField] public UnityEvent OnInteract;

    public override void Interact(GameObject interactor)
    {
        if (!IsInteractable) return;
        base.Interact(interactor);
        OnInteract?.Invoke();
    }

    public void Complete()
    {
        SetInteractable(false);
        SetPopupVisible(false);
    }
}
