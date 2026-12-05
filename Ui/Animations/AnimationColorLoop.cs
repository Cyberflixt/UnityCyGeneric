using UnityEngine;
using UnityEngine.UI;

public class AnimationColorLoop : MonoBehaviour
{
    [SerializeField] private Color colorA;
    [SerializeField] private Color colorB;
    [SerializeField] private float duration = 2;
    [SerializeField] private Image image;

    void Update()
    {
        float t = Mathf.Sin(Time.unscaledTime * Mathf.PI / duration) / 2f + 0.5f;
        image.color = Color.Lerp(colorA, colorB, t);
    }
}
