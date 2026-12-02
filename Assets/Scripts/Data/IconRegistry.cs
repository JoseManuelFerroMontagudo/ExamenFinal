using UnityEngine;

/// <summary>Registro único de íconos y sprites de burbujas (6 tipos + 6 estados).</summary>
[CreateAssetMenu(fileName = "IconRegistry", menuName = "QUIPU-0/Icon Registry")]
public class IconRegistry : ScriptableObject
{
    [Header("Burbujas del mapa (6 tipos - Bubbles_Types / burbujas1)")]
    public Sprite bubbleSpreadSprite;          // 0: Verde hoja (Contagio)
    public Sprite bubbleRiverMilestoneSprite;  // 1: Turquesa agua (Hito Cuenca/Río)
    public Sprite bubbleInfraMilestoneSprite;  // 2: Dorado engranaje (Hito Infraestructura)
    public Sprite bubbleMutationSprite;        // 3: Lima ADN (Mutación)
    public Sprite bubbleBonoSprite;            // 4: Azul escudo (Bono Progreso SINI)
    public Sprite bubbleECNPlaneSprite;        // 5: Rojo avión (Avión ECN)
    public Sprite bubbleMilestoneSprite;       // Fallback / compatibilidad

    [Header("Estados y estallido de burbuja (Bubbles_States / Burbujas2)")]
    public Sprite stateNormal;
    public Sprite stateHover;
    public Sprite stateUrgent;
    public Sprite popFrame1;
    public Sprite popFrame2;
    public Sprite popFrame3;

    [Header("Íconos de infraestructura")]
    public Sprite mineIcon;
    public Sprite oilIcon;
    public Sprite aiClusterIcon;
    public Sprite airportIcon;
    public Sprite firewallIcon;
    public Sprite ecnRadarIcon;

    public Sprite GetBubbleSprite(BubbleType type)
    {
        switch (type)
        {
            case BubbleType.Spread: return bubbleSpreadSprite;
            case BubbleType.RiverMilestone: return bubbleRiverMilestoneSprite != null ? bubbleRiverMilestoneSprite : bubbleMilestoneSprite;
            case BubbleType.InfraMilestone: return bubbleInfraMilestoneSprite != null ? bubbleInfraMilestoneSprite : bubbleMilestoneSprite;
            case BubbleType.Mutation: return bubbleMutationSprite != null ? bubbleMutationSprite : bubbleSpreadSprite;
            case BubbleType.BonoSINI: return bubbleBonoSprite;
            default: return bubbleECNPlaneSprite;
        }
    }
}
