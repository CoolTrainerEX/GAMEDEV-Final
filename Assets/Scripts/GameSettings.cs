using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Scriptable Objects/GameSettings")]
public class GameSettings : ScriptableObject
{
    public float goal;
    public Bounds bounds;
    public float collisionDamageMultiplier;
    public int rockPopulation;
    public float rockMaxSpeed;
    public float rockMinHealth;
    public float rockMaxHealth;
    public float rockLootMultiplier;
    public GameObject explosion;
    public GameObject rock;
    public List<Mesh> rocks;
}
