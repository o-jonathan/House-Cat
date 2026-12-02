using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class EnglishChallenge : MonoBehaviour
{
    private DropInput[] inputs;
    private string result;
    public UnityEvent OnComplete;

    void Start()
    {
        inputs = GetComponentsInChildren<DropInput>().OrderBy(x => x.GetID()).ToArray();
    }

    void Update()
    {
        string result = "";

        foreach (char value in inputs.Select(x => x.GetValue()))
        {
            result += value;
        }
    }

    public void Try()
    {
        result = "";
        foreach (char value in inputs.Select(x => x.GetValue()))
        {
            result += value;
        }

        if (!result.Contains("house") || !result.Contains("cat"))
            return;

        OnComplete?.Invoke();
    }
}
