using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorBetVisuals : MonoBehaviour
{
    [SerializeField] private ColorBetGame game;
    [SerializeField] private Vector3 worldOffset = Vector3.zero;
    [SerializeField] private float visualScale = 0.62f;

    private Transform visualRoot;
    private Transform wheelRoot;
    private Transform shakeRoot;
    private SpriteRenderer[] wedges;
    private SpriteRenderer[] wedgeGlows;
    private SpriteRenderer wheelRing;
    private SpriteRenderer wheelHub;
    private SpriteRenderer pointer;

    private SpriteRenderer[] resultOrbs;
    private SpriteRenderer[] resultFrames;
    private SpriteRenderer[] resultGlows;

    private ParticleSystem ambientParticles;
    private ParticleSystem winBurst;
    private ParticleSystem jackpotBurst;

    private Sprite circleSprite;
    private Sprite softCircleSprite;
    private Sprite wedgeSprite;

    private bool isSpinningWheel;
    private float wheelSpinSpeed;
    private int selectedIndex = -1;

    private void Awake()
    {
        circleSprite = CreateCircleSprite(64);
        softCircleSprite = CreateCircleSprite(64, softEdge: true);
        wedgeSprite = CreateWedgeSprite(64);
        BuildVisuals();
    }

    private void Start()
    {
        if (game == null)
            game = GetComponent<ColorBetGame>();

        if (game != null)
            RefreshWedgeColors();
    }

    private void Update()
    {
        if (isSpinningWheel)
            wheelRoot.Rotate(0f, 0f, -wheelSpinSpeed * Time.deltaTime);

        AnimateResultGlows();
    }

    public void ApplyShake(Vector2 offset)
    {
        if (shakeRoot != null)
            shakeRoot.localPosition = new Vector3(offset.x * 0.02f, offset.y * 0.02f, 0f);
    }

    public void SetSelectedColor(int colorIndex)
    {
        selectedIndex = colorIndex;
        UpdateWedgeHighlights();
    }

    public void ResetResults()
    {
        for (int i = 0; i < resultOrbs.Length; i++)
        {
            resultOrbs[i].color = new Color(0.2f, 0.2f, 0.25f, 0.9f);
            resultOrbs[i].transform.localScale = Vector3.one * 0.55f;
            resultGlows[i].color = new Color(1f, 1f, 1f, 0f);
        }
    }

    public void BeginSpin(float duration)
    {
        isSpinningWheel = true;
        wheelSpinSpeed = 720f;
        StartCoroutine(SpinWheelRoutine(duration));
        ResetResults();
    }

    public void FlickerResultSlot(int slot, int colorIndex)
    {
        if (slot < 0 || slot >= resultOrbs.Length || game == null)
            return;

        ColorBetGame.ColorOption option = game.GetColorOption(colorIndex);
        resultOrbs[slot].color = Color.Lerp(option.displayColor, Color.white, 0.35f);
        resultOrbs[slot].transform.localScale = Vector3.one * 0.5f;
    }

    public void RevealResultSlot(int slot, int colorIndex, bool isMatch)
    {
        if (slot < 0 || slot >= resultOrbs.Length || game == null)
            return;

        ColorBetGame.ColorOption option = game.GetColorOption(colorIndex);
        resultOrbs[slot].color = option.displayColor;
        resultOrbs[slot].transform.localScale = Vector3.one * 0.7f;

        if (isMatch)
        {
            resultGlows[slot].color = new Color(option.displayColor.r, option.displayColor.g, option.displayColor.b, 0.85f);
            StartCoroutine(PunchScale(resultOrbs[slot].transform, 0.7f, 0.95f, 0.2f));
        }
    }

    public void PlayResultEffect(int matchCount, int pickedColorIndex)
    {
        isSpinningWheel = false;
        wheelSpinSpeed = 0f;

        if (matchCount <= 0 || game == null)
            return;

        Color color = game.GetColorOption(pickedColorIndex).displayColor;

        if (matchCount >= 3)
        {
            EmitBurst(jackpotBurst, 80, color);
            EmitBurst(winBurst, 40, color);
        }
        else if (matchCount >= 2)
            EmitBurst(winBurst, 50, color);
        else
            EmitBurst(winBurst, 25, color);
    }

    private IEnumerator SpinWheelRoutine(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            wheelSpinSpeed = Mathf.Lerp(900f, 180f, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        wheelSpinSpeed = 60f;
    }

    private void AnimateResultGlows()
    {
        for (int i = 0; i < resultGlows.Length; i++)
        {
            if (resultGlows[i].color.a > 0.01f)
            {
                float pulse = 0.55f + Mathf.Sin(Time.time * 10f + i) * 0.25f;
                Color c = resultGlows[i].color;
                c.a = pulse;
                resultGlows[i].color = c;
            }
        }
    }

    private void UpdateWedgeHighlights()
    {
        if (wedgeGlows == null)
            return;

        for (int i = 0; i < wedgeGlows.Length; i++)
        {
            bool selected = i == selectedIndex;
            wedgeGlows[i].color = selected
                ? new Color(1f, 1f, 1f, 0.55f)
                : new Color(1f, 1f, 1f, 0f);
            wedges[i].transform.localScale = selected
                ? new Vector3(0.95f, 2.05f, 1f)
                : new Vector3(0.85f, 1.8f, 1f);
        }
    }

    private void RefreshWedgeColors()
    {
        if (game == null || wedges == null)
            return;

        for (int i = 0; i < wedges.Length; i++)
        {
            if (i < game.ColorCount)
                wedges[i].color = game.GetColorOption(i).displayColor;
        }
    }

    private void BuildVisuals()
    {
        visualRoot = new GameObject("VisualRoot").transform;
        visualRoot.SetParent(transform, false);
        visualRoot.localPosition = worldOffset;
        visualRoot.localScale = Vector3.one * visualScale;

        shakeRoot = new GameObject("ShakeRoot").transform;
        shakeRoot.SetParent(visualRoot, false);

        SetupCamera();
        BuildBackground();
        BuildTable();
        BuildWheel();
        BuildResultTray();
        BuildShopkeeper();
        BuildParticles();
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam != null)
            cam.backgroundColor = new Color(0.1f, 0.07f, 0.16f);
    }

    private void BuildBackground()
    {
        CreateSpriteObject("Backdrop", shakeRoot, softCircleSprite, new Vector3(0f, 0f, 0f),
            new Vector3(5.5f, 4.8f, 1f), new Color(0.1f, 0.07f, 0.14f, 0.92f), -20);

        CreateSpriteObject("FrameGlow", shakeRoot, softCircleSprite, new Vector3(0f, 0f, 0f),
            new Vector3(3.8f, 3.2f, 1f), new Color(0.55f, 0.35f, 0.9f, 0.12f), -19);
    }

    private void BuildTable()
    {
        CreateSpriteObject("Table", shakeRoot, circleSprite, new Vector3(0f, -2.1f, 0f),
            new Vector3(4.6f, 1.2f, 1f), new Color(0.28f, 0.18f, 0.12f, 1f), -5);

        CreateSpriteObject("TableTop", shakeRoot, circleSprite, new Vector3(0f, -1.75f, 0f),
            new Vector3(3.8f, 0.35f, 1f), new Color(0.42f, 0.28f, 0.18f, 1f), -4);
    }

    private void BuildWheel()
    {
        wheelRoot = new GameObject("WheelRoot").transform;
        wheelRoot.SetParent(shakeRoot, false);
        wheelRoot.localPosition = new Vector3(0f, -0.15f, 0f);

        wheelRing = CreateSpriteObject("WheelRing", wheelRoot, circleSprite, Vector3.zero,
            new Vector3(3.4f, 3.4f, 1f), new Color(0.12f, 0.1f, 0.16f, 1f)).GetComponent<SpriteRenderer>();
        wheelRing.sortingOrder = 0;

        int wedgeCount = 6;
        wedges = new SpriteRenderer[wedgeCount];
        wedgeGlows = new SpriteRenderer[wedgeCount];

        for (int i = 0; i < wedgeCount; i++)
        {
            float angleDeg = i * (360f / wedgeCount);
            float angleRad = angleDeg * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0f) * 0.75f;

            var wedge = CreateSpriteObject($"Wedge_{i}", wheelRoot, wedgeSprite, pos,
                new Vector3(0.85f, 1.8f, 1f), Color.white);
            wedge.transform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
            wedge.GetComponent<SpriteRenderer>().sortingOrder = 1;
            wedges[i] = wedge.GetComponent<SpriteRenderer>();

            var glow = CreateSpriteObject($"WedgeGlow_{i}", wheelRoot, wedgeSprite, pos,
                new Vector3(0.95f, 2.05f, 1f), new Color(1f, 1f, 1f, 0f));
            glow.transform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
            glow.GetComponent<SpriteRenderer>().sortingOrder = 2;
            wedgeGlows[i] = glow.GetComponent<SpriteRenderer>();
        }

        wheelHub = CreateSpriteObject("Hub", wheelRoot, circleSprite, Vector3.zero,
            new Vector3(0.9f, 0.9f, 1f), new Color(0.85f, 0.7f, 0.25f, 1f)).GetComponent<SpriteRenderer>();
        wheelHub.sortingOrder = 3;

        pointer = CreateSpriteObject("Pointer", shakeRoot, wedgeSprite, new Vector3(0f, 1.55f, 0f),
            new Vector3(0.35f, 0.7f, 1f), new Color(1f, 0.95f, 0.8f, 1f)).GetComponent<SpriteRenderer>();
        pointer.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
        pointer.sortingOrder = 10;
    }

    private void BuildResultTray()
    {
        var tray = CreateSpriteObject("ResultTray", shakeRoot, circleSprite, new Vector3(0f, 2.35f, 0f),
            new Vector3(4.2f, 0.55f, 1f), new Color(0.18f, 0.14f, 0.24f, 0.9f));
        tray.GetComponent<SpriteRenderer>().sortingOrder = 4;

        resultOrbs = new SpriteRenderer[3];
        resultFrames = new SpriteRenderer[3];
        resultGlows = new SpriteRenderer[3];

        float[] xPositions = { -1.1f, 0f, 1.1f };
        for (int i = 0; i < 3; i++)
        {
            var frame = CreateSpriteObject($"ResultFrame_{i}", shakeRoot, circleSprite,
                new Vector3(xPositions[i], 2.35f, 0f), new Vector3(0.95f, 0.95f, 1f),
                new Color(0.9f, 0.85f, 1f, 0.35f));
            frame.GetComponent<SpriteRenderer>().sortingOrder = 5;
            resultFrames[i] = frame.GetComponent<SpriteRenderer>();

            var glow = CreateSpriteObject($"ResultGlow_{i}", shakeRoot, softCircleSprite,
                new Vector3(xPositions[i], 2.35f, 0f), new Vector3(1.2f, 1.2f, 1f), Color.clear);
            glow.GetComponent<SpriteRenderer>().sortingOrder = 6;
            resultGlows[i] = glow.GetComponent<SpriteRenderer>();

            var orb = CreateSpriteObject($"ResultOrb_{i}", shakeRoot, circleSprite,
                new Vector3(xPositions[i], 2.35f, 0f), new Vector3(0.55f, 0.55f, 1f),
                new Color(0.2f, 0.2f, 0.25f, 0.9f));
            orb.GetComponent<SpriteRenderer>().sortingOrder = 7;
            resultOrbs[i] = orb.GetComponent<SpriteRenderer>();
        }
    }

    private void BuildShopkeeper()
    {
        var shadow = CreateSpriteObject("NpcShadow", shakeRoot, softCircleSprite, new Vector3(-2.4f, -2.3f, 0f),
            new Vector3(1.2f, 0.35f, 1f), new Color(0f, 0f, 0f, 0.35f));
        shadow.GetComponent<SpriteRenderer>().sortingOrder = -3;

        var body = CreateSpriteObject("NpcBody", shakeRoot, circleSprite, new Vector3(-2.4f, -1.55f, 0f),
            new Vector3(0.9f, 1.1f, 1f), new Color(0.35f, 0.22f, 0.55f, 1f));
        body.GetComponent<SpriteRenderer>().sortingOrder = 8;

        var head = CreateSpriteObject("NpcHead", shakeRoot, circleSprite, new Vector3(-2.4f, -0.55f, 0f),
            new Vector3(0.65f, 0.65f, 1f), new Color(0.95f, 0.78f, 0.62f, 1f));
        head.GetComponent<SpriteRenderer>().sortingOrder = 9;

        var hat = CreateSpriteObject("NpcHat", shakeRoot, wedgeSprite, new Vector3(-2.4f, -0.05f, 0f),
            new Vector3(0.75f, 0.55f, 1f), new Color(0.15f, 0.45f, 0.35f, 1f));
        hat.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
        hat.GetComponent<SpriteRenderer>().sortingOrder = 10;
    }

    private void BuildParticles()
    {
        ambientParticles = CreateParticleSystem("AmbientSparkles", shakeRoot, new Vector3(0f, 0.5f, 0f), 15, 0.4f,
            new Color(1f, 0.9f, 0.6f, 0.35f), 0.08f, 1.5f);
        winBurst = CreateParticleSystem("WinBurst", shakeRoot, new Vector3(0f, 0f, 0f), 0, 0f,
            Color.white, 0.15f, 2f);
        jackpotBurst = CreateParticleSystem("JackpotBurst", shakeRoot, new Vector3(0f, 0.5f, 0f), 0, 0f,
            Color.white, 0.2f, 3f);
    }

    private static GameObject CreateSpriteObject(string name, Transform parent, Sprite sprite, Vector3 localPos,
        Vector3 scale, Color color, int sortingOrder = 0)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        return go;
    }

    private static ParticleSystem CreateParticleSystem(string name, Transform parent, Vector3 localPos,
        float rate, float startSpeed, Color color, float size, float lifetime)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = color;
        main.startSize = size;
        main.startLifetime = lifetime;
        main.startSpeed = startSpeed;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 2f;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = CreateParticleMaterial();

        return ps;
    }

    private static Material CreateParticleMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        return shader != null ? new Material(shader) : null;
    }

    private static void EmitBurst(ParticleSystem ps, int count, Color color)
    {
        if (ps == null)
            return;

        var main = ps.main;
        main.startColor = color;
        ps.Emit(count);
    }

    private static IEnumerator PunchScale(Transform target, float from, float to, float duration)
    {
        float half = duration * 0.5f;
        float elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / half;
            float scale = Mathf.Lerp(from, to, t);
            target.localScale = Vector3.one * scale;
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / half;
            float scale = Mathf.Lerp(to, from, t);
            target.localScale = Vector3.one * scale;
            yield return null;
        }

        target.localScale = Vector3.one * from;
    }

    private static Sprite CreateCircleSprite(int size, bool softEdge = false)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size * 0.5f;
        float radius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float alpha = softEdge
                    ? Mathf.Clamp01(1f - (dist - radius + 3f) / 3f)
                    : dist <= radius ? 1f : 0f;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite CreateWedgeSprite(int size)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                bool inside = dy > 0f && dy < center && Mathf.Abs(dx) < dy * 0.55f;
                texture.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0f), size);
    }
}
