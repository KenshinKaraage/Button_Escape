using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Animation_RankingBoard : MonoBehaviour
{
    [SerializeField] private float moveDistance;
    [SerializeField] private float appearTime;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup.alpha = 0;
        transform.localPosition += Vector3.up * moveDistance;
        canvasGroup.interactable = false;
    }

    public void Appear()
    {
        canvasGroup.interactable = true;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOLocalMoveY(-moveDistance, appearTime)
                                 .SetRelative())
                .Join(canvasGroup.DOFade(1, appearTime));
    }
}
