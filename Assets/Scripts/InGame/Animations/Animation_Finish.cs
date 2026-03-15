using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class Animation_Finish : MonoBehaviour
{
    [SerializeField] private Transform textTransform;
    [SerializeField] private CanvasGroup textCanvasgroup;
    [SerializeField] private float moveDistance;
    [SerializeField] private float appearingTime;

    private void Awake()
    {
        textCanvasgroup.alpha = 0f;
    }

    public Sequence Appear()
    {
        textCanvasgroup.alpha = 0f;
        textTransform.localPosition += Vector3.up * moveDistance;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(textTransform.DOLocalMoveY(-moveDistance, appearingTime)
                                     .SetEase(Ease.Linear)
                                     .SetRelative())
                .Join(textCanvasgroup.DOFade(1f, appearingTime / 4f))
                .AppendCallback(() => { AudioManager.I.PlaySE("Finish"); })
                .AppendInterval(0.75f)
                .Append(textCanvasgroup.DOFade(0f, 0.2f));

        return sequence;
    }
}
