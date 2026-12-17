using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tiny string table for English, Turkish and Spanish.
/// The chosen language is saved in PlayerPrefs and every LocalizedText
/// listens to OnLanguageChanged so the UI updates instantly.
/// </summary>
public static class Localization
{
    public enum Language { English = 0, Turkish = 1, Spanish = 2 }

    private const string PrefKey = "Language";

    public static event Action OnLanguageChanged;

    public static readonly string[] LanguageNames = { "English", "Türkçe", "Español" };
    public static readonly string[] LanguageCodes = { "EN", "TR", "ES" };

    private static bool _loaded;
    private static Language _current;

    public static Language Current
    {
        get
        {
            if (!_loaded) Load();
            return _current;
        }
    }

    public static int LanguageCount => LanguageNames.Length;

    private static void Load()
    {
        _loaded = true;
        int fallback = Application.systemLanguage switch
        {
            SystemLanguage.Turkish => (int)Language.Turkish,
            SystemLanguage.Spanish => (int)Language.Spanish,
            _ => (int)Language.English
        };
        _current = (Language)Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, fallback), 0, LanguageCount - 1);
    }

    public static void SetLanguage(Language language)
    {
        if (!_loaded) Load();
        if (_current == language) return;
        _current = language;
        PlayerPrefs.SetInt(PrefKey, (int)language);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    /// <summary>Every character used by any string in any language (used to pre-fill font atlases).</summary>
    public static string AllCharacters()
    {
        var set = new HashSet<char>();
        foreach (string[] values in Table.Values)
            foreach (string v in values)
                foreach (char c in v) set.Add(c);
        return new string(new List<char>(set).ToArray());
    }

    public static void NextLanguage(int direction = 1)
    {
        int next = ((int)Current + direction + LanguageCount) % LanguageCount;
        SetLanguage((Language)next);
    }

    public static string Get(string key)
    {
        if (string.IsNullOrEmpty(key)) return string.Empty;
        if (Table.TryGetValue(key, out string[] values))
        {
            int index = (int)Current;
            return index < values.Length && !string.IsNullOrEmpty(values[index]) ? values[index] : values[0];
        }
        return key;
    }

    public static string Format(string key, params object[] args) => string.Format(Get(key), args);

    // key -> { English, Turkish, Spanish }
    private static readonly Dictionary<string, string[]> Table = new()
    {
        // Splash
        { "loading",        new[] { "Loading", "Yükleniyor", "Cargando" } },
        { "ready",          new[] { "Ready!", "Hazır!", "¡Listo!" } },
        { "tagline",        new[] { "Catch the moons, dodge the curses!", "Ayları yakala, lanetlerden kaç!", "¡Atrapa lunas, esquiva maldiciones!" } },
        { "tip_1",          new[] { "Tip: Golden moons fill your jar.", "İpucu: Altın aylar kavanozunu doldurur.", "Consejo: Las lunas doradas llenan tu frasco." } },
        { "tip_2",          new[] { "Tip: Skulls and ghosts cost a heart!", "İpucu: Kafatası ve hayaletler can götürür!", "Consejo: ¡Calaveras y fantasmas quitan un corazón!" } },
        { "tip_3",          new[] { "Tip: Bats curse you and flip your controls.", "İpucu: Yarasalar lanetler, kontrolleri ters çevirir.", "Consejo: Los murciélagos invierten tus controles." } },
        { "tip_4",          new[] { "Tip: Catch in a row for a combo bonus.", "İpucu: Art arda yakala, kombo bonusu kazan.", "Consejo: Atrapa seguidas para ganar combo." } },
        { "tip_5",          new[] { "Tip: Potions make your jar bigger.", "İpucu: İksirler kavanozunu büyütür.", "Consejo: Las pociones agrandan tu frasco." } },

        // Main menu
        { "play",           new[] { "Play", "Oyna", "Jugar" } },
        { "settings",       new[] { "Settings", "Ayarlar", "Ajustes" } },
        { "quit",           new[] { "Quit", "Çıkış", "Salir" } },

        // Settings
        { "music_volume",   new[] { "Music", "Müzik", "Música" } },
        { "sfx_volume",     new[] { "Sound FX", "Ses Efekti", "Efectos" } },
        { "music_on",       new[] { "Music On", "Müzik Açık", "Música Activa" } },
        { "screen_shake",   new[] { "Screen Shake", "Ekran Sarsıntısı", "Temblor" } },
        { "quality",        new[] { "Quality", "Kalite", "Calidad" } },
        { "quality_low",    new[] { "Low", "Düşük", "Baja" } },
        { "quality_medium", new[] { "Medium", "Orta", "Media" } },
        { "quality_high",   new[] { "High", "Yüksek", "Alta" } },
        { "language",       new[] { "Language", "Dil", "Idioma" } },
        { "back",           new[] { "Back", "Geri", "Volver" } },

        // Game HUD / pause / game over
        { "paused",         new[] { "Paused", "Duraklatıldı", "Pausa" } },
        { "resume",         new[] { "Resume", "Devam", "Continuar" } },
        { "main_menu",      new[] { "Main Menu", "Ana Menü", "Menú" } },
        { "score",          new[] { "Score", "Skor", "Puntos" } },
        { "best",           new[] { "Best", "En İyi", "Récord" } },
        { "night",          new[] { "Night {0}", "Gece {0}", "Noche {0}" } },
        { "go",             new[] { "Go!", "Başla!", "¡Ya!" } },
        { "combo",          new[] { "Combo x{0}", "Kombo x{0}", "Combo x{0}" } },
        { "cursed",         new[] { "Cursed! Controls flipped", "Lanetlendin! Kontroller ters", "¡Maldición! Controles invertidos" } },
        { "big_jar",        new[] { "Big Jar!", "Dev Kavanoz!", "¡Frasco Gigante!" } },
        { "extra_life",     new[] { "+1 Heart", "+1 Can", "+1 Corazón" } },
        { "missed",         new[] { "Missed!", "Kaçtı!", "¡Fallaste!" } },
        { "ouch",           new[] { "Ouch!", "Ah!", "¡Ay!" } },
        { "night_clear",    new[] { "Night Cleared!", "Gece Tamam!", "¡Noche Superada!" } },
        { "game_over",      new[] { "Game Over", "Oyun Bitti", "Fin del Juego" } },
        { "next_night",     new[] { "Next Night", "Sonraki Gece", "Otra Noche" } },
        { "try_again",      new[] { "Try Again", "Tekrar Dene", "Reintentar" } },
        { "new_best",       new[] { "New Best!", "Yeni Rekor!", "¡Nuevo Récord!" } },
        // Mooncatcher: customization
        { "customize",      new[] { "Customize", "Kişiselleştir", "Personalizar" } },
        { "tab_container",  new[] { "Jar", "Kap", "Frasco" } },
        { "tab_hat",        new[] { "Hat", "Şapka", "Sombrero" } },
        { "tab_sticker",    new[] { "Sticker", "Çıkartma", "Pegatina" } },
        { "tab_glow",       new[] { "Glow", "Işık", "Brillo" } },
        { "unlock",         new[] { "Unlock", "Aç", "Desbloquear" } },
        { "unlocked",       new[] { "Unlocked!", "Açıldı!", "¡Desbloqueado!" } },
        { "need_moons",     new[] { "Need {0} more moons!", "{0} ay daha lazım!", "¡Faltan {0} lunas!" } },
        { "c_moonjar",      new[] { "Moon Jar", "Ay Kavanozu", "Frasco Lunar" } },
        { "c_jelly",        new[] { "Jelly Jar", "Reçel Kavanozu", "Tarro de Mermelada" } },
        { "c_choco",        new[] { "Choco Jar", "Çikolata Kavanozu", "Tarro de Chocolate" } },
        { "c_basket",       new[] { "Basket", "Sepet", "Cesta" } },
        { "c_tea",          new[] { "Tea Glass", "Çay Bardağı", "Vaso de Té" } },
        { "c_beer",         new[] { "Beer Mug", "Bira Bardağı", "Jarra de Cerveza" } },
        { "c_wine",         new[] { "Wine Glass", "Şarap Kadehi", "Copa de Vino" } },
        { "c_potion",       new[] { "Potion Bottle", "İksir Şişesi", "Botella de Poción" } },
        { "c_pumpkin",      new[] { "Pumpkin Pail", "Balkabağı Kova", "Cubo Calabaza" } },
        { "h_none",         new[] { "No Hat", "Şapkasız", "Sin Sombrero" } },
        { "h_witch",        new[] { "Witch Hat", "Cadı Şapkası", "Sombrero de Bruja" } },
        { "h_bow",          new[] { "Bow", "Fiyonk", "Lazo" } },
        { "h_cat",          new[] { "Cat Ears", "Kedi Kulakları", "Orejas de Gato" } },
        { "h_crown",        new[] { "Crown", "Taç", "Corona" } },
        { "h_horns",        new[] { "Devil Horns", "Şeytan Boynuzları", "Cuernos" } },
        { "h_party",        new[] { "Party Hat", "Parti Şapkası", "Gorro de Fiesta" } },
        { "h_halo",         new[] { "Halo", "Hale", "Aureola" } },
        { "h_candle",       new[] { "Candle", "Mum", "Vela" } },
        { "s_none",         new[] { "No Sticker", "Çıkartmasız", "Sin Pegatina" } },
        { "s_pumpkin",      new[] { "Pumpkin", "Balkabağı", "Calabaza" } },
        { "s_candy",        new[] { "Candy", "Şeker", "Caramelo" } },
        { "s_star",         new[] { "Star", "Yıldız", "Estrella" } },
        { "s_heart",        new[] { "Heart", "Kalp", "Corazón" } },
        { "s_skull",        new[] { "Skull", "Kafatası", "Calavera" } },
        { "s_ghost",        new[] { "Ghost", "Hayalet", "Fantasma" } },
        { "s_bat",          new[] { "Bat", "Yarasa", "Murciélago" } },
        { "s_gem",          new[] { "Gem", "Mücevher", "Gema" } },
        { "g_gold",         new[] { "Moonlight Gold", "Ay Altını", "Oro Lunar" } },
        { "g_lilac",        new[] { "Lilac Magic", "Leylak Büyüsü", "Magia Lila" } },
        { "g_mint",         new[] { "Ghost Mint", "Hayalet Nanesi", "Menta Fantasma" } },
        { "g_pink",         new[] { "Bubblegum", "Sakız Pembesi", "Chicle" } },
        { "g_pumpkin",      new[] { "Pumpkin Spice", "Balkabağı Turuncusu", "Calabaza Especiada" } },
        { "g_ice",          new[] { "Frost", "Ayaz", "Escarcha" } },
        { "g_blood",        new[] { "Vampire Red", "Vampir Kırmızısı", "Rojo Vampiro" } },
        { "g_toxic",        new[] { "Toxic Green", "Zehir Yeşili", "Verde Tóxico" } },
        { "g_rainbow",      new[] { "Rainbow", "Gökkuşağı", "Arcoíris" } },
        // Mooncatcher: events
        { "math_spell",     new[] { "Math Spell!", "Matematik Büyüsü!", "¡Hechizo Matemático!" } },
        { "math_hint",      new[] { "Catch the right answer!", "Doğru cevabı yakala!", "¡Atrapa la respuesta!" } },
        { "correct",        new[] { "Correct!", "Doğru!", "¡Correcto!" } },
        { "wrong",          new[] { "Wrong!", "Yanlış!", "¡Incorrecto!" } },
        { "moon_rain",      new[] { "Moon Rain!", "Ay Yağmuru!", "¡Lluvia de Lunas!" } },
        { "tip_6",          new[] { "Tip: Solve the Math Spell for bonus moons!", "İpucu: Matematik büyüsünü çöz, bonus ay kazan!", "Consejo: ¡Resuelve el hechizo y gana lunas!" } },
        { "tip_7",          new[] { "Tip: Spend moons to dress up your jar.", "İpucu: Aylarınla kavanozunu süsle.", "Consejo: Usa lunas para decorar tu frasco." } },
        { "hint_catch",     new[] { "Catch the golden moons!", "Altın ayları yakala!", "¡Atrapa las lunas doradas!" } },
        { "hint_avoid",     new[] { "Avoid skulls, ghosts and bats!", "Kafatası, hayalet ve yarasalardan kaç!", "¡Esquiva calaveras, fantasmas y murciélagos!" } },
    };
}
