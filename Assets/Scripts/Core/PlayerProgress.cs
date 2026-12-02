using UnityEngine;

/// <summary>Progreso persistente del jugador: experiencia (XP), nivel, rango y récords guardados en PlayerPrefs.</summary>
public static class PlayerProgress
{
    const string KeyXP = "PERU2030_TotalXP";
    const string KeyBestRec = "PERU2030_BestRecovery";
    const string KeyBestReg = "PERU2030_BestRegions";
    const string KeyBestDays = "PERU2030_FastestVictoryDays";
    const string KeyGames = "PERU2030_GamesPlayed";
    const string KeyWins = "PERU2030_Victories";
    const int XpPerLevel = 250;

    static readonly string[] Ranks =
    {
        "Semilla Costera", "Brote Andino", "Guardabosque", "Tejedor de Cuencas",
        "Restaurador Nacional", "Guardián del Perú 2030"
    };

    public static int TotalXP => PlayerPrefs.GetInt(KeyXP, 0);
    public static int Level => 1 + TotalXP / XpPerLevel;
    public static int CurrentLevelXP => TotalXP % XpPerLevel;
    public static float LevelProgressPercent => (CurrentLevelXP / (float)XpPerLevel) * 100f;
    public static string RankTitle => Ranks[Mathf.Clamp(Level - 1, 0, Ranks.Length - 1)];

    public static float BestRecoveryPercent => PlayerPrefs.GetFloat(KeyBestRec, 0f);
    public static int BestRegionsRecovered => PlayerPrefs.GetInt(KeyBestReg, 0);
    public static int FastestVictoryDays => PlayerPrefs.GetInt(KeyBestDays, 0);
    public static int GamesPlayed => PlayerPrefs.GetInt(KeyGames, 0);
    public static int Victories => PlayerPrefs.GetInt(KeyWins, 0);

    /// <summary>Calcula XP ganada según progreso y victoria, actualiza récords y guarda en disco.</summary>
    public static int RecordRun(float recoveryPercent, int regionsRecovered, int daysElapsed, bool won)
    {
        if (daysElapsed <= 0 && recoveryPercent < 0.1f && !won) return 0;

        int gained = Mathf.RoundToInt(recoveryPercent * 2.5f) + regionsRecovered * 12 + Mathf.Min(80, daysElapsed / 3);
        if (won) gained += 300;
        gained = Mathf.Max(5, gained);

        PlayerPrefs.SetInt(KeyXP, TotalXP + gained);
        PlayerPrefs.SetInt(KeyGames, GamesPlayed + 1);

        if (recoveryPercent > BestRecoveryPercent) PlayerPrefs.SetFloat(KeyBestRec, recoveryPercent);
        if (regionsRecovered > BestRegionsRecovered) PlayerPrefs.SetInt(KeyBestReg, regionsRecovered);

        if (won)
        {
            PlayerPrefs.SetInt(KeyWins, Victories + 1);
            int prevBest = FastestVictoryDays;
            if (prevBest <= 0 || (daysElapsed > 0 && daysElapsed < prevBest))
                PlayerPrefs.SetInt(KeyBestDays, daysElapsed);
        }

        PlayerPrefs.Save();
        return gained;
    }
}

