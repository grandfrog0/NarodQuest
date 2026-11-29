using System;
using UnityEngine;
using Zenject;

public class PlayerLocationHandler : MonoBehaviour, ILocationRelative
{
    public event Action<Location> OnChanged;
    
    private LocationsContainer _locationsContainer;
    private LocationRelativeObject _player;

    public Location Location
    {
        get => _player.Location;
        set
        {
            _player.Location = value;
            OnChanged?.Invoke(_player.Location);
        }
    }

    [Inject]
    private void Construct(LocationsContainer locationsContainer, Location defaultLocation, GameObject player)
    {
        _locationsContainer = locationsContainer;

        _player = player.GetComponent<LocationRelativeObject>();
        _player.Location = defaultLocation;
    }

    public void SetById(string id)
    {
        Location = _locationsContainer.GetById(id);
    }
    public string GetId()
    {
        return Location?.Id ?? "Default";
    }
}