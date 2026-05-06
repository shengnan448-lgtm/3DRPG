using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeManager : SingleTon<FadeManager>
{
    private CanvasGroup canvasGroup;
    protected override void Awake()
    {
        base.Awake();
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public IEnumerator FadeOut(float time)
    {
        while (canvasGroup.alpha<1)
        {
            canvasGroup.alpha += Time.deltaTime / time;
            yield return null;
        }
    }

    public IEnumerator FadeIn(float time)
    {
        while (canvasGroup.alpha !=0)
        {
            canvasGroup.alpha -= Time.deltaTime / time;
            yield return null;
        }
    }
}
