using UnityEngine;

public class TeamPlayerManager : MonoBehaviour
{
    [Header("Players")]
    [SerializeField] private PlayerController player1;
    [SerializeField] private PlayerController player2;

    [Header("Ball")]
    [SerializeField] private Transform ball;

    [Header("Switching")]
    [SerializeField] private float aiPauseAfterSwitch = 0.35f;

    [Header("AI Support Settings")]
    [SerializeField] private float supportDistanceX = 3f;
    [SerializeField] private float supportDistanceZ = 2.2f;
    [SerializeField] private float supportSpeed = 3.6f;
    [SerializeField] private float fieldHalfWidth = 7f;
    [SerializeField] private float fieldMinZ = -9f;
    [SerializeField] private float fieldMaxZ = 9f;

    [Header("AI Stability")]
    [SerializeField] private float minDistanceFromActivePlayer = 2.2f;
    [SerializeField] private float minDistanceFromBall = 1.4f;

    [Header("Auto Action Settings")]
    [SerializeField] private bool inactivePlayerCanAutoShoot = true;
    [SerializeField] private bool inactivePlayerCanAutoPass = false;
    [SerializeField] private float autoActionDistanceToBall = 1.2f;
    [SerializeField] private float autoShootZ = 5.8f;
    [SerializeField] private float autoShootForce = 12f;
    [SerializeField] private float autoPassForce = 7f;
    [SerializeField] private float autoActionCooldown = 1.8f;

    private PlayerController activePlayer;
    private PlayerController inactivePlayer;

    private float lastAutoActionTime;
    private float lastSwitchTime;

    private void Start()
    {
        AutoFindReferences();

        if (player1 == null || player2 == null)
        {
            Debug.LogError("TeamPlayerManager: не найдены оба игрока. Назови их Player и Player2 или назначь вручную в Inspector.");
            enabled = false;
            return;
        }

        activePlayer = player1;
        inactivePlayer = player2;

        ApplyControlState();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SwitchPlayer();
        }

        UpdatePassTargets();
    }

    private void FixedUpdate()
    {
        if (Time.time < lastSwitchTime + aiPauseAfterSwitch)
            return;

        MoveInactivePlayerSmartly();
        TryInactiveAutoAction();
    }

    private void AutoFindReferences()
    {
        if (player1 == null)
        {
            GameObject p1 = GameObject.Find("Player");
            if (p1 != null)
                player1 = p1.GetComponent<PlayerController>();
        }

        if (player2 == null)
        {
            GameObject p2 = GameObject.Find("Player2");
            if (p2 != null)
                player2 = p2.GetComponent<PlayerController>();
        }

        if (ball == null)
        {
            GameObject b = GameObject.Find("Ball");
            if (b != null)
                ball = b.transform;
        }
    }

    private void SwitchPlayer()
    {
        PlayerController oldActive = activePlayer;

        activePlayer = inactivePlayer;
        inactivePlayer = oldActive;

        StopPlayerRigidbody(player1);
        StopPlayerRigidbody(player2);

        lastSwitchTime = Time.time;

        ApplyControlState();

        Debug.Log("Active player: " + activePlayer.name);
    }

    private void ApplyControlState()
    {
        player1.SetHumanControlled(player1 == activePlayer);
        player2.SetHumanControlled(player2 == activePlayer);

        UpdatePassTargets();
    }

    private void UpdatePassTargets()
    {
        if (player1 != null && player2 != null)
        {
            player1.SetPassTarget(player2.transform);
            player2.SetPassTarget(player1.transform);
        }
    }

    private void MoveInactivePlayerSmartly()
    {
        if (inactivePlayer == null || activePlayer == null || ball == null)
            return;

        Rigidbody inactiveRb = inactivePlayer.GetComponent<Rigidbody>();
        if (inactiveRb == null)
            return;

        Vector3 target = CalculateSupportTarget();

        Vector3 current = inactivePlayer.transform.position;
        Vector3 toTarget = target - current;
        toTarget.y = 0f;

        if (toTarget.magnitude < 0.15f)
        {
            inactiveRb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 newPosition = Vector3.MoveTowards(
            current,
            target,
            supportSpeed * Time.fixedDeltaTime
        );

        inactiveRb.MovePosition(newPosition);

        if (toTarget.magnitude > 0.2f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(toTarget.normalized);
            inactivePlayer.transform.rotation = Quaternion.Slerp(
                inactivePlayer.transform.rotation,
                targetRotation,
                7f * Time.fixedDeltaTime
            );
        }
    }

    private Vector3 CalculateSupportTarget()
    {
        Vector3 activePos = activePlayer.transform.position;
        Vector3 ballPos = ball.position;

        float side = activePos.x <= 0f ? 1f : -1f;

        Vector3 target = new Vector3(
            ballPos.x + side * supportDistanceX,
            inactivePlayer.transform.position.y,
            ballPos.z + supportDistanceZ
        );

        target.x = Mathf.Clamp(target.x, -fieldHalfWidth, fieldHalfWidth);
        target.z = Mathf.Clamp(target.z, fieldMinZ, fieldMaxZ);

        Vector3 fromActive = target - activePos;
        fromActive.y = 0f;

        if (fromActive.magnitude < minDistanceFromActivePlayer)
        {
            target += fromActive.normalized * minDistanceFromActivePlayer;
        }

        Vector3 fromBall = target - ballPos;
        fromBall.y = 0f;

        if (fromBall.magnitude < minDistanceFromBall)
        {
            target += fromBall.normalized * minDistanceFromBall;
        }

        target.x = Mathf.Clamp(target.x, -fieldHalfWidth, fieldHalfWidth);
        target.z = Mathf.Clamp(target.z, fieldMinZ, fieldMaxZ);

        return target;
    }

    private void TryInactiveAutoAction()
    {
        if (inactivePlayer == null || activePlayer == null || ball == null)
            return;

        if (Time.time < lastAutoActionTime + autoActionCooldown)
            return;

        float distanceToBall = Vector3.Distance(inactivePlayer.transform.position, ball.position);
        if (distanceToBall > autoActionDistanceToBall)
            return;

        BallPhysics ballPhysics = ball.GetComponent<BallPhysics>();
        if (ballPhysics == null)
            return;

        if (inactivePlayer.transform.position.z >= autoShootZ && inactivePlayerCanAutoShoot)
        {
            Vector3 shotDirection = Vector3.forward;
            ballPhysics.ApplyKickForce(shotDirection * autoShootForce);
            ballPhysics.SetLastKickType(KickType.Normal);

            lastAutoActionTime = Time.time;
            Debug.Log(inactivePlayer.name + " auto shot");
        }
        else if (inactivePlayerCanAutoPass)
        {
            Vector3 passDirection = activePlayer.transform.position - ball.position;
            passDirection.y = 0f;

            if (passDirection.magnitude < 0.1f)
                return;

            passDirection.Normalize();

            ballPhysics.ApplyKickForce(passDirection * autoPassForce);
            ballPhysics.SetLastKickType(KickType.Normal);

            lastAutoActionTime = Time.time;
            Debug.Log(inactivePlayer.name + " auto pass");
        }
    }

    private void StopPlayerRigidbody(PlayerController player)
    {
        if (player == null)
            return;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
        }
    }
}
