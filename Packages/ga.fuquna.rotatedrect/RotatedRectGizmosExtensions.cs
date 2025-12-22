using UnityEngine;

namespace RotatedRectLibrary
{
    public static class RotatedRectGizmosExtensions
    {
        public static void DrawGizmos(this in RotatedRect rotatedRect)
        {
            var matrix = Gizmos.matrix;
            
            Gizmos.matrix = rotatedRect.NormalizedToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.one * 0.5f, Vector2.one);
            Gizmos.matrix = matrix;
        }
    }
}