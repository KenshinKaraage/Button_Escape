using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Animation_Options : MonoBehaviour
{
    [SerializeField] private float appearDistance;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        transform.localPosition += Vector3.up * appearDistance;
    }

    public void Appear()
    {
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOLocalMoveY(-appearDistance, 0.2f)
                                 .SetRelative())
                .Join(canvasGroup.DOFade(1f, 0.2f));
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
