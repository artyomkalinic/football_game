using UnityEngine;

public static class FootballSceneBootstrap
{
    private const float CenterX = -1.65f;
    private const float GoalZ = 10f;
    private const float BackGoalZ = -10f;
    private const float GoalWidth = 3.8f;
    private const float GoalHeight = 1.8f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildFootballLayer()
    {
        GameObject player = GameObject.Find("Player");
        BallPhysics ball = Object.FindFirstObjectByType<BallPhysics>();
        if (player == null || ball == null)
            return;

        EnsurePlayerSetup(player, ball.transform);
        GameObject player2 = EnsureSecondPlayer(player.transform, ball.transform);
        EnsureVisualGoals();
        EnsureFieldLines();
        EnsureGoalkeeperPlacement(ball.transform);

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null && player2 != null)
            controller.SetPassTarget(player2.transform);
    }

    private static void EnsurePlayerSetup(GameObject player, Transform ball)
    {
        if (!player.CompareTag("Player"))
        {
            try { player.tag = "Player"; } catch { }
        }

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb == null) rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 2f;
        rb.angularDamping = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller == null) player.AddComponent<PlayerController>();

        KickTypeManager kickTypeManager = player.GetComponent<KickTypeManager>();
        if (kickTypeManager == null) player.AddComponent<KickTypeManager>();

        Renderer renderer = player.GetComponent<Renderer>();
        if (renderer != null) renderer.material = MakeMaterial("Player_Blue", new Color(0.15f, 0.38f, 1f));
    }

    private static GameObject EnsureSecondPlayer(Transform player, Transform ball)
    {
        GameObject player2 = GameObject.Find("Player2");
        if (player2 == null)
        {
            player2 = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player2.name = "Player2";
            player2.transform.position = new Vector3(CenterX + 3.1f, 1f, -2.0f);
            player2.transform.localScale = new Vector3(0.9f, 1f, 0.9f);
        }

        Rigidbody rb = player2.GetComponent<Rigidbody>();
        if (rb == null) rb = player2.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 2f;
        rb.angularDamping = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;

        BuddyPlayerAI ai = player2.GetComponent<BuddyPlayerAI>();
        if (ai == null) ai = player2.AddComponent<BuddyPlayerAI>();
        ai.Configure(ball, player);

        Renderer renderer = player2.GetComponent<Renderer>();
        if (renderer != null) renderer.material = MakeMaterial("Player2_Cyan", new Color(0.1f, 0.85f, 1f));

        return player2;
    }

    private static void EnsureGoalkeeperPlacement(Transform ball)
    {
        GameObject goalkeeper = GameObject.Find("Goalkeeper");
        if (goalkeeper == null) return;

        goalkeeper.transform.position = new Vector3(CenterX, 1f, 8.75f);

        Rigidbody rb = goalkeeper.GetComponent<Rigidbody>();
        if (rb == null) rb = goalkeeper.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.linearDamping = 3f;

        Renderer renderer = goalkeeper.GetComponent<Renderer>();
        if (renderer != null) renderer.material = MakeMaterial("Goalkeeper_Red", new Color(1f, 0.12f, 0.1f));

        GameObject line = GameObject.Find("Goalline");
        if (line != null)
            line.transform.position = new Vector3(CenterX, 0.5f, 9.25f);
    }

    private static void EnsureVisualGoals()
    {
        EnsureGoalFrame("OpponentGoalFrame", new Vector3(CenterX, 0f, GoalZ), 1f);
        EnsureGoalFrame("OwnGoalFrame", new Vector3(CenterX, 0f, BackGoalZ), -1f);

        GameObject existingGoal = GameObject.Find("PlayerGoal");
        if (existingGoal != null)
        {
            existingGoal.transform.position = new Vector3(CenterX, 0.9f, GoalZ);
            existingGoal.transform.localScale = new Vector3(GoalWidth, GoalHeight, 0.35f);
            BoxCollider col = existingGoal.GetComponent<BoxCollider>();
            if (col != null) col.isTrigger = true;

            Renderer renderer = existingGoal.GetComponent<Renderer>();
            if (renderer != null) renderer.enabled = false;
        }
    }

    private static void EnsureGoalFrame(string rootName, Vector3 rootPosition, float direction)
    {
        if (GameObject.Find(rootName) != null) return;

        GameObject root = new GameObject(rootName);
        root.transform.position = rootPosition;

        float postRadius = 0.12f;
        float halfWidth = GoalWidth * 0.5f;
        Material white = MakeMaterial(rootName + "_White", Color.white);
        Material net = MakeMaterial(rootName + "_Net", new Color(1f, 1f, 1f, 0.28f));

        CreateBar(root.transform, "LeftPost", new Vector3(-halfWidth, GoalHeight * 0.5f, 0f), new Vector3(postRadius, GoalHeight, postRadius), white);
        CreateBar(root.transform, "RightPost", new Vector3(halfWidth, GoalHeight * 0.5f, 0f), new Vector3(postRadius, GoalHeight, postRadius), white);
        CreateBar(root.transform, "Crossbar", new Vector3(0f, GoalHeight, 0f), new Vector3(GoalWidth + postRadius, postRadius, postRadius), white);
        CreateBar(root.transform, "BackNet", new Vector3(0f, GoalHeight * 0.5f, direction * 0.55f), new Vector3(GoalWidth, GoalHeight, 0.035f), net);
        CreateBar(root.transform, "LeftSideNet", new Vector3(-halfWidth, GoalHeight * 0.5f, direction * 0.28f), new Vector3(0.035f, GoalHeight, 0.58f), net);
        CreateBar(root.transform, "RightSideNet", new Vector3(halfWidth, GoalHeight * 0.5f, direction * 0.28f), new Vector3(0.035f, GoalHeight, 0.58f), net);
    }

    private static void EnsureFieldLines()
    {
        if (GameObject.Find("FootballFieldLines") != null) return;

        GameObject root = new GameObject("FootballFieldLines");
        Material white = MakeMaterial("FieldLine_White", Color.white);
        float y = 0.035f;
        float width = 9.0f;
        float length = 19.7f;
        float line = 0.045f;

        CreateBar(root.transform, "CenterLine", new Vector3(CenterX, y, 0f), new Vector3(width, line, line), white);
        CreateBar(root.transform, "LeftTouchLine", new Vector3(CenterX - width / 2f, y, 0f), new Vector3(line, line, length), white);
        CreateBar(root.transform, "RightTouchLine", new Vector3(CenterX + width / 2f, y, 0f), new Vector3(line, line, length), white);
        CreateBar(root.transform, "TopGoalLine", new Vector3(CenterX, y, GoalZ), new Vector3(width, line, line), white);
        CreateBar(root.transform, "BottomGoalLine", new Vector3(CenterX, y, BackGoalZ), new Vector3(width, line, line), white);
        CreateCircle(root.transform, "CenterCircle", new Vector3(CenterX, y + 0.01f, 0f), 1.25f, white);
    }

    private static void CreateBar(Transform parent, string name, Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = localPosition;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = scale;

        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Object.Destroy(collider);

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null) renderer.material = material;
    }

    private static void CreateCircle(Transform parent, string name, Vector3 position, float radius, Material material)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        obj.transform.position = position;

        LineRenderer lineRenderer = obj.AddComponent<LineRenderer>();
        lineRenderer.loop = true;
        lineRenderer.useWorldSpace = false;
        lineRenderer.positionCount = 72;
        lineRenderer.widthMultiplier = 0.045f;
        lineRenderer.material = material;

        for (int i = 0; i < 72; i++)
        {
            float angle = (Mathf.PI * 2f * i) / 72f;
            lineRenderer.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        return material;
    }
}
