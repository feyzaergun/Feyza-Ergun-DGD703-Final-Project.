using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>One square in the Customize grid: item icon, lock + price, equipped tick.</summary>
public class CustomizeSlot : MonoBehaviour
{
    public Button button;
    public Image background;
    public Image icon;
    public GameObject lockGroup;
    public TextMeshProUGUI costText;
    public Image check;
}
