using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerUpgrades", menuName = "Scriptable Objects/PlayerUpgrades")]
public class PlayerUpgrades : ScriptableObject
{
    public List<float> maxThrottle;
    public List<float> handling;
    public List<float> atkRate;
    public List<float> health;
}
