using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Collections;

[CreateAssetMenu(fileName = "FairyData", menuName = "Scriptable Objects/FairyData")]
public class FairyData : ScriptableObject
{
    public FairyTypes FairyType;
    public bool Locked;
    public int STR;
    public int DEX;
    public int INT;
    public int LUK;
    public int slotCount;
    public List<Tuple<int, int>> FindItems = new List<Tuple<int, int>>(); //아이템ID, 개수


    public void PrintFindItems()
    {
        for (int i = 0; i < FindItems.Count; i++)
        {
            Debug.Log(ItemManager.instance.itemDatas[FindItems[i].Item1].ItemName + " " + FindItems[i].Item2 + "개");
        }
    }

    public Color FairyColor()
    {
        switch (FairyType)
        {
            case FairyTypes.Frigg:
                return new Color(132f / 255f, 109f / 255f, 67f / 255f);
            case FairyTypes.Nanna:
                return new Color(91f / 255f, 127f / 255f, 70f / 255f);
            case FairyTypes.Njord:
                return new Color(54f / 255f, 76f / 255f, 141f / 255f);
            default:
                return Color.black;
        }
    }
}
