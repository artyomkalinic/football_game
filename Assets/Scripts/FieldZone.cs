using UnityEngine;

public abstract class FieldZone : MonoBehaviour
{
    [Header("Zone Settings")]
    [SerializeField] protected Color zoneColor = Color.white;
    [SerializeField] protected bool visualizeZone = true;

    protected virtual void Start()
    {
        if (visualizeZone)
        {
            SetupVisuals();
        }
    }

    protected virtual void SetupVisuals()
    {
        Renderer renderer = GetComponent<Renderer>();

        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Material mat = new Material(shader);

            Color transparentColor = new Color(
                zoneColor.r,
                zoneColor.g,
                zoneColor.b,
                0.35f
            );

            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", transparentColor);
            }
            else if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", transparentColor);
            }

            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1);
            }

            if (mat.HasProperty("_AlphaClip"))
            {
                mat.SetFloat("_AlphaClip", 0);
            }

            mat.renderQueue = 3000;
            renderer.material = mat;
        }
    }

    protected abstract void ApplyZoneEffect(BallPhysics ball);
    protected abstract void RemoveZoneEffect(BallPhysics ball);

    private void OnTriggerEnter(Collider other)
    {
        BallPhysics ball = other.GetComponent<BallPhysics>();

        if (ball != null)
        {
            ApplyZoneEffect(ball);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        BallPhysics ball = other.GetComponent<BallPhysics>();

        if (ball != null)
        {
            RemoveZoneEffect(ball);
        }
    }
}
