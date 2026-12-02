using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum UIButtonSoundKind { DefaultClick, SpeedOrTab, PanelOpen, PanelClose, Back, Silent }

/// <summary>Reproduce automáticamente hover y clic en cualquier Button de la UI sin duplicar listeners.</summary>
[RequireComponent(typeof(Button))]
public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public UIButtonSoundKind clickKind = UIButtonSoundKind.DefaultClick;
    Button btn;

    void Awake() => btn = GetComponent<Button>();

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (btn != null && !btn.interactable) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHover();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance == null) return;
        if (btn != null && !btn.interactable)
        {
            if (clickKind != UIButtonSoundKind.Silent) AudioManager.Instance.PlayError();
            return;
        }
        switch (clickKind)
        {
            case UIButtonSoundKind.DefaultClick: AudioManager.Instance.PlayClick(); break;
            case UIButtonSoundKind.SpeedOrTab: AudioManager.Instance.PlaySpeedToggle(); break;
            case UIButtonSoundKind.PanelOpen: AudioManager.Instance.PlayPanelOpen(); break;
            case UIButtonSoundKind.PanelClose: AudioManager.Instance.PlayPanelClose(); break;
            case UIButtonSoundKind.Back: AudioManager.Instance.PlayBack(); break;
            case UIButtonSoundKind.Silent: break;
        }
    }
}

