
using System;
using UnityEngine;

public interface IItem
{
    int Id { get; } 
    void SetParent(Transform parent);
}
