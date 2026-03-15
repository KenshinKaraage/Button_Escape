using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

public class Animation_SettingButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private CanvasGroup gearCanvasgroup;
    [SerializeField] private Transform gearTransform;

    private void Start()
    {
        TitleManager.instance.AddAction(TitleManager.READY, Reset);
        TitleManager.instance.AddAction(TitleManager.TITLE, Appear);
        TitleManager.instance.AddAction(TitleManager.SETTING, Rotate);
    }

    public void Reset()
    {
        gearCanvasgroup.alpha = 0f;
        gearCanvasgroup.interactable = true;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && TitleManager.instance.CurrentMode == TitleManager.TITLE)
        {
            OnPushed();
        }
    }

    private void OnPushed()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(0.1f)
                .AppendCallback(() => TitleManager.instance.ChangeMode(TitleManager.SETTING));
    }

    public void Appear()
    {
        if (gearCanvasgroup != null)
        {
            gearCanvasgroup.alpha = 1f;
            gearCanvasgroup.interactable = true;
        }
    }

    public void Rotate()
    {
        AudioManager.I.PlaySE("Button");

        Disstress();
        Sequence sequence = DOTween.Sequence();
        sequence.Append(gearTransform.DOLocalRotate(Vector3.forward * -90f, 0.3f)
                                     .SetRelative());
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


    public void OnPointerDown(PointerEventData eventData)
    {
        if (TitleManager.instance.CurrentMode != TitleManager.TITLE) return;
        OnPushed();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (TitleManager.instance.CurrentMode != TitleManager.TITLE) return;
        Stress();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TitleManager.instance.CurrentMode != TitleManager.TITLE) return;
        Disstress();
    }
}
