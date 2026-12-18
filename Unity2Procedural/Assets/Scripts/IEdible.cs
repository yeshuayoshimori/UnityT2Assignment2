using UnityEngine;

public interface IEdible
{
    Vector3 Position { get; }

    bool IsAvailable { get; }

    float Consume();
}

public static class Edible
{
    public static bool IsValid(IEdible edible)
    {
        if (edible is Object unityObject)
            return unityObject != null && edible.IsAvailable;

        return edible != null && edible.IsAvailable;
    }
}
