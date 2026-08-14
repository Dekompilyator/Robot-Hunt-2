using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    private RectTransform joystickTransform;
    private RectTransform handleTransform;
    private Vector2 inputVector;

    public float HandlePull = 1.0f; // ћасштабирование выт€гивани€ ручки

    void Start()
    {
        joystickTransform = GetComponent<RectTransform>();
        handleTransform = joystickTransform.GetChild(0).GetComponent<RectTransform>();
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(joystickTransform, eventData.position, eventData.pressEventCamera, out position))
        {
            position.x = (position.x / joystickTransform.sizeDelta.x) * 2 - 1;
            position.y = (position.y / joystickTransform.sizeDelta.y) * 2 - 1;

            inputVector = new Vector2(position.x, position.y);
            inputVector = inputVector.magnitude > 1.0f ? inputVector.normalized : inputVector;

            // ”читываем значение HandlePull дл€ максимального выт€гивани€ ручки
            handleTransform.anchoredPosition = new Vector2(inputVector.x * (joystickTransform.sizeDelta.x / 2) * HandlePull, inputVector.y * (joystickTransform.sizeDelta.y / 2) * HandlePull);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        handleTransform.anchoredPosition = Vector2.zero;
    }

    public float Horizontal()
    {
        return inputVector.x;
    }

    public float Vertical()
    {
        return inputVector.y;
    }
}
