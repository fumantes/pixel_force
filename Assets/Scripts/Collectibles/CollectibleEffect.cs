using UnityEngine;

public abstract class CollectibleEffect : ScriptableObject
{
    public abstract bool Collect(GameObject outro, int value);
}