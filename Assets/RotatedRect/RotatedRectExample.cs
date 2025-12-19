using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RotatedRect.Example
{
    public class RotatedRectExample : MonoBehaviour
    {
        public RotatedRect rotatedRect = new RotatedRect(
            worldCenter: new Vector2(0f, 0f),
            size: new Vector2(2f, 1f),
            worldRotationZ: 30f
        );
        
        public List<Vector2> normalizedPoints = new()
        {
            Vector2.one * 0.5f
        };
        
        public List<Vector2> localPoints = new()
        {
            Vector2.one
        };
        
        public List<Vector2> worldPoints = new()
        {
            Vector2.one
        };
        
        public float pointGizmosSize = 0.05f;
        
        private void OnDrawGizmos()
        {
            DrawGizmosRotatedRect();
            DrawGizmosNormalizedPoints();
            DrawGizmosLocalPoints();
            DrawGizmosWorldPoints();
        }


        private void DrawGizmosRotatedRect()
        {
            rotatedRect.DrawGizmos();

            var leftBottomNormalized = Vector2.zero;
            var leftBottom = rotatedRect.NormalizedToWorld(leftBottomNormalized);
            Handles.Label(leftBottom, $"{leftBottomNormalized}\nWorld{leftBottom}");
            
            var rightTopNormalized = Vector2.one;;
            var rightTop = rotatedRect.NormalizedToWorld(rightTopNormalized);
            Handles.Label(rightTop, $"{rightTopNormalized}\nWorld{rightTop}");
        }
        
        private void DrawGizmosNormalizedPoints()
        {
            Gizmos.color = Color.red;
            foreach(var point in normalizedPoints)
            {
                var worldPoint = rotatedRect.NormalizedToWorld(point);
                
                Gizmos.DrawSphere(worldPoint, pointGizmosSize);
                
                Handles.Label(worldPoint, $"Normalized{point}\nWorld{worldPoint}");
            }
        }
        
        private void DrawGizmosLocalPoints()
        {
            Gizmos.color = Color.green;
            foreach(var point in localPoints)
            {
                var worldPoint = rotatedRect.LocalToWorld(point);
                
                Gizmos.DrawSphere(worldPoint, pointGizmosSize);
                
                Handles.Label(worldPoint, $"Local{point}\nWorld{worldPoint}");
            }
        }
        
        
        private void DrawGizmosWorldPoints()
        {
            Gizmos.color = Color.blue;
            foreach(var point in worldPoints)
            {
                Gizmos.DrawSphere(point, pointGizmosSize);
                
                var localPoint = rotatedRect.WorldToLocal(point);
                var normalizedPoint = rotatedRect.WorldToNormalized(point);
                Handles.Label(point, $"World{point}\nNormalized{normalizedPoint}\nLocal{localPoint}");
            }
            
        }
    }
}