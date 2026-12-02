using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;

    [SerializeField] private char value;
    public char GetValue() { return value; }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        rectTransform.rotation = Quaternion.Euler(0,0, Random.Range(-22.5f, 22.5f));
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        foreach (DropInput input in canvas.GetComponentsInChildren<DropInput>())
        {
            input.TryReceive(this, rectTransform.position);
        }
    }
}
