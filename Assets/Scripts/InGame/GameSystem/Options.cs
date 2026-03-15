using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class Options : MonoBehaviour
{
    [SerializeField] private Transition transition;

    public async void Retry()
    {
        transition.Out();
        await UniTask.WaitForSeconds(1.5f);
        SceneTransor.instance.GoToGame();
    }

    public async void Title()
    {
        AudioManager.I.FadeOutBGM(0.5f);
        transition.Out();
        await UniTask.WaitForSeconds(1.5f);
        SceneTransor.instance.GoToTitle();
    }
}
