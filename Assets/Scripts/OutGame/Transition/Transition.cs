using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Transition : MonoBehaviour
{
    [SerializeField] private List<Transform> transformList;

    public void Out()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(DOTween.To(() => 0f, (x) => PlayTransition(x), 1f, 0.75f));
    }

    public void In()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(DOTween.To(() => 1f, (x) => PlayTransition(x), 0f, 0.75f));
    }

    private void PlayTransition(float x)
    {
        for (int i = 0; i < transformList.Count; i++)
        {
            Transform transform = transformList[i];
            float currentWidth = Mathf.Clamp01(2 * x - (i / (float)transformList.Count));
            transform.localScale = new Vector3(currentWidth, 1, 1);
        }
    }
}
