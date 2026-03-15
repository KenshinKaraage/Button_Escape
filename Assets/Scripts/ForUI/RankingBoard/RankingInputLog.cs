using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using TMPro;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class RankingInputLog : MonoBehaviour
{
    [SerializeField] private GameObject errorTextOb;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private RankingBoard rankingBoard;
    [SerializeField] private RankingScoreSender rankingSender;

    public void Submit()
    {
        errorTextOb.SetActive(false);

        if (!IsValidName())
        {
            ShowErrorMessage();
            return;
        }

        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = nameInputField.text
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnUpdateUserName, OnError);
    }

    private bool IsValidName()
    {
        return !string.IsNullOrEmpty(nameInputField.text) &&
                nameInputField.text.Length > 2 && nameInputField.text.Length < 17;
    }

    private void ShowErrorMessage()
    {
        errorTextOb.SetActive(true);
    }

    private async void OnUpdateUserName(UpdateUserTitleDisplayNameResult result)
    {
        await SendScore();
        rankingBoard.ShowBack();
        await UniTask.WaitForSeconds(1.5f);
        await rankingBoard.ShowTopRanking();
    }

    private async UniTask SendScore()
    {
        await rankingSender.SendScore(ScoreManager.instance.CurrentScore);
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log($"{error.Error}");
    }
}
