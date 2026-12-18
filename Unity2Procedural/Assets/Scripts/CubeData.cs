using UnityEngine;

public class CubeData : MonoBehaviour
{
    public enum Type { Land, Water }

    [SerializeField] private Vector3Int gridPosition;
    [SerializeField] private Type terrainType;

    public Vector3Int GridPosition => gridPosition;
    public Type TerrainType => terrainType;

    public void Init(Vector3Int position, Type type)
    {
        gridPosition = position;
        terrainType = type;
    }
}
