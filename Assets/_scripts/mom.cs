using Esper.FeelSpeak.Graph;
using Esper.FeelSpeak.Overworld;
using UnityEngine;

public class mom : MonoBehaviour
{
    public DialogueGraph dialogue;
    void Start()
    {
        dialogue.Trigger();
    }
}
