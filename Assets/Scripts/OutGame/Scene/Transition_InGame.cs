using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class Transition_InGame : MonoBehaviour
{
    [SerializeField] private Transition transition;

    private void Start()
    {
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Ready, Trans);
    }

    private async void Trans()
    {
        await UniTask.WaitForSeconds(0.25f);
        transition.In();
    }
}
