
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/BuildingList")]
public class BuildingList : ScriptableObject
{
    public List<BuildingType> buildingList;
}
