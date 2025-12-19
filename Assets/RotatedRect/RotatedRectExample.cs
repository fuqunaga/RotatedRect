using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RotatedRect.Example
{
    public class RotatedRectExample : MonoBehaviour
    {
        public RotatedRect rotatedRect = new()
        {
            Size = new Vector2(2f, 1f),
            RotationZ = 10f
        };
        
        
        public RotatedRect localRotatedRect = new()
        {
            Size = new Vector2(0.5f, 0.3f),
            RotationZ = 10f
        };
        
        public RotatedRect worldToLocalRotatedRect = new()
        {
            Size = new Vector2(0.5f, 0.3f),
            RotationZ = 10f
        };
        
        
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
            DrawGizmosRotatedRect(rotatedRect, Color.white);
            DrawGizmosLocalRotatedRect();
            DrawGizmosWorldToLocalRotatedRect();
            DrawGizmosNormalizedPoints();
            DrawGizmosLocalPoints();
            DrawGizmosWorldPoints();
        }

        private void DrawGizmosLocalRotatedRect()
        {
            DrawGizmosRotatedRect(
                rotatedRect.LocalToWorld(localRotatedRect),
                Color.darkGreen,
                drawCenter: true);
        }

        private void DrawGizmosWorldToLocalRotatedRect()
        {
            var color = Color.steelBlue;
            Gizmos.color = color;
            var style = new GUIStyle
            {
                normal =
                {
                    textColor = color
                }
            };

            worldToLocalRotatedRect.DrawGizmos();
            
            var local = rotatedRect.WorldToLocal(worldToLocalRotatedRect);

            var min = worldToLocalRotatedRect.Min;
            Handles.Label(min, $"{Vector2.zero}\nLocal{local.Min}", style);
            
            var max = worldToLocalRotatedRect.Max;
            Handles.Label(max, $"{Vector2.one}\nLocal{local.Max}", style);
            
            var center = worldToLocalRotatedRect.Center;
            Handles.Label(center, $"Local{local.Center}\nLocalSize{local.Size}\nLocalRotationZ({local.RotationZ})", style);
        }

        

        private static void DrawGizmosRotatedRect(in RotatedRect target, in Color color, bool drawCenter = false)
        {
            Gizmos.color = color;
            var style = new GUIStyle
            {
                normal =
                {
                    textColor = color
                }
            };

            target.DrawGizmos();
            
            var min = target.Min;
            Handles.Label(min, $"{Vector2.zero}\nWorld{min}", style);
            
            var max = target.Max;
            Handles.Label(max, $"{Vector2.one}\nWorld{max}", style);

            if (drawCenter)
            {
                var center = target.Center;
                Handles.Label(center, $"World{center}\nSize{target.Size}\nRotationZ({target.RotationZ})", style);
            }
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