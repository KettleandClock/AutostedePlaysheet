using UnityEngine;

public class Autostede : MonoBehaviour
{
    public string name;
    public AutoSocial social;
    public AutoCollective collective;
    public AutoFrame frame;
    public AutoStyle frameStyle;
    public AutoSize size;
    public AutoModule moduleOne;
    public AutoStyle moduleOneStyle;
    public AutoModule moduleTwo;
    public AutoStyle moduleTwoStyle;
    public int power;
    public int handling;
    public int precision;
    public int maxCharge;
    public int currCharge;

}

public enum AutoSize
{
    small,
    large
}
[System.Serializable]
public class AutoStyle
{
    public string name;
    public string prompt;
}

[System.Serializable]
public class AutoFrame
{
    public string name;
    public string defaultAnimal;
    public string description;
    public string ability;
}
[System.Serializable]
public class AutoModule
{
    public string name;
    public int baseDmg;
    public string specDmg;
    public string abilityDesc;
    public string abilityMech;
}
[System.Serializable]
public class AutoSocial
{
    public string dynamic;
    public string prompt;
}
[System.Serializable]
public class AutoCollective
{
    public string name;
    public string prompt;
}
