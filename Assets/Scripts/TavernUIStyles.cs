using UnityEngine;

public static class TavernUIStyles
{
    private static bool initialized;

    public static GUIStyle Panel;
    public static GUIStyle Header;
    public static GUIStyle SubHeader;
    public static GUIStyle Body;
    public static GUIStyle Muted;
    public static GUIStyle Gold;
    public static GUIStyle Button;
    public static GUIStyle ButtonSelected;
    public static GUIStyle SpinButton;
    public static GUIStyle SpinButtonDisabled;
    public static GUIStyle TextField;
    public static GUIStyle Celebrate;
    public static GUIStyle StatusWin;
    public static GUIStyle StatusLoss;
    public static GUIStyle ChatNpc;
    public static GUIStyle ChatPlayer;
    public static GUIStyle ChatSystem;
    public static GUIStyle ChatError;

    private static Texture2D panelTex;
    private static Texture2D buttonTex;
    private static Texture2D buttonSelectedTex;
    private static Texture2D spinTex;
    private static Texture2D fieldTex;

    public static void EnsureInitialized()
    {
        if (initialized)
            return;

        panelTex = MakeTexture(new Color(0.07f, 0.05f, 0.11f, 0.97f));
        buttonTex = MakeTexture(new Color(0.14f, 0.11f, 0.2f, 1f));
        buttonSelectedTex = MakeTexture(new Color(0.22f, 0.16f, 0.32f, 1f));
        spinTex = MakeTexture(new Color(0.75f, 0.55f, 0.18f, 1f));
        fieldTex = MakeTexture(new Color(0.1f, 0.08f, 0.14f, 1f));

        Color textLight = new Color(0.92f, 0.9f, 0.97f);
        Color textMuted = new Color(0.68f, 0.64f, 0.78f);
        Color gold = new Color(0.93f, 0.78f, 0.38f);

        Panel = new GUIStyle(GUI.skin.box)
        {
            normal = { background = panelTex }
        };

        Header = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = gold }
        };

        SubHeader = new GUIStyle(GUI.skin.label)
        {
            fontSize = 11,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.82f, 0.72f, 0.95f) }
        };

        Body = new GUIStyle(GUI.skin.label)
        {
            fontSize = 11,
            wordWrap = true,
            normal = { textColor = textLight }
        };

        Muted = new GUIStyle(Body)
        {
            fontSize = 10,
            normal = { textColor = textMuted }
        };

        Gold = new GUIStyle(Body)
        {
            fontStyle = FontStyle.Bold,
            normal = { textColor = gold }
        };

        Button = new GUIStyle(GUI.skin.button)
        {
            fontSize = 11,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { background = buttonTex, textColor = textLight },
            hover = { background = buttonSelectedTex, textColor = gold },
            active = { background = spinTex, textColor = new Color(0.15f, 0.1f, 0.08f) }
        };

        ButtonSelected = new GUIStyle(Button)
        {
            normal = { background = buttonSelectedTex, textColor = gold },
            hover = { background = buttonSelectedTex, textColor = gold }
        };

        SpinButton = new GUIStyle(Button)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            normal = { background = spinTex, textColor = new Color(0.12f, 0.08f, 0.05f) },
            hover = { background = MakeTexture(new Color(0.98f, 0.82f, 0.42f, 1f)), textColor = new Color(0.12f, 0.08f, 0.05f) }
        };

        SpinButtonDisabled = new GUIStyle(SpinButton)
        {
            normal = { background = buttonTex, textColor = textMuted }
        };

        TextField = new GUIStyle(GUI.skin.textField)
        {
            fontSize = 11,
            fontStyle = FontStyle.Bold,
            normal = { background = fieldTex, textColor = gold }
        };

        Celebrate = new GUIStyle(Header)
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(1f, 0.88f, 0.45f) }
        };

        StatusWin = new GUIStyle(Body)
        {
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.55f, 0.95f, 0.65f) }
        };

        StatusLoss = new GUIStyle(Body)
        {
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.95f, 0.55f, 0.55f) }
        };

        ChatNpc = new GUIStyle(Body)
        {
            normal = { textColor = gold }
        };

        ChatPlayer = new GUIStyle(Body)
        {
            normal = { textColor = new Color(0.75f, 0.85f, 1f) }
        };

        ChatSystem = new GUIStyle(Muted)
        {
            fontStyle = FontStyle.Italic
        };

        ChatError = new GUIStyle(Body)
        {
            normal = { textColor = new Color(0.95f, 0.45f, 0.45f) }
        };

        initialized = true;
    }

    public static void BeginPaddedPanel(Rect rect)
    {
        EnsureInitialized();
        GUILayout.BeginArea(rect, Panel);
        GUILayout.BeginVertical();
        GUILayout.Space(8f);
        GUILayout.BeginHorizontal();
        GUILayout.Space(10f);
        GUILayout.BeginVertical();
    }

    public static void EndPaddedPanel()
    {
        GUILayout.EndVertical();
        GUILayout.Space(10f);
        GUILayout.EndHorizontal();
        GUILayout.Space(8f);
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    public static bool ColorPickButton(Color swatchColor, string label, bool selected, bool enabled, float height = 38f)
    {
        EnsureInitialized();
        GUILayout.BeginHorizontal(GUILayout.Height(height), GUILayout.ExpandWidth(true));

        Color previousBg = GUI.backgroundColor;
        GUI.backgroundColor = swatchColor;
        GUILayout.Box("", GUILayout.Width(18f), GUILayout.Height(height - 2f));
        GUI.backgroundColor = previousBg;

        GUILayout.Space(4f);

        GUIStyle style = selected ? ButtonSelected : Button;
        GUI.enabled = enabled;
        bool clicked = GUILayout.Button(selected ? $"» {label}" : label, style, GUILayout.Height(height), GUILayout.ExpandWidth(true));
        GUI.enabled = true;

        GUILayout.EndHorizontal();
        return clicked;
    }

    public static GUIStyle StyleForChatLine(string line)
    {
        EnsureInitialized();
        if (line.StartsWith("NPC:"))
            return ChatNpc;
        if (line.StartsWith("You:"))
            return ChatPlayer;
        if (line.StartsWith("Error:"))
            return ChatError;
        if (line.StartsWith("Spin:") || line.StartsWith("---"))
            return ChatSystem;
        return Body;
    }

    private static Texture2D MakeTexture(Color color)
    {
        var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };

        var pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;
        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }
}
