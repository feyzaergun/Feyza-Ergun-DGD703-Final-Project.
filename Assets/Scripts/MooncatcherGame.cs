using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

/// <summary>
/// Mooncatcher game loop.
/// Catch golden moons to fill your container before the night ends. Stars give bonus points,
/// potions make the container bigger, hearts heal. Skulls and ghosts cost a heart, bats curse you
/// and flip the controls. Catching good things in a row builds a combo multiplier.
/// Surprise events: a Math Spell (catch the bubble with the right answer) and Moon Rain.
/// Every moon caught also goes into the moon bank, spent in the Customize screen.
/// </summary>
public class MooncatcherGame : MonoBehaviour
{
    public enum State { Countdown, Playing, Paused, Over }

    private const string BestScoreKey = "BestScore";
    private const int MaxLives = 3;

    /// <summary>Current night; survives scene reloads so "Next Night" can carry on.</summary>
    public static int Night = 1;

    [Header("Scene")]
    [SerializeField] private RectTransform playArea;
    [SerializeField] private RectTransform itemLayer;
    [SerializeField] private PlayerCatcher catcher;
    [SerializeField] private JarLook jarLook;
    [SerializeField] private GameplayUIManager ui;
    [SerializeField] private FallingItem itemPrefab;

    [Header("Sprites")]
    [SerializeField] private Sprite moonSprite;
    [SerializeField] private Sprite starSprite;
    [SerializeField] private Sprite skullSprite;
    [SerializeField] private Sprite ghostSprite;
    [SerializeField] private Sprite batSprite;
    [SerializeField] private Sprite potionSprite;
    [SerializeField] private Sprite heartSprite;
    [SerializeField] private Sprite answerSprite;

    [Header("Difficulty")]
    [SerializeField] private int baseTarget = 15;
    [SerializeField] private int targetPerNight = 5;
    [SerializeField] private float baseFallSpeed = 400f;
    [SerializeField] private float fallSpeedPerNight = 60f;
    [SerializeField] private float startSpawnInterval = 0.85f;
    [SerializeField] private float minSpawnInterval = 0.35f;
    [SerializeField] private float curseDuration = 4f;
    [SerializeField] private float wideDuration = 6f;

    [Header("Events")]
    [SerializeField] private float firstEventDelay = 9f;
    [SerializeField] private Vector2 eventGap = new Vector2(14f, 20f);
    [SerializeField] private float moonRainDuration = 4.5f;
    [SerializeField] private int mathRewardMoons = 3;

    [Header("Scoring")]
    [SerializeField] private int moonPoints = 100;
    [SerializeField] private int starPoints = 250;
    [SerializeField] private int mathPoints = 500;

    private readonly List<FallingItem> _items = new();
    private readonly List<FallingItem> _answers = new();
    private State _state;
    private int _lives;
    private int _moons;
    private int _target;
    private int _score;
    private int _combo;
    private int _earned;
    private float _spawnTimer;
    private float _curseTimer;
    private float _wideTimer;
    private float _eventTimer;
    private float _rainTimer;
    private bool _mathActive;
    private int _mathAnswer;
    private int _eventCount;
    private Tween _hitStop;

    public State CurrentState => _state;
    public int Score => _score;
    private int Multiplier => 1 + Mathf.Min(_combo / 5, 4);
    private float Progress => _target > 0 ? (float)_moons / _target : 0f;
    private Color MoonColor => jarLook != null ? jarLook.GlowColor : new Color(1f, 0.85f, 0.4f);

    private void Start()
    {
        Time.timeScale = 1f;
        _lives = MaxLives;
        _target = baseTarget + targetPerNight * (Night - 1);
        _state = State.Countdown;
        _eventTimer = firstEventDelay;
        catcher.InputEnabled = false;

        ui.Init(this, MaxLives, _target, Night);
        ui.PlayCountdown(StartPlaying);
    }

