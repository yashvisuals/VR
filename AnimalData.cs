using UnityEngine;

/// <summary>
/// ScriptableObject holding static data for one extinct animal.
/// Create via: Assets > Create > ExtinctZoo > AnimalData
/// </summary>
[CreateAssetMenu(menuName = "ExtinctZoo/AnimalData", fileName = "AnimalData")]
public class AnimalData : ScriptableObject
{
    public string animalName;
    public string era;
    public string habitat;
    [TextArea(2, 4)] public string factOne;
    [TextArea(2, 4)] public string factTwo;
    public AudioClip sound;
    public Sprite portrait;
}
