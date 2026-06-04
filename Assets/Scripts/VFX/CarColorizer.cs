using UnityEngine;

public class CarColorizer : MonoBehaviour
{
    public Color  glowColor      = Color.cyan;
    public float  glowIntensity  = 1f;
    public float  pulseSpeed     = 2f;
    public bool   overrideColor  = false;
    public Color  carColor       = Color.white;

    private Material[] _mats;

    public void Init(CarData data)
    {
        overrideColor = data.overrideColor;
        carColor      = data.carColor;
        glowColor     = data.glowColor;
        glowIntensity = data.glowIntensity;
        pulseSpeed    = data.glowPulseSpeed;

        var renderers = GetComponentsInChildren<Renderer>();
        var matList   = new System.Collections.Generic.List<Material>();

        foreach (var r in renderers)
        {
            // Копируем материалы чтобы не менять оригинал
            var mats = r.materials;
            for (int i = 0; i < mats.Length; i++)
                mats[i] = new Material(mats[i]);
            r.materials = mats;
            matList.AddRange(mats);
        }

        _mats = matList.ToArray();

        foreach (var m in _mats)
        {
            if (overrideColor)
                m.color = carColor;

            m.EnableKeyword("_EMISSION");
        }
    }

    void Update()
    {
        if (_mats == null || glowIntensity <= 0f) return;

        float t    = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        Color glow = glowColor * Mathf.Lerp(glowIntensity * 0.2f,
                                             glowIntensity, t);
        foreach (var m in _mats)
            m.SetColor("_EmissionColor", glow);
    }
}