    private void StartPlaying()
    {
        _state = State.Playing;
        catcher.InputEnabled = true;
        _spawnTimer = 0.3f;

        // Playtest fix: a tester did not know what to avoid, so the first night starts by saying it.
        if (Night == 1)
        {
            ui.Banner(Localization.Get("hint_catch"), new Color(1f, 0.85f, 0.4f));
            DOVirtual.DelayedCall(1.7f, () => ui.Banner(Localization.Get("hint_avoid"), new Color(1f, 0.5f, 0.45f))).SetTarget(this);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && SettingsController.ClosedOnFrame != Time.frameCount && !ui.SettingsOpen)
        {
            if (_state == State.Playing) Pause();
            else if (_state == State.Paused) Resume();
        }

        if (_state != State.Playing) return;

        float dt = Time.deltaTime;
        TickPowerUps(dt);
        TickEvents(dt);

        if (!_mathActive)
        {
            _spawnTimer -= dt;
            if (_spawnTimer <= 0f)
            {
                if (_rainTimer > 0f)
                {
                    SpawnMoonRain();
                    _spawnTimer = 0.13f;
                }
                else
                {
                    Spawn();
                    float nightFactor = 1f + (Night - 1) * 0.12f;
                    _spawnTimer = Mathf.Lerp(startSpawnInterval, minSpawnInterval, Progress) / nightFactor;
                }
            }
        }

        MoveItems(dt);
    }

    // ------------------------------------------------------------------ spawning

    private float FallSpeed => (baseFallSpeed + fallSpeedPerNight * (Night - 1)) * (1f + Progress * 0.35f);
    private float HalfWidth => playArea.rect.width * 0.5f - 80f;
    private float SpawnY => playArea.rect.height * 0.5f + 80f;

    private void Spawn()
    {
        float hazardBoost = (Night - 1) * 0.03f + Progress * 0.06f;
        // Weights: moon, star, skull, ghost, bat, potion, heart
        float[] weights =
        {
            0.52f, 0.12f, 0.13f + hazardBoost, 0.08f + hazardBoost, 0.06f, 0.05f,
            _lives < MaxLives ? 0.04f : 0f
        };
        FallingItem.Kind kind = (FallingItem.Kind)PickWeighted(weights);

        float x = Random.Range(-HalfWidth, HalfWidth);
        float speed = FallSpeed * Random.Range(0.85f, 1.15f);

        FallingItem item = Instantiate(itemPrefab, itemLayer);
        switch (kind)
        {
            case FallingItem.Kind.Moon:
                item.Setup(kind, moonSprite, new Color(1f, 0.83f, 0.36f, 0.55f), 120f, x, SpawnY, speed, 0f, 0f);
                break;
            case FallingItem.Kind.Star:
                item.Setup(kind, starSprite, new Color(1f, 1f, 0.8f, 0.6f), 90f, x, SpawnY, speed * 1.3f, 40f, 1.5f);
                break;
            case FallingItem.Kind.Skull:
                item.Setup(kind, skullSprite, new Color(1f, 0.2f, 0.2f, 0.35f), 115f, x, SpawnY, speed * 1.1f, 0f, 0f);
                break;
            case FallingItem.Kind.Ghost:
                item.Setup(kind, ghostSprite, new Color(0.7f, 0.8f, 1f, 0.35f), 125f, x, SpawnY, speed * 0.75f, 140f, 0.6f);
                break;
            case FallingItem.Kind.Bat:
                item.Setup(kind, batSprite, new Color(0.6f, 0.3f, 1f, 0.45f), 120f, x, SpawnY, speed * 0.9f, 220f, 0.45f);
                break;
            case FallingItem.Kind.Potion:
                item.Setup(kind, potionSprite, new Color(0.45f, 1f, 0.4f, 0.5f), 110f, x, SpawnY, speed, 0f, 0f);
                break;
            default:
                item.Setup(kind, heartSprite, new Color(1f, 0.4f, 0.55f, 0.5f), 105f, x, SpawnY, speed, 30f, 1f);
                break;
        }
        _items.Add(item);
    }

    private void SpawnMoonRain()
    {
        FallingItem item = Instantiate(itemPrefab, itemLayer);
        item.Setup(FallingItem.Kind.Moon, moonSprite, new Color(1f, 0.83f, 0.36f, 0.6f), 105f,
            Random.Range(-HalfWidth, HalfWidth), SpawnY, FallSpeed * Random.Range(0.8f, 1.05f), 0f, 0f);
        _items.Add(item);
    }

