using UnityEngine;
using UnityEngine.EventSystems;
// Put this on JoystickBase (the ring). The ring itself receives the touches.
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform joystickBase; // The white ring. Stays in place.
    [SerializeField] private RectTransform knob;         // The ball inside the ring
    [SerializeField] private float ringPadding = 0f;     // Optional: keeps the ball a bit away from the ring line
    // Values from -1 to 1. Other scripts read this to move the player.
    public Vector2 Direction { get; private set; }
    private float handleRange; // How far the ball can travel from the center
    private void Start()
    {
        // The ball can move until its edge touches the inside of the ring
        float baseRadius = joystickBase.rect.width * 0.5f;
        float knobRadius = knob.rect.width * 0.5f;
        handleRange = Mathf.Max(0f, baseRadius - knobRadius - ringPadding);
        ResetKnob();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        MoveKnob(eventData);
    }
    public void OnDrag(PointerEventData eventData)
    {
        MoveKnob(eventData);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        // Let go: the ball returns to the center and the player stops
        ResetKnob();
    }
    private void MoveKnob(PointerEventData eventData)
    {
        // Convert the touch position into the ring's local space (the center is 0,0)
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickBase, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;
        // Keep the ball inside the ring, even if the finger goes past the edge
        Vector2 offset = Vector2.ClampMagnitude(localPoint, handleRange);
        knob.anchoredPosition = offset;
        Direction = handleRange > 0f ? offset / handleRange : Vector2.zero;
    }
    private void ResetKnob()
    {
        knob.anchoredPosition = Vector2.zero;
        Direction = Vector2.zero;
    }
}
