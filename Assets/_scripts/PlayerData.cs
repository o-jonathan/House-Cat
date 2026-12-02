using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    private int collectedCoins = 0;
    private bool collectedKey = false;
    private Dictionary<char, bool> challenges = new() { ['m'] = false, ['e'] = false, ['s'] = false };

    //Coins
    public int GetCoins() { return collectedCoins; }
    public void CollectCoin() { collectedCoins++; }

    //HouseKey
    public bool HasKey() { return collectedKey; }
    public void CollectKey() { collectedKey = true; }

    //Challenges
    public Dictionary<char, bool> Challanges() { return challenges; }
    public void CompleteMath()
    {
        challenges['m'] = true;
    }
    public void CompleteEnglish()
    {
        challenges['e'] = true;
    }
    public void CompleteSciences()
    {
        challenges['s'] = true;
    }
}
