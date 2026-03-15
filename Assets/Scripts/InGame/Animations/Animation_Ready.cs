using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class Animation_Ready : MonoBehaviour
{
    [SerializeField] private Transform textTransform;
    [SerializeField] private CanvasGroup textCanvasgroup;
    [SerializeField] private float appearingTime;
    [SerializeField] private GameObject particleOb;
    private void Awake()
    {
        textCanvasgroup.alpha = 0f;
    }

    public Sequence Appear()
    {
        textTransform.localScale = Vector3.one * 0.1f;
        textCanvasgroup.alpha = 0f;
        particleOb.SetActive(false);

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(0.75f)
                .Append(textTransform.DORotate(Vector3.forward * 360f, appearingTime)
                                     .SetEase(Ease.Linear)
                                     .SetRelative())
                .Join(textTransform.DOScale(1.0f, appearingTime)
                                   .SetEase(Ease.Linear))
                .Join(textCanvasgroup.DOFade(1f, appearingTime / 2f))
                .AppendCallback(() => { particleOb.SetActive(true); })
                .Append(textTransform.DOScale(1.2f, 0.15f)
                                     .SetEase(Ease.Linear))
                .AppendCallback(() => { AudioManager.I.PlaySE("Start"); })
                .Append(textTransform.DOScale(1.0f, 0.15f)
                                     .SetEase(Ease.Linear))
                .AppendInterval(0.5f)
                .Append(textCanvasgroup.DOFade(0f, 0.1f));

        return sequence;
    }
}