    private static int PickWeighted(float[] weights)
    {
        float total = 0f;
        foreach (float w in weights) total += w;
        float r = Random.value * total;
        for (int i = 0; i < weights.Length; i++)
        {
            if (r < weights[i]) return i;
            r -= weights[i];
        }
        return 0;
    }

    // ------------------------------------------------------------------ events

    private void TickEvents(float dt)
    {
        if (_rainTimer > 0f)
        {
            _rainTimer -= dt;
            if (_rainTimer <= 0f) ui.SetMoonRain(false);
        }

        if (_mathActive || _rainTimer > 0f || Progress >= 0.9f) return;
        _eventTimer -= dt;
        if (_eventTimer > 0f) return;

        _eventTimer = Random.Range(eventGap.x, eventGap.y);
        bool math = _eventCount == 0 || Random.value < 0.6f;
        _eventCount++;
        if (math) StartMathSpell();
        else StartMoonRain();
    }

    private void StartMoonRain()
    {
        _rainTimer = moonRainDuration;
        ui.Banner(Localization.Get("moon_rain"), new Color(1f, 0.85f, 0.4f));
        ui.SetMoonRain(true);
        AudioManager.Play(AudioManager.Sfx.Chime, 1f, 0f);
    }

    private void StartMathSpell()
    {
        _mathActive = true;
        string question = MakeQuestion(out _mathAnswer);
        ui.ShowMathSpell(question);
        AudioManager.Play(AudioManager.Sfx.Whoosh, 1f, 0f);

        // Three answer bubbles drop after the question has been read.
        DOVirtual.DelayedCall(1.1f, SpawnAnswers).SetTarget(this);
    }

    /// <summary>
    /// Math gets harder every night:
    /// Night 1: times tables and division (2-9), two-digit addition/subtraction.
    /// Night 2: two-digit x one-digit, two-digit / one-digit, two-digit +/-.
    /// Night 3: two-digit x two-digit (11-19), three-digit / one-digit, mixed "a x b + c".
    /// Night 4+: two-digit x two-digit (12-29), three-digit / two-digit, mixed "a x b - c" and "(a + b) x c".
    /// </summary>
    private string MakeQuestion(out int answer)
    {
        int level = Mathf.Clamp(Night, 1, 4);
        int a, b, c;
        switch (level, Random.Range(0, 4))
        {
            // ---------------- Night 1
            case (1, 0):
                a = Random.Range(2, 10); b = Random.Range(2, 10); answer = a * b;
                return $"{a} × {b} = ?";
            case (1, 1):
                b = Random.Range(2, 10); answer = Random.Range(2, 10); a = answer * b;
                return $"{a} ÷ {b} = ?";
            case (1, 2):
                a = Random.Range(12, 60); b = Random.Range(11, 40); answer = a + b;
                return $"{a} + {b} = ?";
            case (1, _):
                a = Random.Range(30, 99); b = Random.Range(11, a - 5); answer = a - b;
                return $"{a} - {b} = ?";

            // ---------------- Night 2
            case (2, 0):
                a = Random.Range(12, 30); b = Random.Range(3, 10); answer = a * b;
                return $"{a} × {b} = ?";
            case (2, 1):
                b = Random.Range(3, 10); answer = Random.Range(11, 25); a = answer * b;
                return $"{a} ÷ {b} = ?";
            case (2, 2):
                a = Random.Range(45, 99); b = Random.Range(25, 99); answer = a + b;
                return $"{a} + {b} = ?";
            case (2, _):
                a = Random.Range(3, 10); b = Random.Range(3, 10); c = Random.Range(5, 30); answer = a * b + c;
                return $"{a} × {b} + {c} = ?";

            // ---------------- Night 3
            case (3, 0):
                a = Random.Range(11, 20); b = Random.Range(11, 20); answer = a * b;
                return $"{a} × {b} = ?";
            case (3, 1):
                b = Random.Range(4, 10); answer = Random.Range(21, 99); a = answer * b;
                return $"{a} ÷ {b} = ?";
            case (3, 2):
                a = Random.Range(6, 13); b = Random.Range(6, 13); c = Random.Range(10, 50); answer = a * b - c;
                return $"{a} × {b} - {c} = ?";
            case (3, _):
                a = Random.Range(120, 500); b = Random.Range(60, 400); answer = a + b;
                return $"{a} + {b} = ?";

            // ---------------- Night 4+
            case (_, 0):
                a = Random.Range(12, 30); b = Random.Range(12, 30); answer = a * b;
                return $"{a} × {b} = ?";
            case (_, 1):
                b = Random.Range(11, 26); answer = Random.Range(6, 30); a = answer * b;
                return $"{a} ÷ {b} = ?";
            case (_, 2):
                a = Random.Range(4, 20); b = Random.Range(4, 20); c = Random.Range(3, 10); answer = (a + b) * c;
                return $"({a} + {b}) × {c} = ?";
            default:
                a = Random.Range(12, 25); b = Random.Range(3, 10); c = Random.Range(20, 99); answer = a * b - c;
                return $"{a} × {b} - {c} = ?";
        }
    }

