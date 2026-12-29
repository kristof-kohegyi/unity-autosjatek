using UnityEngine;
using UnityEngine.EventSystems;

public class Mybutton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private Vector3 normalScale;
    private bool pressed;

    private void Awake() => normalScale = transform.localScale;
    public void OnPointerDown(PointerEventData data) => pressed = true;
    public void OnPointerUp(PointerEventData data) => pressed = false;
    public void OnPointerExit(PointerEventData data) => pressed = false;

    private void Update()
    {
        Vector3 target = normalScale * (pressed ? 0.94f : 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, target, 1f - Mathf.Exp(-25f * Time.unscaledDeltaTime));
    }

    private void OnDisable()
    {
        pressed = false;
        transform.localScale = normalScale;
    }
}
