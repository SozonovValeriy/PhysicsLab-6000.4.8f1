// Unity 6000.4.8f1 — PhysicsLab
// API: linearDamping/angularDamping, PhysicsMaterial, FindAnyObjectByType, URP Lit shader
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class PhysicsLabSetup
{
    // ══════════════════════════════════════════════════════════
    //  ЗАДАНИЕ 1 — Мини-боулинг
    // ══════════════════════════════════════════════════════════
    [MenuItem("PhysicsLab/Задание 1 — Мини-боулинг", false, 1)]
    static void SetupBowling()
    {
        NewScene();
        SetupBowlingLighting();

        const float laneHW  = 0.85f;
        const float laneLen = 18f;
        const float pinSp   = 0.38f;
        float rowStep = pinSp * Mathf.Sqrt(3f) * 0.5f;

        // Тёмный пол зала
        MakeBox("AlleyFloor",
            new Vector3(0f, -0.015f, laneLen * 0.5f),
            new Vector3(12f, 0.015f, laneLen + 4f),
            MakeMat(new Color(0.10f, 0.09f, 0.08f), 0.15f));

        // Деревянная дорожка
        GameObject lane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        lane.name = "Lane";
        lane.transform.position   = new Vector3(0f, 0f, laneLen * 0.5f);
        lane.transform.localScale = new Vector3(laneHW * 0.2f, 1f, laneLen * 0.1f);
        Apply(lane, MakeMat(new Color(0.88f, 0.70f, 0.40f), 0.85f));

        // Линия фола
        MakeBox("FoulLine",
            new Vector3(0f, 0.005f, 1.4f),
            new Vector3(laneHW * 2f, 0.004f, 0.04f),
            MakeMat(new Color(0.08f, 0.08f, 0.08f), 0.3f));

        // Прицельные стрелки
        float[] arrowXArr = { -0.5f, -0.25f, 0f, 0.25f, 0.5f };
        foreach (float ax in arrowXArr)
            MakeBox("Arrow", new Vector3(ax, 0.005f, 5f),
                new Vector3(0.03f, 0.003f, 0.22f),
                MakeMat(new Color(0.65f, 0.12f, 0.04f), 0.5f));

        // Жёлоба
        Material gutterMat = MakeMat(new Color(0.28f, 0.24f, 0.20f), 0.35f);
        MakeBox("Gutter_L", new Vector3(-(laneHW + 0.10f), -0.025f, laneLen * 0.5f),
            new Vector3(0.18f, 0.03f, laneLen), gutterMat);
        MakeBox("Gutter_R", new Vector3( (laneHW + 0.10f), -0.025f, laneLen * 0.5f),
            new Vector3(0.18f, 0.03f, laneLen), gutterMat);

        // Бортики
        Material wallMat = MakeMat(new Color(0.15f, 0.13f, 0.11f), 0.1f);
        MakeBox("Wall_L", new Vector3(-(laneHW + 0.22f), 0.10f, laneLen * 0.5f),
            new Vector3(0.07f, 0.22f, laneLen), wallMat);
        MakeBox("Wall_R", new Vector3( (laneHW + 0.22f), 0.10f, laneLen * 0.5f),
            new Vector3(0.07f, 0.22f, laneLen), wallMat);

        // Кегли — треугольник 4 ряда
        float baseZ = 13f;
        Vector3[] pinPos = {
            new Vector3( 0f,         0.55f, baseZ),
            new Vector3(-pinSp*0.5f, 0.55f, baseZ + rowStep),
            new Vector3( pinSp*0.5f, 0.55f, baseZ + rowStep),
            new Vector3(-pinSp,      0.55f, baseZ + rowStep * 2f),
            new Vector3( 0f,         0.55f, baseZ + rowStep * 2f),
            new Vector3( pinSp,      0.55f, baseZ + rowStep * 2f),
            new Vector3(-pinSp*1.5f, 0.55f, baseZ + rowStep * 3f),
            new Vector3(-pinSp*0.5f, 0.55f, baseZ + rowStep * 3f),
            new Vector3( pinSp*0.5f, 0.55f, baseZ + rowStep * 3f),
            new Vector3( pinSp*1.5f, 0.55f, baseZ + rowStep * 3f),
        };

        Material pinMat    = MakeMat(new Color(0.96f, 0.96f, 0.96f), 0.65f);
        Material stripeMat = MakeMat(new Color(0.72f, 0.07f, 0.05f), 0.45f);
        Material spotMat   = MakeMat(new Color(0.80f, 0.65f, 0.38f), 0.90f);

        for (int i = 0; i < pinPos.Length; i++)
        {
            GameObject spot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spot.name = "Spot_" + i;
            spot.transform.position   = new Vector3(pinPos[i].x, 0.003f, pinPos[i].z);
            spot.transform.localScale = new Vector3(0.14f, 0.001f, 0.14f);
            Apply(spot, spotMat);

            GameObject pin = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            pin.name = "Pin_" + i;
            pin.transform.position   = pinPos[i];
            pin.transform.localScale = new Vector3(0.28f, 0.55f, 0.28f);
            Apply(pin, pinMat);
            Rigidbody pinRb = pin.AddComponent<Rigidbody>();
            pinRb.mass = 1f;

            GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stripe.name = "Stripe_" + i;
            stripe.transform.SetParent(pin.transform);
            stripe.transform.localPosition = Vector3.zero;
            stripe.transform.localScale    = new Vector3(1.04f, 0.07f, 1.04f);
            Apply(stripe, stripeMat);
            Object.DestroyImmediate(stripe.GetComponent<CapsuleCollider>());
        }

        // Шар
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "BowlingBall";
        ball.transform.position   = new Vector3(0f, 0.30f, 0.5f);
        ball.transform.localScale = Vector3.one * 0.58f;
        Apply(ball, MakeMat(new Color(0.04f, 0.04f, 0.18f), 0.97f, 0.1f));
        Rigidbody ballRb = ball.AddComponent<Rigidbody>();
        ballRb.mass = 6f;
        ball.AddComponent<InitialVelocity>().velocity = new Vector3(0f, 0f, 8f);

        Camera.main.transform.position = new Vector3(0f, 1.6f, -2f);
        Camera.main.transform.LookAt(new Vector3(0f, 0.5f, 10f));

        SaveScene("Task1_Bowling");
        Debug.Log("Задание 1 — готово! Нажми Play.");
    }

    static void SetupBowlingLighting()
    {
        Light dir = Object.FindAnyObjectByType<Light>();
        if (dir != null)
        {
            dir.color     = new Color(1f, 0.92f, 0.78f);
            dir.intensity = 0.6f;
            dir.transform.rotation = Quaternion.Euler(55f, -20f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.08f, 0.07f, 0.10f);

        float[] lampZ = { 3f, 7f, 11f };
        foreach (float z in lampZ)
        {
            GameObject lo = new GameObject("LaneLight_" + z);
            lo.transform.position = new Vector3(0f, 6f, z);
            Light l = lo.AddComponent<Light>();
            l.type      = LightType.Point;
            l.color     = new Color(1f, 0.97f, 0.88f);
            l.intensity = 4f;
            l.range     = 10f;
        }
    }

    // ══════════════════════════════════════════════════════════
    //  ЗАДАНИЕ 2 — Башня из кубиков (космос)
    // ══════════════════════════════════════════════════════════
    [MenuItem("PhysicsLab/Задание 2 — Башня из кубиков", false, 2)]
    static void SetupTower()
    {
        NewScene();
        SetupSpaceLighting();

        MakeBox("Platform", new Vector3(0f, -0.06f, 0f), new Vector3(22f, 0.12f, 22f),
            MakeMat(new Color(0.06f, 0.06f, 0.10f), 0.6f, 0.4f));

        Material gridMat = MakeMat(new Color(0.05f, 0.30f, 0.50f), 0.9f, 0.5f);
        for (int g = -4; g <= 4; g++)
        {
            MakeBox("GridX_" + g, new Vector3(g * 2f, -0.005f, 0f),    new Vector3(0.03f, 0.01f, 22f), gridMat);
            MakeBox("GridZ_" + g, new Vector3(0f,     -0.005f, g * 2f), new Vector3(22f,  0.01f, 0.03f), gridMat);
        }

        Vector3[] scales = {
            new Vector3(2.0f, 0.30f, 2.0f),
            new Vector3(1.7f, 0.45f, 1.7f),
            new Vector3(1.4f, 0.60f, 1.4f),
            new Vector3(1.1f, 0.55f, 1.1f),
            new Vector3(0.8f, 0.80f, 0.8f),
            new Vector3(0.6f, 1.00f, 0.6f),
            new Vector3(0.4f, 0.45f, 0.4f),
        };
        Color[] neonColors = {
            new Color(0.0f, 0.8f, 1.0f),
            new Color(0.6f, 0.0f, 1.0f),
            new Color(0.0f, 1.0f, 0.5f),
            new Color(1.0f, 0.4f, 0.0f),
            new Color(1.0f, 0.0f, 0.5f),
            new Color(0.2f, 0.5f, 1.0f),
            new Color(1.0f, 0.9f, 0.0f),
        };

        float y = 0f;
        for (int i = 0; i < scales.Length; i++)
        {
            float halfH = scales[i].y * 0.5f;
            float nudge = (i % 2 == 0) ? 0f : 0.05f;

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "TowerCube_" + i;
            cube.transform.position   = new Vector3(nudge, y + halfH, 0f);
            cube.transform.localScale = scales[i];

            Material m = MakeMat(neonColors[i] * 0.25f, 0.85f, 0.3f);
            MakeEmissive(m, neonColors[i], 1.5f);
            Apply(cube, m);

            float mass = scales[i].x * scales[i].y * scales[i].z * 2f;
            AddRB(cube, mass);
            y += scales[i].y;
        }

        // Метеорит
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Meteor";
        ball.transform.position   = new Vector3(-12f, 2.0f, 0f);
        ball.transform.localScale = Vector3.one * 1.4f;
        Material meteorMat = MakeMat(new Color(0.15f, 0.06f, 0.02f), 0.4f, 0.2f);
        MakeEmissive(meteorMat, new Color(1.0f, 0.35f, 0.0f), 2.0f);
        Apply(ball, meteorMat);
        AddRB(ball, 35f);
        ball.AddComponent<InitialVelocity>().velocity = new Vector3(14f, 0f, 0f);

        Camera.main.transform.position = new Vector3(-12f, 7f, -8f);
        Camera.main.transform.LookAt(new Vector3(0f, 2f, 0f));
        Camera.main.backgroundColor = new Color(0.01f, 0.01f, 0.04f);
        Camera.main.clearFlags      = CameraClearFlags.SolidColor;

        SaveScene("Task2_Tower");
        Debug.Log("Задание 2 (космос) — нажми Play!");
    }

    static void SetupSpaceLighting()
    {
        Light dir = Object.FindAnyObjectByType<Light>();
        if (dir != null)
        {
            dir.color     = new Color(0.5f, 0.6f, 1.0f);
            dir.intensity = 0.3f;
            dir.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.02f, 0.02f, 0.05f);
        AddPointLight("Light_Blue",   new Vector3(-5f, 8f,  3f), new Color(0.2f, 0.5f, 1.0f), 5f, 20f);
        AddPointLight("Light_Purple", new Vector3( 5f, 8f, -3f), new Color(0.7f, 0.1f, 1.0f), 4f, 18f);
        AddPointLight("Light_Orange", new Vector3( 0f, 5f,  8f), new Color(1.0f, 0.4f, 0.1f), 3f, 15f);
    }

    // ══════════════════════════════════════════════════════════
    //  ЗАДАНИЕ 3 — Пушка + Оловянный солдатик
    // ══════════════════════════════════════════════════════════
    [MenuItem("PhysicsLab/Задание 3 — Пушка", false, 3)]
    static void SetupCannon()
    {
        NewScene();

        Light dir = Object.FindAnyObjectByType<Light>();
        if (dir != null)
        {
            dir.color     = new Color(1f, 0.92f, 0.75f);
            dir.intensity = 1.1f;
            dir.transform.rotation = Quaternion.Euler(45f, -15f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.28f, 0.24f, 0.18f);
        AddPointLight("OverLight", new Vector3(0f, 6f, 0f),
            new Color(1f, 0.95f, 0.80f), 3f, 20f);

        // Стол
        MakeBox("Table", new Vector3(0f, -0.30f, 0f),
            new Vector3(14f, 0.60f, 14f),
            MakeMat(new Color(0.28f, 0.17f, 0.08f), 0.35f));

        // Шахматная доска
        const float sq = 0.85f;
        const int   SZ = 8;
        Material wMat = MakeMat(new Color(0.93f, 0.88f, 0.74f), 0.55f);
        Material bMat = MakeMat(new Color(0.18f, 0.13f, 0.10f), 0.40f);
        Material fMat = MakeMat(new Color(0.35f, 0.21f, 0.08f), 0.30f);

        for (int row = 0; row < SZ; row++)
        for (int col = 0; col < SZ; col++)
        {
            bool white = (row + col) % 2 == 0;
            float bx   = (col - (SZ - 1) * 0.5f) * sq;
            float bz   = (row - (SZ - 1) * 0.5f) * sq;
            MakeBox("Sq", new Vector3(bx, 0f, bz),
                new Vector3(sq * 0.985f, 0.10f, sq * 0.985f),
                white ? wMat : bMat);
        }
        float bw = SZ * sq;
        float fo = bw * 0.5f + 0.28f;
        MakeBox("Fr_N", new Vector3(0f, 0f,  fo), new Vector3(bw + 0.56f, 0.10f, 0.50f), fMat);
        MakeBox("Fr_S", new Vector3(0f, 0f, -fo), new Vector3(bw + 0.56f, 0.10f, 0.50f), fMat);
        MakeBox("Fr_E", new Vector3( fo, 0f, 0f), new Vector3(0.50f, 0.10f, bw + 0.56f), fMat);
        MakeBox("Fr_W", new Vector3(-fo, 0f, 0f), new Vector3(0.50f, 0.10f, bw + 0.56f), fMat);

        // Оловянный солдатик
        BuildTinSoldier(new Vector3(0f, 0.05f, 1.7f));

        // Пушка
        float czBase = -bw * 0.5f - 1.8f;
        BuildCannon(new Vector3(0f, 0f, czBase));

        // Снаряд
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Cannonball";
        ball.transform.position   = new Vector3(0f, 0.62f, czBase + 1.35f);
        ball.transform.localScale = Vector3.one * 0.22f;
        Apply(ball, MakeMat(new Color(0.13f, 0.12f, 0.12f), 0.65f, 0.55f));
        AddRB(ball, 3f);
        Launcher lnc = ball.AddComponent<Launcher>();
        lnc.forcePower = 160f;

        Camera.main.transform.position = new Vector3(-5f, 3.5f, -3f);
        Camera.main.transform.LookAt(new Vector3(0f, 0.7f, 1f));

        SaveScene("Task3_Cannon");
        Debug.Log("Задание 3 (пушка + солдатик) — нажми Play!");
    }

    static void BuildTinSoldier(Vector3 worldPos)
    {
        GameObject root = new GameObject("TinSoldier");
        root.transform.position = worldPos;

        Material tin   = MakeMat(new Color(0.62f, 0.68f, 0.64f), 0.82f, 0.65f);
        Material red   = MakeMat(new Color(0.72f, 0.09f, 0.07f), 0.45f);
        Material black = MakeMat(new Color(0.08f, 0.08f, 0.09f), 0.50f);
        Material skin  = MakeMat(new Color(0.82f, 0.64f, 0.50f), 0.25f);

        SpawnChild(root, PrimitiveType.Cylinder, "Leg_L",
            new Vector3(-0.07f, 0.18f, 0f), new Vector3(0.10f, 0.18f, 0.10f), Quaternion.identity, tin);
        SpawnChild(root, PrimitiveType.Cylinder, "Leg_R",
            new Vector3( 0.07f, 0.18f, 0f), new Vector3(0.10f, 0.18f, 0.10f), Quaternion.identity, tin);
        SpawnChild(root, PrimitiveType.Capsule,  "Body",
            new Vector3(0f, 0.62f, 0f), new Vector3(0.26f, 0.30f, 0.20f), Quaternion.identity, red);
        SpawnChild(root, PrimitiveType.Cylinder, "Arm_L",
            new Vector3(-0.20f, 0.66f, 0f), new Vector3(0.08f, 0.17f, 0.08f),
            Quaternion.Euler(0f, 0f, 28f), tin);
        SpawnChild(root, PrimitiveType.Cylinder, "Arm_R",
            new Vector3( 0.20f, 0.66f, 0f), new Vector3(0.08f, 0.17f, 0.08f),
            Quaternion.Euler(0f, 0f, -28f), tin);
        SpawnChild(root, PrimitiveType.Sphere,   "Head",
            new Vector3(0f, 1.04f, 0f), new Vector3(0.19f, 0.19f, 0.17f), Quaternion.identity, skin);
        SpawnChild(root, PrimitiveType.Cylinder, "HatBrim",
            new Vector3(0f, 1.15f, 0f), new Vector3(0.24f, 0.035f, 0.24f), Quaternion.identity, black);
        SpawnChild(root, PrimitiveType.Cylinder, "Hat",
            new Vector3(0f, 1.40f, 0f), new Vector3(0.16f, 0.26f, 0.16f), Quaternion.identity, black);
        SpawnChild(root, PrimitiveType.Cylinder, "Rifle",
            new Vector3(0.16f, 0.70f, 0.10f), new Vector3(0.025f, 0.46f, 0.025f),
            Quaternion.Euler(8f, 0f, -6f), tin);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.mass = 0.8f;
    }

    static void BuildCannon(Vector3 pos)
    {
        Material wood = MakeMat(new Color(0.32f, 0.19f, 0.08f), 0.30f);
        Material iron = MakeMat(new Color(0.18f, 0.18f, 0.20f), 0.65f, 0.45f);

        MakeBox("Carriage", pos + new Vector3(0f, 0.18f, 0f),
            new Vector3(0.44f, 0.34f, 1.15f), wood);
        BuildCannonWheel("Wheel_L", pos + new Vector3(-0.30f, 0.28f, 0f), iron);
        BuildCannonWheel("Wheel_R", pos + new Vector3( 0.30f, 0.28f, 0f), iron);

        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrel.name = "Barrel";
        barrel.transform.position   = pos + new Vector3(0f, 0.50f, 0.42f);
        barrel.transform.rotation   = Quaternion.Euler(87f, 0f, 0f);
        barrel.transform.localScale = new Vector3(0.16f, 0.68f, 0.16f);
        Apply(barrel, iron);
    }

    static void BuildCannonWheel(string name, Vector3 pos, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.position   = pos;
        go.transform.rotation   = Quaternion.Euler(0f, 0f, 90f);
        go.transform.localScale = new Vector3(0.10f, 0.28f, 0.28f);
        Apply(go, mat);
    }

    static void SpawnChild(GameObject parent, PrimitiveType type, string name,
        Vector3 lPos, Vector3 lScale, Quaternion lRot, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = lPos;
        go.transform.localScale    = lScale;
        go.transform.localRotation = lRot;
        Apply(go, mat);
    }

    // ══════════════════════════════════════════════════════════
    //  ЗАДАНИЕ 4 — Бильярдные шары на дубовом паркете
    //  Тест А: MeshCollider (convex) — выше нагрузка CPU
    //  Тест Б: SphereCollider (compound) — оптимальная нагрузка
    // ══════════════════════════════════════════════════════════
    [MenuItem("PhysicsLab/Задание 4 — Mesh Collider (тест А)", false, 4)]
    static void SetupMeshTest() => SetupBilliardScene(true);

    [MenuItem("PhysicsLab/Задание 4 — Compound Collider (тест Б)", false, 5)]
    static void SetupCompoundTest() => SetupBilliardScene(false);

    static readonly Color[] BallColors = new Color[]
    {
        new Color(0.98f, 0.82f, 0.08f),  // 1  — жёлтый
        new Color(0.10f, 0.28f, 0.72f),  // 2  — синий
        new Color(0.82f, 0.10f, 0.10f),  // 3  — красный
        new Color(0.44f, 0.06f, 0.52f),  // 4  — фиолетовый
        new Color(0.98f, 0.42f, 0.04f),  // 5  — оранжевый
        new Color(0.04f, 0.44f, 0.10f),  // 6  — зелёный
        new Color(0.50f, 0.06f, 0.10f),  // 7  — бордовый
        new Color(0.06f, 0.06f, 0.06f),  // 8  — чёрный
        new Color(0.99f, 0.92f, 0.45f),  // 9  — жёлтый (полоса)
        new Color(0.55f, 0.68f, 0.98f),  // 10 — голубой (полоса)
        new Color(0.95f, 0.52f, 0.52f),  // 11 — розовый (полоса)
        new Color(0.78f, 0.52f, 0.90f),  // 12 — сиреневый (полоса)
        new Color(0.99f, 0.74f, 0.44f),  // 13 — персиковый (полоса)
        new Color(0.44f, 0.80f, 0.50f),  // 14 — светло-зелёный (полоса)
        new Color(0.80f, 0.40f, 0.44f),  // 15 — розово-бордовый (полоса)
    };

    static void SetupBilliardScene(bool useMesh)
    {
        NewScene();
        SetupBilliardLighting();

        // Дубовый паркет
        const float floorW    = 14f;
        const float floorD    = 14f;
        const float plankW    = 0.55f;
        const int   plankCount = 26;

        Material oakDark  = MakeMat(new Color(0.52f, 0.30f, 0.08f), 0.90f);
        Material oakLight = MakeMat(new Color(0.74f, 0.50f, 0.20f), 0.88f);
        Material oakMid   = MakeMat(new Color(0.63f, 0.40f, 0.14f), 0.89f);

        GameObject floorBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floorBase.name = "ParquetBase";
        floorBase.transform.position   = new Vector3(0f, -0.04f, 0f);
        floorBase.transform.localScale = new Vector3(floorW + 0.1f, 0.06f, floorD + 0.1f);
        Apply(floorBase, oakDark);

        float startX = -floorW * 0.5f + plankW * 0.5f;
        for (int col = 0; col < plankCount; col++)
        {
            float px = startX + col * plankW;
            if (Mathf.Abs(px) > floorW * 0.5f + 0.1f) continue;

            bool evenSection = (col / 4) % 2 == 0;
            Material plankMat = (col % 3 == 0) ? oakDark : (col % 3 == 1 ? oakMid : oakLight);

            for (int seg = 0; seg < 3; seg++)
            {
                float pz = -floorD * 0.5f + (seg + 0.5f) * (floorD / 3f);
                Material segMat = evenSection
                    ? ((seg % 2 == 0) ? plankMat : oakMid)
                    : ((seg % 2 == 0) ? oakLight  : plankMat);

                GameObject plank = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plank.name = (evenSection ? "Plank_" : "PlankH_") + col + "_" + seg;
                plank.transform.position   = new Vector3(px, 0.001f, pz);
                plank.transform.localScale = new Vector3(plankW - 0.02f, 0.015f, floorD / 3f - 0.02f);
                if (!evenSection)
                    plank.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                Apply(plank, segMat);
            }
        }

        // Плинтус
        Material baseboard = MakeMat(new Color(0.35f, 0.20f, 0.05f), 0.60f);
        float bH = 0.12f, bT = 0.06f;
        float hw = floorW * 0.5f, hd = floorD * 0.5f;
        MakeBox("Baseboard_N", new Vector3(0f,             bH*0.5f,  hd + bT*0.5f), new Vector3(floorW + bT*2f, bH, bT), baseboard);
        MakeBox("Baseboard_S", new Vector3(0f,             bH*0.5f, -hd - bT*0.5f), new Vector3(floorW + bT*2f, bH, bT), baseboard);
        MakeBox("Baseboard_E", new Vector3( hw + bT*0.5f,  bH*0.5f, 0f),            new Vector3(bT, bH, floorD),         baseboard);
        MakeBox("Baseboard_W", new Vector3(-hw - bT*0.5f,  bH*0.5f, 0f),            new Vector3(bT, bH, floorD),         baseboard);

        // Бильярдные шары (треугольник 5-4-3-2-1)
        const float ballR = 0.28f;
        const float ballD = ballR * 2f;

        var triPos = new System.Collections.Generic.List<Vector2>();
        for (int row = 0; row < 5; row++)
        {
            float zOff = row * ballD * 0.87f;
            for (int col = 0; col <= row; col++)
            {
                float xOff = (col - row * 0.5f) * ballD;
                triPos.Add(new Vector2(xOff, zOff));
            }
        }

        int[] order = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

        for (int i = 0; i < 15; i++)
        {
            Vector2 tp    = triPos[i];
            float dropH   = 4f + i * 1.2f + Random.Range(0f, 0.8f);

            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = string.Format("Ball_{0:D2}", order[i] + 1);
            ball.transform.position   = new Vector3(tp.x, dropH, tp.y - 1f);
            ball.transform.localScale = Vector3.one * (ballR * 2f);
            Apply(ball, MakeMat(BallColors[order[i]], 0.96f, 0.04f));

            if (useMesh)
            {
                // MeshCollider(convex) — GJK+EPA алгоритм, дороже чем аналитика сферы
                SphereCollider sc = ball.GetComponent<SphereCollider>();
                Object.DestroyImmediate(sc);
                MeshCollider mc = ball.AddComponent<MeshCollider>();
                mc.sharedMesh   = ball.GetComponent<MeshFilter>().sharedMesh;
                mc.convex       = true;
            }
            // Sphere: встроенный SphereCollider — аналитическое решение, минимальная нагрузка

            Rigidbody rb    = ball.AddComponent<Rigidbody>();
            rb.mass         = 0.17f;
            rb.linearDamping  = 0.05f;   // Unity 6+ (замена устаревшего drag)
            rb.angularDamping = 0.03f;   // Unity 6+ (замена устаревшего angularDrag)

            PhysicsMaterial pm = new PhysicsMaterial("Ball");  // Unity 6+ (PhysicMaterial → PhysicsMaterial)
            pm.bounciness      = 0.62f;
            pm.dynamicFriction = 0.18f;
            pm.staticFriction  = 0.22f;
            ball.GetComponent<Collider>().material = pm;
        }

        Camera.main.transform.position = new Vector3(0f, 9f, -11f);
        Camera.main.transform.LookAt(new Vector3(0f, 0f, 1.5f));
        Camera.main.backgroundColor = new Color(0.10f, 0.07f, 0.04f);
        Camera.main.clearFlags      = CameraClearFlags.SolidColor;

        string sceneName = useMesh ? "Task4_BilliardMesh" : "Task4_BilliardCompound";
        SaveScene(sceneName);
        Debug.Log(string.Format("Задание 4 [{0}] — бильярдные шары на паркете. Нажми Play!",
            useMesh ? "Mesh Collider" : "Sphere Collider"));
    }

    static void SetupBilliardLighting()
    {
        Light sun = Object.FindAnyObjectByType<Light>();
        if (sun != null)
        {
            sun.type      = LightType.Directional;
            sun.color     = new Color(1.0f, 0.92f, 0.74f);
            sun.intensity = 1.4f;
            sun.transform.rotation = Quaternion.Euler(52f, -30f, 0f);
            sun.shadows   = LightShadows.Soft;
        }

        GameObject spotGO = new GameObject("OverheadLight");
        Light spot = spotGO.AddComponent<Light>();
        spot.type      = LightType.Point;
        spot.color     = new Color(1.0f, 0.95f, 0.82f);
        spot.intensity = 3.5f;
        spot.range     = 18f;
        spotGO.transform.position = new Vector3(0f, 10f, 1f);

        RenderSettings.ambientMode  = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.22f, 0.16f, 0.10f);
    }

    // ══════════════════════════════════════════════════════════
    //  Сохранение сцен
    // ══════════════════════════════════════════════════════════
    [MenuItem("PhysicsLab/── Сохранить текущую сцену ──", false, 20)]
    static void SaveCurrent()
    {
        var scene = SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path))
            EditorSceneManager.SaveOpenScenes();
        else
        {
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Сцена сохранена: " + scene.path);
        }
    }

    [MenuItem("PhysicsLab/── Сохранить ВСЕ сцены заданий ──", false, 21)]
    static void SaveAllTasks()
    {
        string[] names = {
            "Task1_Bowling", "Task2_Tower", "Task3_Cannon",
            "Task4_BilliardMesh", "Task4_BilliardCompound"
        };
        int saved = 0;
        foreach (string n in names)
        {
            string path = "Assets/Scenes/" + n + ".unity";
            if (!System.IO.File.Exists(path)) continue;
            var s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            EditorSceneManager.SaveScene(s, path);
            saved++;
            Debug.Log("Сохранено: " + path);
        }
        if (System.IO.File.Exists("Assets/Scenes/Task1_Bowling.unity"))
            EditorSceneManager.OpenScene("Assets/Scenes/Task1_Bowling.unity");
        EditorUtility.DisplayDialog("PhysicsLab", "Сохранено сцен: " + saved + " из " + names.Length, "OK");
    }

    // ══════════════════════════════════════════════════════════
    //  Блокировка во время Play
    // ══════════════════════════════════════════════════════════
    [MenuItem("PhysicsLab/Задание 1 — Мини-боулинг",              true)] static bool Val1() => !Application.isPlaying;
    [MenuItem("PhysicsLab/Задание 2 — Башня из кубиков",          true)] static bool Val2() => !Application.isPlaying;
    [MenuItem("PhysicsLab/Задание 3 — Пушка",                     true)] static bool Val3() => !Application.isPlaying;
    [MenuItem("PhysicsLab/Задание 4 — Mesh Collider (тест А)",    true)] static bool Val4() => !Application.isPlaying;
    [MenuItem("PhysicsLab/Задание 4 — Compound Collider (тест Б)",true)] static bool Val5() => !Application.isPlaying;
    [MenuItem("PhysicsLab/── Сохранить текущую сцену ──",          true)] static bool ValS1() => !Application.isPlaying;
    [MenuItem("PhysicsLab/── Сохранить ВСЕ сцены заданий ──",      true)] static bool ValS2() => !Application.isPlaying;

    // ══════════════════════════════════════════════════════════
    //  Вспомогательные методы
    // ══════════════════════════════════════════════════════════
    static void NewScene() =>
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

    static void SaveScene(string name)
    {
        const string dir = "Assets/Scenes";
        if (!System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), dir + "/" + name + ".unity");
    }

    static Rigidbody AddRB(GameObject go, float mass)
    {
        Rigidbody rb = go.GetComponent<Rigidbody>() ?? go.AddComponent<Rigidbody>();
        rb.mass = mass;
        return rb;
    }

    static void MakeBox(string name, Vector3 pos, Vector3 scale, Material mat = null)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position   = pos;
        go.transform.localScale = scale;
        if (mat != null) Apply(go, mat);
    }

    static Material MakeMat(Color color, float smoothness = 0.5f, float metallic = 0f)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader == null) return null;
        Material mat = new Material(shader);
        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic",   metallic);
        }
        else
        {
            mat.color = color;
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic",   metallic);
        }
        return mat;
    }

    static void Apply(GameObject go, Material mat)
    {
        if (mat == null) return;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    static void MakeEmissive(Material mat, Color color, float intensity)
    {
        if (mat == null) return;
        mat.EnableKeyword("_EMISSION");
        if (mat.HasProperty("_EmissionColor"))
            mat.SetColor("_EmissionColor", color * intensity);
    }

    static void AddPointLight(string name, Vector3 pos, Color color, float intensity, float range)
    {
        GameObject lo = new GameObject(name);
        lo.transform.position = pos;
        Light l = lo.AddComponent<Light>();
        l.type      = LightType.Point;
        l.color     = color;
        l.intensity = intensity;
        l.range     = range;
    }
}
