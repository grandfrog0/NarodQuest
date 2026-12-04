
using System;
using UnityEngine;

public interface IPlaceableItem
{
    event Action<ItemSurface> OnSurfaceChanged;
    int Id { get; }
    void SetSurface(ItemSurface surface, Transform parent);
    void ResetSurface();
}
