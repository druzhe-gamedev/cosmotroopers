using System;
using CodeBase.Core.Mathematics;
using UnityEngine;
using Vector2Int = UnityEngine.Vector2Int;

namespace CodeBase.Application.Grid
{
    public static class GridHelper
    {
        public static float GridToWorldRatio => 1;

        public static Vector2Int ToGridPosition(Vector3 position) => new(
            (int)Math.Ceiling(position.x * GridToWorldRatio),
            (int)Math.Ceiling(position.z * GridToWorldRatio)
        );

        public static CodeBase.Core.Mathematics.Vector2Int ToGridVector2Int(this Vector2Int vector) =>
            new(vector.x, vector.y);
    }
}