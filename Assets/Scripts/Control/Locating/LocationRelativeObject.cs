using UnityEngine;

public class LocationRelativeObject : MonoBehaviour, ILocationRelative
{
    [field: SerializeField] public Location Location { get; set; }
}
