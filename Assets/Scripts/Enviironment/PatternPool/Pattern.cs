using UnityEngine;

public class Pattern : MonoBehaviour
{
    [Header("Pattern Points")]

    [Tooltip("Marker placed at the beginning of the pattern.")]
    [SerializeField] private GameObject startPointOBJ;

    [Tooltip("Marker used to determine when this pattern should be returned to the pool.")]
    [SerializeField] private GameObject endPointOBJ;

    private float endPointX;

    private void Start()
    {
        endPointX = GameManager.Instance.GetEndPoint();
    }

    private void Update()
    {
        if (endPointOBJ.transform.position.x <= endPointX)
        {
            gameObject.SetActive(false);
            return;
        }

        transform.Translate(
            Vector3.left *
            GameManager.Instance.GetObstacleSpeed() *
            Time.deltaTime
        );
    }

    public Transform GetStartPoint()
    {
        return startPointOBJ.transform;
    }

    public Transform GetEndPoint()
    {
        return endPointOBJ.transform;
    }
}