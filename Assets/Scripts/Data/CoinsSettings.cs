//using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CoinsSettings", menuName = "Settings/CoinsSettings")]
public class CoinsSettings : ScriptableObject
{
    public List<Coins> coinsList = new List<Coins>();

    [Serializable]
    public struct Coins
    {
        public Vector3 position;
        public int index;
    }
}