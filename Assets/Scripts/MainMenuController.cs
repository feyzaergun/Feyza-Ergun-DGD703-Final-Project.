using UnityEngine;
using DG.Tweening;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private float buttonDelay = 0.18f;

    public void OpenSettings()
    {
        DOVirtual.DelayedCall(buttonDelay, () => settingsPanel.SetActive(true));
    }

    public void CloseSettings()
    {
        DOVirtual.DelayedCall(buttonDelay, () => settingsPanel.SetActive(false));
    }
}