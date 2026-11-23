using System;

/// <summary>Estado mutable de una región durante la partida.</summary>
[Serializable]
public class RegionRuntimeState
{
    public string regionId;
    public RegionData data;

    public float awarenessPercent;   // 0-100
    public float dismantledPercent;  // 0-100
    public bool isReached;
    public bool isFirewallActive;
    public float bonoActiveTimer;    // días restantes de freno por Bono Progreso
    public bool hasTriggeredRiverMilestone;
    public bool hasTriggeredInfraMilestone;
    public bool airportBlockaded;

    public RegionRuntimeState(RegionData data)
    {
        this.data = data;
        regionId = data.regionId;
    }
}

