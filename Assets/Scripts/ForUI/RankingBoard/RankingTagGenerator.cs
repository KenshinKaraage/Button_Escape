using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class RankingTagGenerator : MonoBehaviour
{
    [SerializeField] private Transform rankingTagParent;
    [SerializeField] private RankingTag rankingTagPref;

    public void Generate(List<PlayerLeaderboardEntry> playerList)
    {
        Clear();

        foreach (var player in playerList)
        {
            Debug.Log($"{player.Position + 1}位: {player.DisplayName} - {player.StatValue}回");
            RankingTag rankingTag = Instantiate(rankingTagPref);
            rankingTag.SetTexts(player.Position + 1, player.DisplayName, player.StatValue);
            if (player.PlayFabId == PlayFabSettings.staticPlayer.PlayFabId)
            {
                rankingTag.Stress();
            }
            rankingTag.transform.SetParent(rankingTagParent, false);
        }
    }

    public void Clear()
    {
        foreach (Transform child in rankingTagParent)
        {
            Destroy(child.gameObject);
        }
    }
}
