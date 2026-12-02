using UnityEngine;

public class DropInput : MonoBehaviour
{
    [SerializeField] private float radius = 70.71f;
    [SerializeField] private int id;
    public int GetID() { return id; }

    private char value = '-';
    public char GetValue() { return value; }

    public void TryReceive(Draggable draggable, Vector3 position)
    {
        float distance = Vector2.Distance(RectTransformUtility.WorldToScreenPoint(null, position), RectTransformUtility.WorldToScreenPoint(null, transform.position));

        if (distance <= radius)
            value = draggable.GetValue();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
