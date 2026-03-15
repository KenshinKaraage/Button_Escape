using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UIElements;

public class Animation_Camera : MonoBehaviour
{
    [SerializeField] private Vector3 fromRotation;
    [SerializeField] private Vector3 toRotation;

    private void Start()
    {
        TitleManager.instance.AddAction(TitleManager.READY, Focus);
        TitleManager.instance.AddAction(TitleManager.TITLE, Focus);
        TitleManager.instance.AddAction(TitleManager.SETTING, Unfocus);
    }

    private void Focus()
    {
        transform.DOLocalRotate(fromRotation, 0.3f);
    }

    private void Unfocus()
    {
        transform.DOLocalRotate(toRotation, 0.3f);
    }
}
