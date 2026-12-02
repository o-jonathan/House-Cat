using UnityEngine;
using UnityEngine.SceneManagement;

public class story : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private RectTransform text;
    [SerializeField] private int sceneID;

    void Update()
    {
        text.anchoredPosition += speed * Time.deltaTime * Vector2.up;
        
        if (text.anchoredPosition.y >= 1400.0)
            SceneManager.LoadScene(sceneID);
    }
}
