using System;
using UnityEngine;

namespace RotatedRectLibrary
{
    /// <summary>
    /// Rect with rotation around the Z axis.
    /// - Rotation is centered at the min.
    /// - Local space normalized coordinates range from (0, 0) to (1, 1).
    /// </summary>
    [Serializable]
    public struct RotatedRect
    {
        [SerializeField] private Vector2 min;
        [SerializeField] private Vector2 size;
        [SerializeField] private float rotationZ;

        public Vector2 Min
        {
            readonly get => min;
            set => min = value;
        }

        public Vector2 Max
        {
            readonly get => NormalizedToWorld(Vector2.one);
            set
            {
                var localMax = WorldToLocal(value);
                size = localMax;
            }
        }

        public Vector2 Position
        {
            readonly get => Min;
            set => Min = value;
        }
        
        public Vector2 Center 
        {
            readonly get => NormalizedToWorld(Vector2.one * 0.5f);
            set => min += value - Center;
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
            Min,
            Quaternion.Euler(0f, 0f, rotationZ),
            ToVector3(size, 1f)
        );

        public readonly Matrix4x4 WorldToNormalizedMatrix =>
            Matrix4x4.Scale(ToVector3(InverseSize, 1f))
            * Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, -rotationZ))
            * Matrix4x4.Translate(-Min);
        
        public readonly Matrix4x4 LocalToWorldMatrix => Matrix4x4.TRS(
            Min,
            Quaternion.Euler(0f, 0f, rotationZ),
            ToVector3(Sign(size), 1f)
        );

        public readonly Matrix4x4 WorldToLocalMatrix => Matrix4x4.Scale(ToVector3(Sign(size), 1f))
                                                        * Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, -rotationZ))
                                                        * Matrix4x4.Translate(-Min);

        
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
        
        
        public RotatedRect(Vector2 position, Vector2 size, float rotationZ)
        {
            min = position;
            this.size = size;
            this.rotationZ = rotationZ;
        }

        public RotatedRect(in RotatedRect rotatedRect)
        {
            min = rotatedRect.min;
            size = rotatedRect.size;
            rotationZ = rotatedRect.rotationZ;
        }

        
        public readonly Vector2 WorldToLocal(Vector2 worldPosition) => WorldToLocalMatrix.MultiplyPoint3x4(worldPosition);
        public readonly Vector2 WorldToNormalized(Vector2 worldPosition) => WorldToNormalizedMatrix.MultiplyPoint3x4(worldPosition);
        
        public readonly Vector2 LocalToWorld(Vector2 localPosition) => LocalToWorldMatrix.MultiplyPoint3x4(localPosition);
        public readonly Vector2 NormalizedToWorld(Vector2 normalizedPosition) => NormalizedToWorldMatrix.MultiplyPoint3x4(normalizedPosition);


        public readonly RotatedRect LocalToWorld(in RotatedRect localRotatedRect)
        {
            var localRotationZ = localRotatedRect.RotationZ;
            var worldSize = localRotatedRect.Size;
            if (Size.x < 0f)
            {
                localRotationZ =  -localRotationZ;
                worldSize.x = -worldSize.x;
            }
            if (Size.y < 0f)
            {
                localRotationZ = -localRotationZ;
                worldSize.y = -worldSize.y;
            }
            
            var worldMin = LocalToWorldMatrix.MultiplyPoint3x4(localRotatedRect.Min);
            var worldRotationZ = localRotationZ + rotationZ;

            return new RotatedRect(worldMin, worldSize, worldRotationZ);
        }
        
        public readonly RotatedRect WorldToLocal(in RotatedRect worldRotatedRect)
        {
            var worldRotationZ = worldRotatedRect.RotationZ;
            var localSize = worldRotatedRect.Size;
            if (Size.x < 0f)
            {
                worldRotationZ =  -worldRotationZ;
                localSize.x = -localSize.x;
            }
            if (Size.y < 0f)
            {
                worldRotationZ = -worldRotationZ;
                localSize.y = -localSize.y;
            }
            
            var localMin = WorldToLocalMatrix.MultiplyPoint3x4(worldRotatedRect.Min);
            var localRotationZ = worldRotationZ - rotationZ;

            return new RotatedRect(localMin, localSize, localRotationZ);
        }
        

        public readonly bool Contains(Vector2 worldPosition)
        {
            var localPosition = WorldToNormalized(worldPosition);
            return localPosition.x is >= 0 and <= 1 && localPosition.y is >= 0 and <= 1;
        }
        
        
        public static implicit operator RotatedRect(Rect rect) => new(rect.position, rect.size, 0f);
        
        
        private static Vector2 Abs(in Vector2 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y));
        private static Vector2 Sign(in Vector2 v) => new(Mathf.Sign(v.x), Mathf.Sign(v.y));
        private static Vector3 ToVector3(in Vector2 v, float z) => new(v.x, v.y, z);
        
    }
}