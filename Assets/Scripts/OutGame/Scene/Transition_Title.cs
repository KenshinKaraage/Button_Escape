using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class Transition_Title : MonoBehaviour
{
    [SerializeField] private Transition transition;

    private void Start()
    {
        TitleManager.instance.AddAction(TitleManager.START, Trans);
    }

    private async void Trans()
    {
        await UniTask.WaitForSeconds(0.75f);
        transition.Out();
        await UniTask.WaitForSeconds(1f);
        SceneTransor.instance.GoToGame();
    }
}
