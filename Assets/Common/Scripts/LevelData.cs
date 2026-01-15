using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Connect.Common
{
    [CreateAssetMenu(fileName = "Level", menuName = "SO/Level")]
    public class LevelData : ScriptableObject
    {
        public string LevelName;
        public List<Edge> Edges;
    }

    [System.Serializable]
    public struct Edge
    {
        public List<Vector2Int> Points;

        public Vector2Int StartPoint => Points is { Count: > 0 } ? Points.First() : new Vector2Int(-1, -1);

        public Vector2Int EndPoint => Points is { Count: > 0 } ? Points.Last() : new Vector2Int(-1, -1);
    }
}