    private void SpawnAnswers()
    {
        if (_state == State.Over) return;
        var values = new List<int> { _mathAnswer };
        while (values.Count < 3)
        {
            // Tricky wrong answers: off by a little, or by ten (a classic carrying mistake).
            int spread = Mathf.Max(3, Mathf.Abs(_mathAnswer) / 15);
            int wrong = Random.value < 0.35f
                ? _mathAnswer + (Random.value < 0.5f ? -10 : 10)
                : _mathAnswer + Random.Range(-spread, spread + 1);
            if (wrong >= 0 && !values.Contains(wrong)) values.Add(wrong);
        }
        // Shuffle so the right answer isn't always in the same lane.
        for (int i = values.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (values[i], values[j]) = (values[j], values[i]);
        }

        float lane = Mathf.Min(320f, HalfWidth * 0.8f);
        float speed = 200f + Mathf.Min(Night, 5) * 12f; // harder sums fall slowly enough to think
        for (int i = 0; i < 3; i++)
        {
            FallingItem item = Instantiate(itemPrefab, itemLayer);
            item.Setup(FallingItem.Kind.Answer, answerSprite, new Color(0.7f, 0.5f, 1f, 0.55f), 170f,
                (i - 1) * lane, SpawnY, speed, 25f, 0.5f);
            item.SetAnswer(values[i]);
            _items.Add(item);
            _answers.Add(item);
        }
    }

    private void ResolveMath(FallingItem caught)
    {
        _mathActive = false;
        foreach (FallingItem other in _answers)
        {
            if (other == null || other == caught) continue;
            _items.Remove(other);
            ui.Sparkles(other.Rect.anchoredPosition, new Color(0.75f, 0.55f, 1f), 6);
            other.Despawn(true);
        }
        _answers.Clear();

        if (caught == null)
        {
            ui.ResolveMathSpell(null);
            return;
        }

        Vector2 at = caught.Rect.anchoredPosition;
        bool correct = caught.Value == _mathAnswer;
        ui.ResolveMathSpell(correct);
        if (correct)
        {
            _combo += 5;
            AddScore(mathPoints * Multiplier, at);
            ui.Sparkles(at, new Color(0.6f, 1f, 0.6f), 22);
            ui.FloatingText(at + new Vector2(0f, 90f), Localization.Get("correct"), new Color(0.6f, 1f, 0.6f), 1.5f);
            AudioManager.Play(AudioManager.Sfx.Chime, 1f, 0f);
            for (int i = 0; i < mathRewardMoons; i++)
            {
                int index = i;
                DOVirtual.DelayedCall(0.12f * i, () => { if (_state != State.Over) AddMoon(at + Vector2.right * (index - 1) * 60f); }).SetTarget(this);
            }
            catcher.PlayCatch(true);
            ui.SetCombo(_combo);
        }
        else
        {
            _combo = 0;
            ui.SetCombo(0);
            catcher.PlayHit();
            ui.Damage();
            HitStop(0.12f);
            ui.FloatingText(at + new Vector2(0f, 90f), Localization.Get("wrong") + $"  {_mathAnswer}", new Color(1f, 0.45f, 0.4f), 1.4f);
            AudioManager.Play(AudioManager.Sfx.Click, 1f, 0.3f);
        }
    }

