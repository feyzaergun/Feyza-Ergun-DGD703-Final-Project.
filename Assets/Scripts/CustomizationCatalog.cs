using System;
using UnityEngine;

/// <summary>
/// Everything the player can unlock in the Customize screen:
/// containers (what you catch moons with), hats, stickers and moonlight colours.
/// Prices are in moons; moons caught in the game are saved to a "moon bank".
/// </summary>
[CreateAssetMenu(menuName = "Mooncatcher/Customization Catalog")]
public class CustomizationCatalog : ScriptableObject
{
    public enum Category { Container = 0, Hat = 1, Sticker = 2, Glow = 3 }

    [Serializable]
    public class Item
    {
        public string id;
        public string nameKey;
        public int cost;
        public Sprite sprite;      // container / hat / sticker art (null for "none" and glows)
        public Sprite fillSprite;  // containers only: moonlight mask
        public Color color = Color.white; // glows: moonlight colour
        [Tooltip("Containers: where the hat sits / sticker goes, 0-1 of the jar rect.")]
        public float hatY = 1f;
        public Vector2 stickerPos = new Vector2(0.5f, 0.4f);
        public float stickerSize = 0.32f;
        public float hatSize = 0.9f;
    }

    public Item[] containers;
    public Item[] hats;
    public Item[] stickers;
    public Item[] glows;

    public Item[] Get(Category category) => category switch
    {
        Category.Container => containers,
        Category.Hat => hats,
        Category.Sticker => stickers,
        _ => glows
    };
}
