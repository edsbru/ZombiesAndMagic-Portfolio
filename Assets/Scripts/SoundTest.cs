using UnityEngine;
using UnityEngine.EventSystems;

public class SoundTest : MonoBehaviour, IPointerUpHandler
{
    public AudioClip testClip;

    //public void OnEndDrag(PointerEventData eventData)
    //{
    //    Debug.Log("UP");
    //    SoundManager.instance.PlaySFX(testClip);
    //}

    public void OnPointerUp(PointerEventData eventData)
    {
        SoundManager.instance.PlaySFX(testClip);
    }
}
