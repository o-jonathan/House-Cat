using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float range = 0.25f;
    [SerializeField] private float rotationSpeed = 90;
    [Header("References")]
    [SerializeField] private Transform keyModel;
    [SerializeField] private Transform keyShine;
    [SerializeField] private Transform mainCam;

    private float baseScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseScale = keyShine.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        HandleAnimation();
    }

    void HandleAnimation()
    {
        Vector3 targetPos = Mathf.Sin(Time.time * speed) * range * Vector3.up + transform.position;
        keyModel.SetPositionAndRotation(
            Vector3.Lerp(keyModel.position, targetPos, Time.deltaTime*speed),
            Quaternion.Euler(0,keyModel.rotation.y + Time.time * rotationSpeed, 0));

        keyShine.localScale = ((Mathf.Cos(2 * speed * Time.time) * -(2 * range)) + (2 * range) + 0.1f) * baseScale * Vector3.one;
        keyShine.rotation = Quaternion.LookRotation(mainCam.position - keyShine.position) * Quaternion.Euler(90,0,0);
    }
}
