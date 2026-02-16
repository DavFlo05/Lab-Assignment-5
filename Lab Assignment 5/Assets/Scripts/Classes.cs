using UnityEngine;

public class CharacterBase
{
    protected int hitDie;
    protected int level;
    protected int conScore;
    protected RaceData race;
    protected FeatData feats;

    public CharacterBase(int lvl, int con, RaceData r, FeatData f)
    {
        level = Mathf.Clamp(lvl, 1, 20);
        conScore = con;
        race = r;
        feats = f;
    }

    public virtual int CalculateHP(bool averaged)
    {
        int conMod = Mathf.FloorToInt((conScore - 10) / 2f);
        int totalHP = hitDie + conMod;

        for (int i = 2; i <= level; i++)
        {
            int roll = averaged ? Mathf.CeilToInt(hitDie / 2f + 0.5f) : Random.Range(1, hitDie + 1);
            totalHP += roll + conMod;
        }

        totalHP += (race.hpPerLevel + feats.Bonus()) * level;
        return Mathf.Max(totalHP, 1);
    }
}

public class D12Class : CharacterBase
{
    public D12Class(int l, int c, RaceData r, FeatData f) : base(l, c, r, f) { hitDie = 12; }
}

public class D10Class : CharacterBase
{
    public D10Class(int l, int c, RaceData r, FeatData f) : base(l, c, r, f) { hitDie = 10; }
}

public class D8Class : CharacterBase
{
    public D8Class(int l, int c, RaceData r, FeatData f) : base(l, c, r, f) { hitDie = 8; }
}

public class D6Class : CharacterBase
{
    public D6Class(int l, int c, RaceData r, FeatData f) : base(l, c, r, f) { hitDie = 6; }
}