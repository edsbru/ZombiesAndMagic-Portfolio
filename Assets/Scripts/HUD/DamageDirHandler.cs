using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageDirHandler : MonoBehaviour
{
    private Image _damageImage;
    public Color damageColor;
    public Color invisibleColor;

    public static DamageDirHandler Instance = null;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            return;
        }
        Destroy(gameObject);
    }

    void Start()
    {
        _damageImage = GetComponent<Image>();
        _damageImage.color = invisibleColor;
    }

    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.Tab))
    //    {

    //        SetDamageIndicator(Vector3.down + Vector3.left, Vector3.zero);
    //    }
    //}

    public static void SetDamageIndicator(Vector3 damageOrigin, Vector3 playerPos)
    {
        Vector3 displacement = playerPos - damageOrigin; //x, z
        Vector2 displacement2D = new Vector2 (displacement.x, displacement.z);
        Instance._damageImage.rectTransform.anchoredPosition = displacement2D.normalized * 20f;
    }
}
