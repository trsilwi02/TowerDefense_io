using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/BuildingType")]

public class BuildingType : ScriptableObject
{
    public string nameString;
    public Transform prefabs;
    public int cash;
}
