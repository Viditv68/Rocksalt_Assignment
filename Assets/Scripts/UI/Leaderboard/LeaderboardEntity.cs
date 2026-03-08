using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class LeaderboardEntity : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private FixedString32Bytes playerName;
    
    public ulong ClientId { get; private set; }
    public int Score{ get; private set; }
    
    public void Initialize(ulong clientId, FixedString32Bytes playerName, int score)
    {
        ClientId = clientId;
        this.playerName = playerName;

        UpdateScore(score);
    }

    public void UpdateScore(int score)
    {
        Score = score;
        Updatetext();

    }
    private void Updatetext()
    {
        text.text = $"1. {playerName} ({Score})";
    }
}
