using System.Collections.Generic;
using UnityEngine;

public enum BiomeType { Costa, Sierra, Selva }

/// <summary>Datos estáticos de un departamento del Perú. regionId = nombre de archivo en Assets/Sprites/map/.</summary>
[CreateAssetMenu(fileName = "Region_", menuName = "QUIPU-0/Region Data")]
public class RegionData : ScriptableObject
{
    public string regionId;
    public string displayName;
    public BiomeType biome;
    public long population;

    [Range(0.1f, 1f)] public float digitalConnectivity = 0.5f;

    public bool hasMine;
    public bool hasOil;
    public bool hasAICluster;
    public bool hasAirport;

    public List<string> neighborRegionIds = new List<string>();

    [Tooltip("Coordenadas 0..1 (x = lon, y = lat; 0,0 = suroeste) dentro del rectángulo de Perú. Fallback de posición.")]
    public Vector2 normalizedGeoPos = new Vector2(0.5f, 0.5f);

    public bool HasExtractiveInfrastructure => hasMine || hasOil || hasAICluster;
}

