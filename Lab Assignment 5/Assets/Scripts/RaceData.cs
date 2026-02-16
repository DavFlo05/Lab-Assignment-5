public struct RaceData
{
    public RaceType race;
    public int hpPerLevel;

    public RaceData(RaceType r, int bonus)
    {
        race = r;
        hpPerLevel = bonus;
    }
}

public struct FeatData
{
    public bool tough;
    public bool stout;

    public FeatData(bool t, bool s)
    {
        tough = t;
        stout = s;
    }

    public int Bonus()
    {
        int b = 0;
        if (tough) b += 2;
        if (stout) b += 1;
        return b;
    }
}
