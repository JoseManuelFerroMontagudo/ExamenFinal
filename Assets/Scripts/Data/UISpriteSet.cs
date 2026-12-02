using UnityEngine;

/// <summary>Sprites de la interfaz (barras, botones, hexágonos, ventanas). Cambia aquí tus assets definitivos.</summary>
[CreateAssetMenu(fileName = "UISpriteSet", menuName = "QUIPU-0/UI Sprite Set")]
public class UISpriteSet : ScriptableObject
{
    [Header("Barras de progreso")]
    public Sprite barTrack;
    public Sprite barFillBlue;
    public Sprite barFillGreen;
    public Sprite barFillGold;
    public Sprite barFillRed;

    [Header("Botones circulares")]
    public Sprite circleBacking;
    public Sprite btnPause;
    public Sprite btnPlay;
    public Sprite btnFast;
    public Sprite btnFaster;
    public Sprite btnGear;
    public Sprite btnRestart;

    [Header("Hexágonos del árbol")]
    public Sprite hexLocked;
    public Sprite hexAvailable;
    public Sprite hexEvolvedGreen;
    public Sprite hexEvolvedGold;
    public Sprite hexHalo;
    public Sprite hexBig;
    public Sprite hexAlert;

    [Header("Ventanas / fondos")]
    public Sprite windowPanel;
    public Sprite windowHeader;
    public Sprite windowButton;
    public Sprite windowButtonPressed;
    public Sprite treeBackground;
    public Sprite mainMenuBg;
    public Sprite popupNatureIcon;
    public Sprite popupAlertIcon;
}

