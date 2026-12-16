using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelPackSO", menuName = "Scriptable Objects/LevelPackSO")]
public class LevelPackSO : ScriptableObject
{
    public bool defaultPack;
    public int packPrice;
    public Texture packTex;
    public string packDescription = "X Pack\nX Levels\n$XXX\nReward: $$$";
    public List<RoomSO> packRooms;
    public int tutorialLevels;
}
