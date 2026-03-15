using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Animation_Cookie : MonoBehaviour
{
    [SerializeField] private float appearingTime;
    [SerializeField] private float moveDistance;
    [SerializeField] private float rotateTime;


    private void Start()
    {
        Appear();   
    }

    private void Appear()
    {
        transform.localPosition -= Vector3.up * moveDistance;
        transform.localScale = Vector3.one * 0.25f;
        
        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DORotate(Vector3.up * 1080f, appearingTime)
                                 .SetRelative())
                .Join(transform.DOScale(1f, appearingTime))
                .Join(transform.DOLocalMoveY(moveDistance, appearingTime)
                               .SetRelative())
                .AppendCallback(() => { Rotate(); })
                .SetLink(gameObject);
    }

    private void Rotate()
    {
        transform.DORotate(Vector3.up * 360f, rotateTime)
                 .SetRelative()
                 .SetLoops(-1, LoopType.Incremental)
                 .SetEase(Ease.Linear)
                 .SetLink(gameObject);
    }
}
