using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Animation_TitleLogo : MonoBehaviour
{
    [SerializeField] private float moveDistance;
    [SerializeField] private CanvasGroup canvasGroup;
    Sequence appearSequence;

    private void Start()
    {
        TitleManager.instance.AddAction(TitleManager.READY, Reset);
        TitleManager.instance.AddAction(TitleManager.TITLE, Appear);
        TitleManager.instance.AddAction(TitleManager.SETTING, Hide);

        appearSequence= DOTween.Sequence()
                               .AppendInterval(0.1f)
                               .Append(canvasGroup.DOFade(1f, 0.2f))
                               .Pause();
    }

    public void Reset()
    {
        canvasGroup.alpha = 0;
    }

    public void Appear()
    {
        appearSequence.Play();
    }

    public void Hide()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(0.1f)
                .Append(canvasGroup.DOFade(0f, 0.2f));
    }
}
