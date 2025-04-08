using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageIndicatorBehaviour : MonoBehaviour
{
    private Image _damageImage;
    public Color damageColor;
    public Color invisibleColor;
    public float fadeDuration = 4f;

    void Start()
    {
        _damageImage = GetComponent<Image>();
        StartCoroutine(FadeOutIndicator());
    }

    IEnumerator FadeOutIndicator()
    {
        yield return new WaitForSeconds(2f);
        Color imageColor;
        do
        {
            imageColor = _damageImage.color;
            imageColor.a -= Time.deltaTime / fadeDuration;
            _damageImage.color = imageColor;
            yield return null;
        } while (imageColor.a > invisibleColor.a);
        Destroy(gameObject);
    }
}
