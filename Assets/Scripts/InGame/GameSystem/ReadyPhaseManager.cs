using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class ReadyPhaseManager : MonoBehaviour
{
    [SerializeField] private Animation_Ready animation;

    private void Start()
    {
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Ready, OnReady);
    }

    private async void OnReady()
    {
        animation.Appear();

        await UniTask.WaitForSeconds(2.0f);

        AudioManager.I.PlayBGM("Game");
        GamePhaseProcessor.instance.ChangeMode(GamePhaseProcessor.Playing);
    }
}
