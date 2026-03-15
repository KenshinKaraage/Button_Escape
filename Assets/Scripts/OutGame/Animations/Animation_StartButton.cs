using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

public class Animation_StartButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private CanvasGroup startButtonCanvasgroup;
    [SerializeField] private RectTransform line1;
    [SerializeField] private RectTransform line2;
    [SerializeField] private CanvasGroup textCanvasgroup;
    [SerializeField] private Image secondFrameImage;
    [SerializeField] private TMP_Text text;
    [SerializeField] private Transform textTransform;

    [SerializeField] private Color defaultTextColor;
    [SerializeField] private Color secondTextColor;

    [SerializeField] private float lineWidth;
    [SerializeField] private float lineHeight;

    [SerializeField] private float time;

    Sequence appearSequence;

    private void Start()
    {
        TitleManager.instance.AddAction(TitleManager.READY, Reset);
        TitleManager.instance.AddAction(TitleManager.TITLE, Appear);
        TitleManager.instance.AddAction(TitleManager.START, Activate);
        TitleManager.instance.AddAction(TitleManager.SETTING, Hide);

        appearSequence = DOTween.Sequence()
                                .Append(DOTween.To(() => 0f, x => ExtendLine(line1, x), lineWidth, time))
                                .Join(DOTween.To(() => 0f, x => ExtendLine(line2, x), lineWidth, time))
                                .Join(textCanvasgroup.DOFade(1f, 0.1f))
                                .Pause();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && TitleManager.instance.CurrentMode == TitleManager.TITLE)
        {
            TitleManager.instance.ChangeMode(TitleManager.START);
        }
    }

    public void Reset()
    {
        text.color = defaultTextColor;
        startButtonCanvasgroup.alpha = 0f;
        startButtonCanvasgroup.interactable = false;
    }

    public void Hide()
    {
        Sequence hideSequence = DOTween.Sequence();
        hideSequence.Append(startButtonCanvasgroup.DOFade(0f, 0.1f))
                    .AppendCallback(() =>
                    {
                        startButtonCanvasgroup.interactable = false;
                    });
    }

    public void Appear()
    {
        startButtonCanvasgroup.alpha = 1f;
        startButtonCanvasgroup.interactable = true;

        line1.sizeDelta = Vector2.zero;
        line2.sizeDelta = Vector2.zero;
        textCanvasgroup.alpha = 0f;

        appearSequence.Play();
    }

    private void Stress()
    {
        textTransform.DOScale(1.2f, 0.2f)
                     .SetEase(Ease.OutQuad);
    }

    private void Disstress()
    {
        textTransform.DOScale(1f, 0.2f)
                     .SetEase(Ease.OutQuad);
    }

    public void Activate()
    {
        AudioManager.I.PlaySE("Play");
        AudioManager.I.FadeOutBGM(0.5f);

        Disstress();
        Sequence activateSequence = DOTween.Sequence();
        activateSequence.Append(DOTween.To(() => 0f, x => OpenFrame(x), 1f, time))
                        .Join(text.DOColor(secondTextColor, time));
    }

    private void ExtendLine(RectTransform rectTransform ,float x)
    {
        rectTransform.sizeDelta = new Vector2(x, lineHeight);
    }

    private void OpenFrame(float x)
    {
        secondFrameImage.fillAmount = x;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (TitleManager.instance.CurrentMode != TitleManager.TITLE) return;
        TitleManager.instance.ChangeMode(TitleManager.START);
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
