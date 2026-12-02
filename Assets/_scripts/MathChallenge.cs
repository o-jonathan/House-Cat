using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Keyboard : MonoBehaviour
{
    [SerializeField] private int[] correctAnswers;
    [Multiline(2)]
    [SerializeField] private string[] questions;
    [SerializeField] private string[] optionsMap = new string[12];

    [Header("References")]
    [SerializeField] private TextMeshProUGUI question;
    [SerializeField] private Button[] options;
    [SerializeField] private GameObject win;

    public UnityEvent OnComplete;

    private int currentQuestion = 0;

    void Start()
    {
        for (int i = 0; i < options.Length; i++)
        {
            int id = i;
            options[i].onClick.AddListener(() => Verify(id));
        }

        UpdateQuestions();
    }

    void UpdateQuestions()
    {
        question.text = questions[currentQuestion];

        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponentInChildren<TextMeshProUGUI>().text = optionsMap[currentQuestion * 4 + i];
        }
    }

    void Verify(int id)
    {
        if (id == correctAnswers[currentQuestion])
        {
            StartCoroutine(ShowWin());
            currentQuestion++;

            if (currentQuestion == questions.Length)
            {
                OnComplete?.Invoke();
                return;
            }

            UpdateQuestions();
        }
    }

    IEnumerator ShowWin()
    {
        win.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        win.SetActive(false);
    }
}
