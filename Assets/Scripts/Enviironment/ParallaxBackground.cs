using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("Parallax Layers")]
    public ParallaxLayer[] layers;

    [Header("Camera")]
    [SerializeField] private Camera targetCamera;

    private void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        CreateCopies();
    }

    private void Update()
    {
        for (int i = 0; i < layers.Length; i++)
        {
            ParallaxLayer layer = layers[i];

            if (layer.sprite == null || layer.copy == null)
                continue;

            if (layer.speed <= 0f)
                continue;

            MoveSprite(layer.sprite, layer.speed);
            MoveSprite(layer.copy, layer.speed);

            CheckLoop(layer.sprite, layer.copy);
            CheckLoop(layer.copy, layer.sprite);
        }
    }

    private void CreateCopies()
    {
        for (int i = 0; i < layers.Length; i++)
        {
            ParallaxLayer layer = layers[i];

            if (layer.sprite == null)
                continue;

            if (layer.speed <= 0f)
                continue;

            SpriteRenderer originalRenderer =
                layer.sprite.GetComponent<SpriteRenderer>();

            if (originalRenderer == null)
                continue;

            GameObject copy = Instantiate(
                layer.sprite.gameObject,
                layer.sprite.parent
            );

            copy.name = layer.sprite.name + "_Copy";

            float width = originalRenderer.bounds.size.x;

            copy.transform.position =
                layer.sprite.position +
                Vector3.right * width;

            layer.copy = copy.transform;
        }
    }

    private void MoveSprite(
        Transform sprite,
        float speed
    )
    {
        sprite.Translate(
            Vector3.left *
            speed *
            Time.deltaTime,
            Space.World
        );
    }

    private void CheckLoop(
        Transform current,
        Transform other
    )
    {
        SpriteRenderer currentRenderer =
            current.GetComponent<SpriteRenderer>();

        SpriteRenderer otherRenderer =
            other.GetComponent<SpriteRenderer>();

        if (currentRenderer == null ||
            otherRenderer == null)
            return;

        float cameraLeft =
            targetCamera.ViewportToWorldPoint(
                new Vector3(0f, 0f, 0f)
            ).x;

        if (currentRenderer.bounds.max.x < cameraLeft)
        {
            float newX =
                otherRenderer.bounds.max.x +
                currentRenderer.bounds.extents.x;

            current.position = new Vector3(
                newX,
                current.position.y,
                current.position.z
            );
        }
    }
}
[System.Serializable]
public class ParallaxLayer
{
    [Header("Original Background")]
    public Transform sprite;

    [Header("Movement")]
    public float speed;

    [HideInInspector]
    public Transform copy;
}