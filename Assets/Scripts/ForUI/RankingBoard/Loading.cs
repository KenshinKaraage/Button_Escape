using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Loading : MonoBehaviour
{
    [SerializeField] private float animationInterval;
    [SerializeField] private TMP_Text text;

    private int currentFrame;
    private float timer;

    private string[] texts = new string[] {
        "Now Loading",
        "Now Loading.",
        "Now Loading..",
        "Now Loading...",

    };

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > animationInterval)
        {
            timer = 0;
            text.text = texts[currentFrame];
            currentFrame = currentFrame + 1 < texts.Length ? currentFrame + 1 : 0;
        }
    }

    public void SetAnimation()
    {
        timer = 0f;
        currentFrame = 0;
    }
}