    // ------------------------------------------------------------------ moving & catching

    private void MoveItems(float dt)
    {
        float halfWidth = playArea.rect.width * 0.5f - 60f;
        float bottom = -playArea.rect.height * 0.5f - 120f;
        float mouthY = catcher.MouthY;
        float catcherX = catcher.Rect.anchoredPosition.x;

        for (int i = _items.Count - 1; i >= 0; i--)
        {
            if (i >= _items.Count) continue;
            FallingItem item = _items[i];
            Vector2 p = item.Tick(dt, -halfWidth, halfWidth);

            bool inMouthBand = p.y <= mouthY + 30f && p.y >= mouthY - 70f;
            bool overJar = Mathf.Abs(p.x - catcherX) <= catcher.HalfWidth * 0.8f + item.Radius * 0.4f;
            if (inMouthBand && overJar)
            {
                _items.RemoveAt(i);
                Catch(item);
                if (_state != State.Playing) return;
                continue;
            }

            if (p.y < bottom)
            {
                _items.RemoveAt(i);
                if (item.Type == FallingItem.Kind.Moon) Miss(p);
                if (item.Type == FallingItem.Kind.Answer)
                {
                    _answers.Remove(item);
                    if (_answers.Count == 0 && _mathActive) ResolveMath(null);
                }
                item.Despawn(false);
            }
        }
    }

    private void Catch(FallingItem item)
    {
        Vector2 at = item.Rect.anchoredPosition;
        FallingItem.Kind kind = item.Type;

        if (kind == FallingItem.Kind.Answer)
        {
            _answers.Remove(item);
            item.Despawn(true);
            ResolveMath(item);
            return;
        }

        item.Despawn(true);
        int oldMultiplier = Multiplier;

        if (item.IsGood)
        {
            _combo++;
            catcher.PlayCatch(true);
        }

        switch (kind)
        {
            case FallingItem.Kind.Moon:
                AddScore(moonPoints * Multiplier, at);
                AddMoon(at);
                AudioManager.Play(AudioManager.Sfx.Pop, 1f, 0.1f);
                break;

            case FallingItem.Kind.Star:
                AddScore(starPoints * Multiplier, at);
                AudioManager.Play(AudioManager.Sfx.Chime, 0.5f, 0.15f);
                ui.Sparkles(at, Color.white, 14);
                HitStop(0.05f);
                break;

            case FallingItem.Kind.Potion:
                _wideTimer = wideDuration;
                catcher.SetWide(true);
                ui.FloatingText(at, Localization.Get("big_jar"), new Color(0.55f, 1f, 0.45f), 1.2f);
                ui.Sparkles(at, new Color(0.55f, 1f, 0.45f), 12);
                AudioManager.Play(AudioManager.Sfx.Whoosh, 0.8f);
                break;

            case FallingItem.Kind.Heart:
                _lives = Mathf.Min(MaxLives, _lives + 1);
                ui.SetLives(_lives, gained: true);
                ui.FloatingText(at, Localization.Get("extra_life"), new Color(1f, 0.5f, 0.6f), 1.1f);
                AudioManager.Play(AudioManager.Sfx.Chime, 0.7f, 0f);
                break;

            case FallingItem.Kind.Bat:
                _combo = 0;
                _curseTimer = curseDuration;
                catcher.SetCursed(true);
                catcher.PlayCatch(false);
                ui.SetCursed(true);
                ui.FloatingText(at, Localization.Get("cursed"), new Color(0.75f, 0.55f, 1f), 1f);
                AudioManager.Play(AudioManager.Sfx.Whoosh, 1f, 0.2f);
                HitStop(0.06f);
                break;

            default: // Skull, Ghost
                _combo = 0;
                _lives--;
                catcher.PlayHit();
                ui.SetLives(_lives, gained: false);
                ui.Damage();
                ui.FloatingText(at, Localization.Get("ouch"), new Color(1f, 0.4f, 0.35f), 1.2f);
                AudioManager.Play(AudioManager.Sfx.Click, 1f, 0.3f);
                if (_lives <= 0) EndGame(false);
                else HitStop(0.1f);
                break;
        }

        if (Multiplier > oldMultiplier)
        {
            ui.ComboMilestone(Multiplier);
            AudioManager.Play(AudioManager.Sfx.Chime, 0.8f, 0f);
        }
        ui.SetCombo(_combo);
    }

