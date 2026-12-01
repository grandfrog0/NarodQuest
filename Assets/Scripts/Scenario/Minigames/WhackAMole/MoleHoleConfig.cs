using UnityEngine;

[CreateAssetMenu(fileName = "NewMoleHoleConfig", menuName = "SO/Minigames/Mole Hole/Mole Hole Config")]
public class MoleHoleConfig : ScriptableObject
{
    [field: SerializeField] public Vector2 HolePeriodRange { get; private set; }
    [field: SerializeField] public Vector2 MolePeriodRange { get; private set; }
    [field: SerializeField] public Vector2 CoveredPeriodRange { get; private set; }
    [field: SerializeField, Range(0f, 1f)] public float CoverProbability { get; private set; }
}