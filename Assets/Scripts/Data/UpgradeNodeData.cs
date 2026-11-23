using System.Collections.Generic;
using UnityEngine;

public enum UpgradeBranch { Propagacion, Impacto, Resiliencia }
public enum BiomeAdaptation { None, Costa, Sierra, Selva }

/// <summary>Nodo del árbol de mejoras de QUIPU-0.</summary>
[CreateAssetMenu(fileName = "Upgrade_", menuName = "QUIPU-0/Upgrade Node Data")]
public class UpgradeNodeData : ScriptableObject
{
    public string upgradeId;
    public string title;
    [TextArea] public string description;
    public UpgradeBranch branch;

    [Header("Coste")]
    public int codePointCost;
    [Tooltip("Puntos devueltos al hacer Devolve (solo Impacto).")]
    public int devolveRefund;
    [Tooltip("Solo Impacto: puede mutar pasivamente mejorando su efecto.")]
    public bool canMutatePassively;

    [Header("Propagación")]
    public float digitalSpreadBonus;
    public float wordOfMouthBonus;
    public float riverSpreadBonus;

    [Header("Impacto")]
    public float ecoRecoveryRateBonus;
    public float infraDismantleRateBonus;

    [Header("Riesgo")]
    public float visibilityIncrease;
    [Tooltip("1 = neutro. >1 en nodos que atacan Clústeres IA.")]
    public float ecnAlertMultiplier = 1f;

    [Header("Resiliencia")]
    public float firewallBypassBonus;
    public float bonoResistanceBonus;
    public BiomeAdaptation biomeAdaptation = BiomeAdaptation.None;

    [Header("Árbol")]
    public Sprite icon;
    public List<string> requiredUpgradeIds = new List<string>();
    public Vector2 treePosition;
}

