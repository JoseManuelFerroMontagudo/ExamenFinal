using UnityEngine;

/// <summary>Registro único de íconos. Cambia aquí los sprites y todo el juego los usa.</summary>
[CreateAssetMenu(fileName = "IconRegistry", menuName = "QUIPU-0/Icon Registry")]
public class IconRegistry : ScriptableObject
{
    [Header("Burbujas del mapa")]
    public Sprite bubbleSpreadSprite;     // Verde: Contagio
    public Sprite bubbleMilestoneSprite;  // Dorado: Hito ecológico/industrial
    public Sprite bubbleBonoSprite;       // Azul: Bono Progreso SINI
    public Sprite bubbleECNPlaneSprite;   // Rojo: Avión ECN

    [Header("Íconos de infraestructura")]
    public Sprite mineIcon;
    public Sprite oilIcon;
    public Sprite aiClusterIcon;
    public Sprite airportIcon;
    public Sprite firewallIcon;

    public Sprite GetBubbleSprite(BubbleType type)
    {
        switch (type)
        {
            case BubbleType.Spread: return bubbleSpreadSprite;
            case BubbleType.Milestone: return bubbleMilestoneSprite;
            case BubbleType.BonoSINI: return bubbleBonoSprite;
            default: return bubbleECNPlaneSprite;
        }
    }
}

