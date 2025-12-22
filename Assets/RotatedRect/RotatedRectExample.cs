using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RotatedRectLibrary.Example
{
    public class RotatedRectExample : MonoBehaviour
    {
        public RotatedRect rotatedRect = new()
        {
            Size = new Vector2(6f, 3f),
            RotationZ = 10f
        };
        
        
        public RotatedRect localRotatedRect = new()
        {
            Min = Vector2.one * 1f,
            Size = new Vector2(2f, 1f),
            RotationZ = 10f
        };
        
        public RotatedRect worldToLocalRotatedRect = new()
        {
            Min = Vector2.one * 2f,
            Size = new Vector2(2f, 1f),
        };
        
        
        public List<Vector2> normalizedPoints = new()
        {
            new Vector2(0.5f, 0.2f)
        };
        
        public List<Vector2> localPoints = new()
        {
            new Vector2(1f, 1.5f)
        };
        
        public List<Vector2> worldPoints = new()
        {
            new Vector2(4f, 1.5f)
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
            var style = SetGizmosAndGetHandleStyle(color);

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
            var style = SetGizmosAndGetHandleStyle(Color.red);
            foreach(var point in normalizedPoints)
            {
                var worldPoint = rotatedRect.NormalizedToWorld(point);
                
                Gizmos.DrawSphere(worldPoint, pointGizmosSize);
                
                Handles.Label(worldPoint, $"Normalized{point}\nWorld{worldPoint}", style);
            }
        }
        
        private void DrawGizmosLocalPoints()
        {
            var style = SetGizmosAndGetHandleStyle(Color.green);
            foreach(var point in localPoints)
            {
                var worldPoint = rotatedRect.LocalToWorld(point);
                Gizmos.DrawSphere(worldPoint, pointGizmosSize);
                Handles.Label(worldPoint, $"Local{point}\nWorld{worldPoint}", style);
            }
        }
        
        
        private void DrawGizmosWorldPoints()
        {
            var style = SetGizmosAndGetHandleStyle(Color.blue);
            foreach(var point in worldPoints)
            {
                Gizmos.DrawSphere(point, pointGizmosSize);
                
                var localPoint = rotatedRect.WorldToLocal(point);
                var normalizedPoint = rotatedRect.WorldToNormalized(point);
                Handles.Label(point, $"World{point}\nNormalized{normalizedPoint}\nLocal{localPoint}", style);
            }
        }

        
        private static GUIStyle SetGizmosAndGetHandleStyle(in Color color)
        {
            Gizmos.color = color;
            var style = new GUIStyle
            {
                normal =
                {
                    textColor = color
                }
            };
            return style;
        }
    }
}