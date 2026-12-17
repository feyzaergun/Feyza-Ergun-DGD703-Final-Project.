using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fredoka and Henny Penny have no ready-made ş, Ş, ğ, Ğ or İ. Fredoka does have the cedilla, breve
/// and dot accents on their own, so each of these letters is drawn as its plain letter plus the accent,
/// moved exactly under or over the letter using the font's own glyph measurements.
/// This runs as a TextMeshPro text preprocessor, so the game's strings stay normal Turkish text.
/// It is attached to every TextMeshPro text automatically when a scene loads.
/// </summary>
public class TurkishLetters : ITextPreprocessor
{
    private struct Recipe
    {
        public char Letter;
        public char Accent;
        public bool Above;
        public bool Capital;
    }

    private static readonly Dictionary<char, Recipe> Recipes = new()
    {
        { 'ş', new Recipe { Letter = 's', Accent = '̧' } },
        { 'Ş', new Recipe { Letter = 'S', Accent = '̧', Capital = true } },
        { 'ğ', new Recipe { Letter = 'g', Accent = '̆', Above = true } },
        { 'Ğ', new Recipe { Letter = 'G', Accent = '̆', Above = true, Capital = true } },
        { 'İ', new Recipe { Letter = 'I', Accent = '̇', Above = true, Capital = true } },
    };

    private readonly TMP_Text _text;

    public TurkishLetters(TMP_Text text) => _text = text;

    // ---------------------------------------------------------------- attaching

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        AttachAll();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => AttachAll();

    /// <summary>Attaches to every TextMeshPro text in the open scenes, active or not.</summary>
    public static void AttachAll()
    {
        foreach (TMP_Text t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Attach(t);
    }

    /// <summary>Attaches to one text (use it for texts created from code).</summary>
    public static void Attach(TMP_Text text)
    {
        if (text == null || text.textPreprocessor is TurkishLetters) return;
        text.textPreprocessor = new TurkishLetters(text);
        if (NeedsWork(text.text)) text.ForceMeshUpdate(true, true);
    }

    // ---------------------------------------------------------------- preprocessing

    private static bool NeedsWork(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        foreach (char c in s)
            if (Recipes.ContainsKey(c)) return true;
        return false;
    }

    public string PreprocessText(string text)
    {
        if (!NeedsWork(text) || _text == null || _text.font == null || !_text.richText) return text;

        var sb = new StringBuilder(text.Length + 96);
        foreach (char c in text)
        {
            if (!Recipes.TryGetValue(c, out Recipe r) || Find(c) != null || !Compose(sb, r))
                sb.Append(c);
        }
        return sb.ToString();
    }

    private bool Compose(StringBuilder sb, Recipe r)
    {
        TMP_Character letter = Find(r.Letter);
        TMP_Character accent = Find(r.Accent);
        if (letter == null || accent == null) return false;

        var letterFont = letter.textAsset as TMP_FontAsset;
        var accentFont = accent.textAsset as TMP_FontAsset;
        if (letterFont == null || accentFont == null) return false;

        // Everything below is in "em" (1 = the text's font size), the unit of the <space> and <voffset> tags.
        float le = Em(letterFont, letter), ae = Em(accentFont, accent);
        var lm = letter.glyph.metrics;
        var am = accent.glyph.metrics;

        float letterCentre = (lm.horizontalBearingX + lm.width * 0.5f) * le;
        float letterAdvance = lm.horizontalAdvance * le + Spacing(letterFont);
        float accentCentre = (am.horizontalBearingX + am.width * 0.5f) * ae;
        float accentAdvance = am.horizontalAdvance * ae + Spacing(accentFont);

        // Pull the pen back so the accent's centre sits on the letter's centre, then put it back afterwards.
        float back = letterCentre - letterAdvance - accentCentre;
        float forward = -(back + accentAdvance);

        // Accents above are drawn for lowercase height in Fredoka: lift them to the letter's real height.
        float lift = 0f;
        if (r.Above)
        {
            UnityEngine.TextCore.FaceInfo lf = letterFont.faceInfo, af = accentFont.faceInfo;
            float letterTop = (r.Capital ? lf.capLine : lf.meanLine) * lf.scale / lf.pointSize;
            float accentBase = af.meanLine * af.scale / af.pointSize;
            lift = letterTop - accentBase;
        }

        sb.Append(r.Letter);
        sb.Append("<space=").Append(F(back)).Append("em>");
        if (Mathf.Abs(lift) > 0.001f) sb.Append("<voffset=").Append(F(lift)).Append("em>");
        sb.Append(r.Accent);
        if (Mathf.Abs(lift) > 0.001f) sb.Append("</voffset>");
        sb.Append("<space=").Append(F(forward)).Append("em>");
        return true;
    }

    private TMP_Character Find(char c) =>
        TMP_FontAssetUtilities.GetCharacterFromFontAsset(c, _text.font, true, FontStyles.Normal, FontWeight.Regular, out _);

    private static float Em(TMP_FontAsset font, TMP_Character ch) =>
        font.faceInfo.scale * ch.scale * ch.glyph.scale / font.faceInfo.pointSize;

    // Extra space TextMeshPro adds after every character (font spacing, character spacing, bold).
    private float Spacing(TMP_FontAsset font)
    {
        float s = font.normalSpacingOffset + _text.characterSpacing;
        if ((_text.fontStyle & FontStyles.Bold) != 0) s += font.boldSpacing;
        return s * 0.01f;
    }

    private static string F(float v) => v.ToString("0.####", CultureInfo.InvariantCulture);
}
