using UnityEngine;

public class Loading : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private RectTransform loadingBall;
    [SerializeField] private float rotationSpeed = 180f;

    private void Update()
    {
        loadingBall.Rotate(
            0f,
            0f,
            -rotationSpeed * Time.unscaledDeltaTime
        );
    }
}
