using UnityEngine;

public class HPManager : MonoBehaviour
{
    public string characterName;
    [Range(1, 20)] public int level = 1;
    public int conScore = 10;

    public RaceType race;
    public ClassType characterClass;

    public bool tough;
    public bool stout;
    public bool averaged = true;

    public int calculatedHP;
    public string summaryText;

    void Start()
    {
        RaceData raceData = GetRace(race);
        FeatData feats = new FeatData(tough, stout);

        CharacterBase character = CreateCharacter(characterClass, level, conScore, raceData, feats);

        calculatedHP = character.CalculateHP(averaged);

        string featText =
            tough && stout ? "has Tough and Stout feat" :
            tough ? "has Tough feat" :
            stout ? "has Stout feat" :
            "has no Tough or Stout feat";

        summaryText =
            "My character " + characterName +
            " is a level " + level + " " + race + " " + characterClass +
            " with a CON score of " + conScore +
            " and " + featText +
            ". HP mode: " + (averaged ? "Averaged" : "Rolled") +
            ". Total HP = " + calculatedHP;

        Debug.Log(summaryText);
    }

    CharacterBase CreateCharacter(ClassType type, int lvl, int con, RaceData race, FeatData feats)
    {
        switch (type)
        {
            case ClassType.Barbarian: return new D12Class(lvl, con, race, feats);
            case ClassType.Fighter:
            case ClassType.Paladin:
            case ClassType.Ranger: return new D10Class(lvl, con, race, feats);
            case ClassType.Sorcerer:
            case ClassType.Wizard: return new D6Class(lvl, con, race, feats);
            default: return new D8Class(lvl, con, race, feats);
        }
    }

    RaceData GetRace(RaceType race)
    {
        switch (race)
        {
            case RaceType.Dwarf: return new RaceData(race, 2);
            case RaceType.Orc:
            case RaceType.Goliath: return new RaceData(race, 1);
            default: return new RaceData(race, 0);
        }
    }
}

public enum RaceType
{
    Aasimar, Dragonborn, Dwarf, Elf, Gnome, Goliath, Halfling, Human, Orc, Tiefling
}

public enum ClassType
{
    Artificer, Barbarian, Bard, Cleric, Druid, Fighter, Monk, Paladin, Ranger, Rogue, Sorcerer, Warlock, Wizard
}