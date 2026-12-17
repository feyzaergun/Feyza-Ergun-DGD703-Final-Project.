using UnityEngine;
using TMPro;

/// <summary>
/// Per-letter TextMeshPro animation: letters drop in one by one with a bounce,
/// then keep floating on a gentle wave (like ghosts bobbing).
/// Works by moving the vertices of each character every frame.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class TextLetterWave : MonoBehaviour
{
    [Header("Intro")]
    [SerializeField] private bool playIntroOnEnable = true;
    [SerializeField] private float introDelay = 0.2f;
    [SerializeField] private float letterDelay = 0.07f;
    [SerializeField] private float dropHeight = 220f;
    [SerializeField] private float dropDuration = 0.6f;

    [Header("Wave")]
    [SerializeField] private float waveHeight = 10f;
    [SerializeField] private float waveSpeed = 2.2f;
    [SerializeField] private float waveSpacing = 0.55f;
    [SerializeField] private float tiltDegrees = 4f;

    private TMP_Text _text;
    private float _startTime;

    public float IntroLength => introDelay + letterDelay * Mathf.Max(1, _text != null ? _text.text.Length : 10) + dropDuration;

    private void Awake() => _text = GetComponent<TMP_Text>();

    private void OnEnable()
    {
        _startTime = playIntroOnEnable ? Time.unscaledTime : -999f;
    }

    public void PlayIntro() => _startTime = Time.unscaledTime;

    private void LateUpdate()
    {
        _text.ForceMeshUpdate();
        TMP_TextInfo info = _text.textInfo;
        float now = Time.unscaledTime;
        float elapsed = now - _startTime - introDelay;
        int letter = 0;
        Vector3 letterCentre = Vector3.zero;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            if (!ch.isVisible) continue;

            // An accent (like the cedilla of ş) moves together with the letter before it.
            bool isAccent = ch.character >= '\u0300' && ch.character <= '\u036F';
            if (!isAccent) letter = i;

            int matIndex = ch.materialReferenceIndex;
            int vIndex = ch.vertexIndex;
            Vector3[] verts = info.meshInfo[matIndex].vertices;
            Color32[] colors = info.meshInfo[matIndex].colors32;

            // Intro: 0..1 progress for this letter.
            float t = Mathf.Clamp01((elapsed - letter * letterDelay) / dropDuration);
            float drop = (1f - EaseOutBounce(t)) * dropHeight;
            float scale = Mathf.Lerp(0.3f, 1f, EaseOutBack(t));
            byte alpha = (byte)(Mathf.Clamp01(t * 3f) * 255);

            // Wave: kicks in smoothly after the letter has landed.
            float waveWeight = Mathf.Clamp01((elapsed - letter * letterDelay - dropDuration) * 2f);
            float phase = now * waveSpeed + letter * waveSpacing;
            float wave = Mathf.Sin(phase) * waveHeight * waveWeight;
            float tilt = Mathf.Cos(phase) * tiltDegrees * waveWeight;

            Vector3 center = (verts[vIndex] + verts[vIndex + 2]) * 0.5f;
            if (isAccent) center = letterCentre; else letterCentre = center;
            Matrix4x4 m = Matrix4x4.TRS(new Vector3(0f, drop + wave, 0f), Quaternion.Euler(0f, 0f, tilt), Vector3.one * scale);

            for (int v = 0; v < 4; v++)
            {
                Vector3 local = verts[vIndex + v] - center;
                verts[vIndex + v] = center + m.MultiplyPoint3x4(local);
                Color32 c = colors[vIndex + v];
                c.a = (byte)(c.a * alpha / 255);
                colors[vIndex + v] = c;
            }
        }

        for (int i = 0; i < info.meshInfo.Length; i++)
        {
            info.meshInfo[i].mesh.vertices = info.meshInfo[i].vertices;
            info.meshInfo[i].mesh.colors32 = info.meshInfo[i].colors32;
            _text.UpdateGeometry(info.meshInfo[i].mesh, i);
        }
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    private static float EaseOutBounce(float x)
    {
        const float n1 = 7.5625f, d1 = 2.75f;
        if (x < 1f / d1) return n1 * x * x;
        if (x < 2f / d1) return n1 * (x -= 1.5f / d1) * x + 0.75f;
        if (x < 2.5f / d1) return n1 * (x -= 2.25f / d1) * x + 0.9375f;
        return n1 * (x -= 2.625f / d1) * x + 0.984375f;
    }
}