    private void AddMoon(Vector2 at)
    {
        _moons++;
        _earned++;
        CustomizationSave.AddMoons(1);
        catcher.SetFill(Progress);
        ui.FlyMoonToBar(at, moonSprite, () => ui.SetMoons(_moons, _target));
        ui.Sparkles(at, MoonColor, 8);
        if (_moons >= _target && _state == State.Playing) EndGame(true);
    }

    private void Miss(Vector2 at)
    {
        if (_combo > 0) _combo = 0;
        ui.SetCombo(0);
        ui.FloatingText(new Vector2(at.x, -playArea.rect.height * 0.5f + 300f), Localization.Get("missed"), new Color(0.8f, 0.75f, 0.9f), 0.8f);
    }

    private void AddScore(int points, Vector2 at)
    {
        _score += points;
        ui.SetScore(_score);
        string label = Multiplier > 1 ? $"+{points}  x{Multiplier}" : $"+{points}";
        ui.FloatingText(at, label, new Color(1f, 0.83f, 0.36f), 1f);
    }

    /// <summary>Freezes the game for a split second so big hits feel heavy.</summary>
    private void HitStop(float duration)
    {
        if (_state != State.Playing) return;
        _hitStop?.Kill();
        Time.timeScale = 0.02f;
        _hitStop = DOVirtual.DelayedCall(duration, () =>
        {
            if (_state == State.Playing) Time.timeScale = 1f;
        }).SetUpdate(true).SetTarget(this);
    }

    private void TickPowerUps(float dt)
    {
        if (_curseTimer > 0f)
        {
            _curseTimer -= dt;
            if (_curseTimer <= 0f)
            {
                catcher.SetCursed(false);
                ui.SetCursed(false);
            }
        }

        if (_wideTimer > 0f)
        {
            _wideTimer -= dt;
            if (_wideTimer <= 0f) catcher.SetWide(false);
        }
    }

    // ------------------------------------------------------------------ flow

    public void Pause()
    {
        if (_state != State.Playing) return;
        _hitStop?.Kill();
        _state = State.Paused;
        catcher.InputEnabled = false;
        Time.timeScale = 0f;
        CustomizationSave.Save();
        ui.ShowPause(true);
    }

    public void Resume()
    {
        if (_state != State.Paused) return;
        ui.ShowPause(false);
        Time.timeScale = 1f;
        _state = State.Playing;
        catcher.InputEnabled = true;
    }

    private void EndGame(bool won)
    {
        _hitStop?.Kill();
        _state = State.Over;
        catcher.InputEnabled = false;
        catcher.SetCursed(false);
        ui.SetMoonRain(false);
        CustomizationSave.Save();

        int best = PlayerPrefs.GetInt(BestScoreKey, 0);
        bool newBest = _score > best;
        if (newBest)
        {
            PlayerPrefs.SetInt(BestScoreKey, _score);
            PlayerPrefs.Save();
            best = _score;
        }

        // Dramatic slow motion, then the result panel.
        Time.timeScale = 0.25f;
        DOVirtual.DelayedCall(0.7f, () =>
        {
            Time.timeScale = 0f;
            foreach (FallingItem item in _items) if (item != null) item.Despawn(false);
            _items.Clear();
            _answers.Clear();
            ui.ResolveMathSpell(null);
            ui.ShowGameOver(won, _score, best, newBest, _earned);
        }).SetUpdate(true).SetTarget(this);
    }

    public void PlayAgain(bool nextNight)
    {
        if (nextNight) Night++;
        else Night = 1;
        ui.FadeOut(() =>
        {
            Time.timeScale = 1f;
            TweenSafety.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    public void GoToMainMenu()
    {
        Night = 1;
        CustomizationSave.Save();
        ui.FadeOut(() =>
        {
            Time.timeScale = 1f;
            TweenSafety.LoadScene("MainMenu");
        });
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
    }
}
