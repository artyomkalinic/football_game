using UnityEngine;
using TMPro;

public enum KickType
{
    Normal,
    Curved,
    Heavy
}

public class KickTypeManager : MonoBehaviour
{
    [Header("Normal Kick")]
    [SerializeField] private float normalForceMultiplier = 1f;

    [Header("Curved Kick")]
    [SerializeField] private float curvedForceMultiplier = 0.85f;
    [SerializeField] private float curveStrength = 3f;

    [Header("Heavy Kick")]
    [SerializeField] private float heavyForceMultiplier = 1.5f;
    [SerializeField] private float heavyDownforce = 2f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI kickTypeText;
    [SerializeField] private bool showOnlyTypeName = true;

    [Header("Current State")]
    [SerializeField] private KickType currentKickType = KickType.Normal;

    private void Awake()
    {
        AutoFindKickTypeText();
    }

    private void Start()
    {
        UpdateKickTypeUI();
    }

    public void SetKickType(KickType type)
    {
        currentKickType = type;
        UpdateKickTypeUI();

        Debug.Log($"Kick Type Changed to: {currentKickType}");
    }

    public KickType GetCurrentKickType()
    {
        return currentKickType;
    }

    public void ApplyKick(BallPhysics ball, Vector3 direction, float baseForce)
    {
        switch (currentKickType)
        {
            case KickType.Normal:
                ApplyNormalKick(ball, direction, baseForce);
                break;

            case KickType.Curved:
                ApplyCurvedKick(ball, direction, baseForce);
                break;

            case KickType.Heavy:
                ApplyHeavyKick(ball, direction, baseForce);
                break;
        }

        ball.SetLastKickType(currentKickType);
    }

    private void ApplyNormalKick(BallPhysics ball, Vector3 direction, float baseForce)
    {
        float force = baseForce * normalForceMultiplier;
        ball.ApplyKickForce(direction * force);
    }

    private void ApplyCurvedKick(BallPhysics ball, Vector3 direction, float baseForce)
    {
        float force = baseForce * curvedForceMultiplier;

        ball.ApplyKickForce(direction * force);

        Vector3 perpendicular = Vector3.Cross(direction, Vector3.up).normalized;
        ball.ApplyCurve(perpendicular * curveStrength);
    }

    private void ApplyHeavyKick(BallPhysics ball, Vector3 direction, float baseForce)
    {
        float force = baseForce * heavyForceMultiplier;

        Vector3 kickForce = direction * force;
        kickForce += Vector3.down * heavyDownforce;

        ball.ApplyKickForce(kickForce);
        ball.SetHeavyKickMode(true);
    }

    private void UpdateKickTypeUI()
    {
        if (kickTypeText == null)
            AutoFindKickTypeText();

        if (kickTypeText == null)
            return;

        kickTypeText.text = showOnlyTypeName
            ? currentKickType.ToString()
            : $"Kick: {currentKickType}";

        switch (currentKickType)
        {
            case KickType.Normal:
                kickTypeText.color = Color.white;
                break;

            case KickType.Curved:
                kickTypeText.color = Color.cyan;
                break;

            case KickType.Heavy:
                kickTypeText.color = Color.red;
                break;
        }
    }

    private void AutoFindKickTypeText()
    {
        if (kickTypeText != null)
            return;

        TextMeshProUGUI[] texts = FindObjectsOfType<TextMeshProUGUI>(true);

        foreach (TextMeshProUGUI text in texts)
        {
            string objectName = text.gameObject.name.ToLower();

            if (objectName.Contains("kick") || objectName.Contains("type"))
            {
                kickTypeText = text;
                return;
            }
        }
    }
}
