using UnityEngine;

[CreateAssetMenu(fileName = "Powerup", menuName = "PowerupSO")]
public class PowerupSO : ScriptableObject
{
    public enum PowerupTypeEnum { Speed_Boost, Rotate_Boost }
    [SerializeField] public string PowerupType;
    [SerializeField] public PowerupTypeEnum powerupTypeEnum;
    [SerializeField] public float BoostMultiplier = 1.5f;
    [SerializeField] public float time = 5f;
}
