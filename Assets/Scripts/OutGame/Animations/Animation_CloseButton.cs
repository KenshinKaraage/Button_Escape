using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class Animation_CloseButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Transform gearTransform;
    [SerializeField] private Animation_Setting settingAnimation;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && TitleManager.instance.CurrentMode == TitleManager.SETTING)
        {
            Close();
        }
    }


    public void Stress()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(gearTransform.DOScale(1.2f, 0.2f)
                                     .SetEase(Ease.OutQuad));
    }

    public void Disstress()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(gearTransform.DOScale(1f, 0.2f)
                                    .SetEase(Ease.OutQuad));
    }

    private void Close()
    {
        AudioManager.I.PlaySE("Cancel");

        Disstress();

        Sequence sequence = DOTween.Sequence();
        sequence.AppendCallback(() => settingAnimation.Disappear())
                .AppendInterval(0.3f)
                .AppendCallback(() => TitleManager.instance.ChangeMode(TitleManager.TITLE));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Close();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Stress();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Disstress();
    }
}
