using UnityEngine;
using Esper.FeelSpeak;
using Esper.FeelSpeak.Graph;
using Esper.FeelSpeak.Overworld;
using UnityEngine.EventSystems;

public class Talkable : Interactable
{
    [SerializeField] private DialogueGraph dialogue;

    public override void Interact(GameObject interactor)
    {
        if (!IsInteractable) return;
        base.Interact(interactor);
        dialogue.Trigger();
    }
}
