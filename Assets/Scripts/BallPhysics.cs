using UnityEngine;

public class BallPhysics : MonoBehaviour
{
    [Header("Physics Settings")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float baseFriction = 0.3f;
    [SerializeField] private float baseBounciness = 0.6f;
    
    [Header("Curve Settings")]
    [SerializeField] private float curveDecayRate = 0.95f;
    
    [Header("Current State")]
    private Vector3 curveForce;
    private bool isHeavyKick;
    private KickType lastKickType;
    private float currentFrictionMultiplier = 1f;
    private float currentBounceMultiplier = 1f;
    
    private bool passedThroughSlowZone;
    private bool bouncedOffWall;
    private int wallBounceCount;
    
    private PhysicsMaterial ballMaterial;
    
    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
            
        SetupPhysicsMaterial();
    }
    
    private void SetupPhysicsMaterial()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            ballMaterial = new PhysicsMaterial("BallMaterial");
            ballMaterial.dynamicFriction = baseFriction;
            ballMaterial.staticFriction = baseFriction;
            ballMaterial.bounciness = baseBounciness;
            ballMaterial.frictionCombine = PhysicsMaterialCombine.Average;
            ballMaterial.bounceCombine = PhysicsMaterialCombine.Average;
            col.material = ballMaterial;
        }
    }
    
    private void FixedUpdate()
    {
        ApplyCurveEffect();
        UpdatePhysicsMaterial();
    }
    
    private void ApplyCurveEffect()
    {
        if (curveForce.magnitude > 0.01f)
        {
            rb.AddForce(curveForce, ForceMode.Force);
            curveForce *= curveDecayRate;
        }
        else
        {
            curveForce = Vector3.zero;
        }
    }
    
    private void UpdatePhysicsMaterial()
    {
        if (ballMaterial != null)
        {
            ballMaterial.dynamicFriction = baseFriction * currentFrictionMultiplier;
            ballMaterial.staticFriction = baseFriction * currentFrictionMultiplier;
            ballMaterial.bounciness = baseBounciness * currentBounceMultiplier;
        }
    }
    
    public void ApplyKickForce(Vector3 force)
    {
        SetHeavyKickMode(false);
        rb.linearVelocity = Vector3.zero; 
        rb.AddForce(force, ForceMode.Impulse);
        
        passedThroughSlowZone = false;
        bouncedOffWall = false;
        wallBounceCount = 0;
    }
    
    public void ApplyCurve(Vector3 curve)
    {
        curveForce = curve;
    }
    
    public void SetHeavyKickMode(bool heavy)
    {
        isHeavyKick = heavy;
        
        if (heavy)
        {
            rb.mass = 2f;
        }
        else
        {
            rb.mass = 1f;
        }
    }
    
    public void SetLastKickType(KickType type)
    {
        lastKickType = type;
    }
    
    public KickType GetLastKickType()
    {
        return lastKickType;
    }
    
    public void SetFrictionMultiplier(float multiplier)
    {
        currentFrictionMultiplier = multiplier;
    }
    
    public void SetBounceMultiplier(float multiplier)
    {
        currentBounceMultiplier = multiplier;
    }
    
    public void ApplySlowEffect(float slowAmount)
    {
        rb.linearVelocity *= (1f - slowAmount);
        passedThroughSlowZone = true;
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            bouncedOffWall = true;
            wallBounceCount++;
        }
    }
    
    public bool PassedThroughSlowZone() => passedThroughSlowZone;
    public bool BouncedOffWall() => bouncedOffWall;
    public int GetWallBounceCount() => wallBounceCount;
    public bool IsHeavyKick() => isHeavyKick;
    
    public void ResetBall(Vector3 position)
    {
        transform.position = position;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        curveForce = Vector3.zero;
        isHeavyKick = false;
        currentFrictionMultiplier = 1f;
        currentBounceMultiplier = 1f;
        passedThroughSlowZone = false;
        bouncedOffWall = false;
        wallBounceCount = 0;
    }
}
