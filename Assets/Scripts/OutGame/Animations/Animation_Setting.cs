using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Animation_Setting : MonoBehaviour
{
    [SerializeField] private float moveDistance;
    [SerializeField] private CanvasGroup creditCanvasgroup;

    [SerializeField] private Vector2 fromPosition;
    [SerializeField] private Vector3 fromRotation;
    [SerializeField] private Vector2 toPosition;
    [SerializeField] private Vector3 toRotation;

    private void Start()
    {
        TitleManager.instance.AddAction(TitleManager.READY, Disappear);
        TitleManager.instance.AddAction(TitleManager.SETTING, Appear);
    }

    public void Appear()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(0.1f)
                .Append(transform.DOLocalMove(toPosition, 0.2f))
                .Join(transform.DOLocalRotate(toRotation, 0.2f))
                .Join(creditCanvasgroup.DOFade(1f, 0.2f));
    }

    public void Disappear()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOLocalMove(fromPosition, 0.2f))
                .Join(transform.DOLocalRotate(fromRotation, 0.2f))
                .Join(creditCanvasgroup.DOFade(0f, 0.2f));
    }
}
