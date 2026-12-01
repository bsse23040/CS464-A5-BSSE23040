using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// The look of every scene in one array. The row is picked by the scene's index in the Scene List, so the
/// five levels can be five places while the player, the scripts and the HUD stay the same.
/// Row 0 is the menu, and the Credits use it too. The sun's direction is the time of day, so that is set on
/// the light in each scene. Everything else about the sun, the ambient colour and the fog is set here, in Awake.
/// </summary>
public class LevelLighting : MonoBehaviour
{
    [Serializable]
    public struct Look
    {
        public string mood;
        public Color32 sun;
        public float intensity;
        public Color32 ambient;     // the colour that fills the shadows
        public Color32 fog;
        public float fogDensity;    // 0 means no fog
        public Color32 sky;         // the camera clears to this, behind the level
    }

    [SerializeField] Light sun;     // the one Directional light of the scene, Mode Realtime
    [SerializeField] Look[] looks = Table();

    public float SunIntensity { get; private set; }

    public static Look[] Table() => new[]
    {
        Row("Menu",    0xFFFFFF, 0.60f, 0x4A5568, 0x000000, 0.000f, 0x08141A),
        Row("Morning", 0xFFE6BF, 1.05f, 0x6F85A6, 0xB4C4DA, 0.006f, 0xB4C4DA),
        Row("Sunset",  0xFF9F5A, 0.90f, 0x55527A, 0xC98F6B, 0.009f, 0xC98F6B),
        Row("Embers",  0x6E86BC, 0.30f, 0x27304A, 0x0D1322, 0.016f, 0x0D1322),
        Row("Frost",   0xB8E2FF, 0.48f, 0x34506E, 0x122B40, 0.020f, 0x122B40),
        Row("Storm",   0xBCC6D6, 0.62f, 0x4D5766, 0x39414C, 0.024f, 0x39414C),
    };

    static Look Row(string mood, int sunHex, float intensity, int ambientHex, int fogHex, float density, int skyHex)
    {
        return new Look
        {
            mood = mood, sun = Hex(sunHex), intensity = intensity, ambient = Hex(ambientHex),
            fog = Hex(fogHex), fogDensity = density, sky = Hex(skyHex)
        };
    }

    static Color32 Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    void Awake()
    {
        int index = gameObject.scene.buildIndex;
        Apply(looks[index >= 0 && index < looks.Length ? index : 0], Camera.main);
    }

    public void Apply(Look look, Camera cam)
    {
        // Flat is "Source: Color" in the Lighting window. With the default, Skybox, ambientLight is ignored.
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        SunIntensity = look.intensity;
        if (sun != null)
        {
            sun.color = look.sun;
            sun.intensity = look.intensity;
        }

        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;     // fog does not touch a skybox, so a flat sky in the fog's colour
            cam.backgroundColor = look.sky;
        }
    }
}
