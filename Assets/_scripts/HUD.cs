using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private PlayerData player;

    [Header("Quests")]
    [SerializeField] private Toggle mathQuest;
    [SerializeField] private Toggle englishQuest;
    [SerializeField] private Toggle scienceQuest;

    [Header("Counters")]
    [SerializeField] private TextMeshProUGUI coinCounter;
    [SerializeField] private GameObject keyCounter;

    // Update is called once per frame
    void Update()
    {
        keyCounter.SetActive(!player.HasKey());
        coinCounter.text = ": " + player.GetCoins();
        Dictionary<char, bool> quests = player.Challanges();
        mathQuest.isOn = quests['m'];
        englishQuest.isOn = quests['e'];
        scienceQuest.isOn = quests['s'];
    }
}
