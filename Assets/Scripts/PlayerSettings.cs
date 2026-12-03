using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettings", menuName = "Scriptable Objects/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    public float throttleRate;
    public float stabilizeMultiplier;
    public float atkDamage;
    public float laserSpeed;
    public GameObject laser;
    public float laserLifetime;
}
