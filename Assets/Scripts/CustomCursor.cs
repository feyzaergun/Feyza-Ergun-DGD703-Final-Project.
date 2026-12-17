using UnityEngine;

/// <summary>Replaces the system cursor with the spooky pointer from the UI kit.</summary>
public class CustomCursor : MonoBehaviour
{
    [SerializeField] private Texture2D cursorTexture;
    [SerializeField] private Vector2 hotspot = new Vector2(2f, 2f);

    private void Start()
    {
        if (cursorTexture != null)
            Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
    }
}
