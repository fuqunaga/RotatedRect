using System;
using UnityEngine;

namespace RotatedRect
{
    /// <summary>
    /// Rect with rotation around the Z axis.
    /// - Rotation is centered at the center.
    /// - Local space normalized coordinates range from (0, 0) to (1, 1).
    /// </summary>
    [Serializable]
    public struct RotatedRect
    {
        [SerializeField] private Vector2 center;
        [SerializeField] private Vector2 size;
        [SerializeField] private float rotationZ;


        public Vector2 Center
        {
            readonly get => center;
            set => center = value;
        }

        public Vector2 Size
        {
            readonly get => size;
            set => size = value;
        }

        public float RotationZ
        {
            readonly get => rotationZ;
            set => rotationZ = value;
        }

        public readonly Vector2 InverseSize => new(
            Mathf.Approximately(size.x, 0f) ? 0f : 1f / size.x,
            Mathf.Approximately(size.y, 0f) ? 0f : 1f / size.y
        );


        public readonly Matrix4x4 NormalizedToWorldMatrix => Matrix4x4.TRS(
            center,
            Quaternion.Euler(0f, 0f, rotationZ),
            ToVector3(size, 1f)
        ) * Matrix4x4.Translate(-Vector2.one * 0.5f);


        public readonly Matrix4x4 WorldToNormalizedMatrix =>
            Matrix4x4.Translate(Vector2.one * 0.5f)
            * Matrix4x4.Scale(ToVector3(InverseSize, 1f))
            * Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, -rotationZ))
            * Matrix4x4.Translate(-center);


        public readonly Matrix4x4 LocalToWorldMatrix =>
            NormalizedToWorldMatrix
            * Matrix4x4.Scale(ToVector3(Abs(InverseSize), 1f));

        public readonly Matrix4x4 WorldToLocalMatrix => Matrix4x4.Scale(ToVector3(Abs(size), 1f)) * WorldToNormalizedMatrix;

        
        public readonly Rect WorldBoundingRect
        {
            get
            {
                Span<Vector3> points = stackalloc Vector3[]
                {
                    NormalizedToWorld(new Vector2(0f, 0f)),
                    NormalizedToWorld(new Vector2(0f, 1f)),
                    NormalizedToWorld(new Vector2(1f, 0f)),
                    NormalizedToWorld(new Vector2(1f, 1f))
                };

                var lb = points[0];
                var rt = points[0];

                foreach (var point in points[1..])
                {
                    if (point.x < lb.x) lb.x = point.x;
                    if (point.y < lb.y) lb.y = point.y;
                    if (point.x > rt.x) rt.x = point.x;
                    if (point.y > rt.y) rt.y = point.y;
                }

                return Rect.MinMaxRect(lb.x, lb.y, rt.x, rt.y);
            }
        }

        public readonly Bounds WorldBounds
        {
            get
            {
                var worldRect = WorldBoundingRect;
                return new Bounds(worldRect.center, worldRect.size);
            }
        }

        
        public RotatedRect(Vector2 worldCenter, Vector2 size, float worldRotationZ)
        {
            center = worldCenter;
            this.size = size;
            rotationZ = worldRotationZ;
        }
        
        
        public readonly Vector2 WorldToLocal(Vector2 worldPosition) => WorldToLocalMatrix.MultiplyPoint3x4(worldPosition);
        public readonly Vector2 WorldToNormalized(Vector2 worldPosition) => WorldToNormalizedMatrix.MultiplyPoint3x4(worldPosition);
        
        public readonly Vector2 LocalToWorld(Vector2 localPosition) => LocalToWorldMatrix.MultiplyPoint3x4(localPosition);
        public readonly Vector2 NormalizedToWorld(Vector2 normalizedPosition) => NormalizedToWorldMatrix.MultiplyPoint3x4(normalizedPosition);
        

        public readonly bool Contains(Vector2 worldPosition)
        {
            var localPosition = WorldToNormalized(worldPosition);
            return localPosition.x is >= 0 and <= 1 && localPosition.y is >= 0 and <= 1;
        }
        
        private static Vector2 Abs(in Vector2 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y));
        private static Vector3 ToVector3(in Vector2 v, float z) => new(v.x, v.y, z);
    }
}