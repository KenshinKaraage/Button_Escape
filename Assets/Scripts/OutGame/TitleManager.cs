using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Animator buttonAnimator;


    public static TitleMode READY;
    public static TitleMode TITLE;
    public static TitleMode SETTING;
    public static TitleMode START;

    public static TitleManager instance;

    private TitleMode currentMode;
    public TitleMode CurrentMode => currentMode;

    private void Awake()
    {
        READY = new TitleMode(() => Debug.Log("READY"));
        TITLE = new TitleMode(() => Debug.Log("TITLE"));
        SETTING = new TitleMode(() => Debug.Log("SETTING"));
        START = new TitleMode(() => Debug.Log("START"));

        instance = this;
        currentMode = READY;
    }

    private void Start()
    {
        Set();
    }

    public void AddAction(TitleMode mode, Action action)
    {
        mode.AddAction(action);
        if (mode == currentMode)
        {
            action();
        }
    }

    public void ChangeMode(TitleMode mode)
    {
        currentMode = mode;
        mode.Do();
    }

    private async void Set()
    {
        buttonAnimator.Play("Sit");

        await UniTask.WhenAny(UniTask.WaitUntil(() => Input.anyKeyDown), UniTask.WaitForSeconds(3f));

        buttonAnimator.Play("Jump");
        AudioManager.I.PlaySE("Jump");

        await UniTask.WaitForSeconds(0.5f);

        ChangeMode(TITLE);

        AudioManager.I.PlayBGM("Title");
    }
}

public class TitleMode
{
    private Action action;

    public void AddAction(Action action)
    {
        this.action += action;
    }

    public TitleMode(Action action)
    {
        this.action = action;
    }

    public void Do() { action(); }
}