/*************************************************************************
 *  Copyright © 2025 Mogoson. All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  MonoCurveHoseEditor.cs
 *  Description  :  Editor for MonoCurveHose component.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0
 *  Date         :  3/20/2018
 *  Description  :  Initial development version.
 *************************************************************************/

using MGS.Curve;
using UnityEditor;
using UnityEngine;

namespace MGS.CurveHose.Editors
{
    [CustomEditor(typeof(MonoCurveHose), true)]
    public class MonoCurveHoseEditor : Editor
    {
        protected MonoCurveHose Target { get { return target as MonoCurveHose; } }

        public override void OnInspectorGUI()
        {
            DrawCaptionInspector();
            EditorGUI.BeginChangeCheck();
            DrawDefaultInspector();
            if (EditorGUI.EndChangeCheck())
            {
                OnInspectorChanged();
            }
        }

        protected virtual void DrawCaptionInspector()
        {
            var caption = CollectCaption();
            if (!string.IsNullOrEmpty(caption))
            {
                EditorGUILayout.HelpBox(caption, MessageType.Info);
            }
        }

        protected virtual string CollectCaption()
        {
            var caption = $"Segments: {Target.Segments}";
            if (Target.Mesh)
            {
                caption += $" SubMesh: {Target.Mesh.subMeshCount}" +
                    $"  Vertices: { Target.Mesh.vertexCount}" +
                    $"  Triangles: {Target.Mesh.triangles.Length / 3}";
            }
            return caption;
        }

        protected virtual void OnInspectorChanged()
        {
            Target.Segment = Mathf.Max(Target.Segment, 1E-3F);
            Target.Polygon = Mathf.Max(Target.Polygon, 2);
            Target.Radius = Mathf.Max(Target.Radius, 1E-3F);
            Target.OnCurveRebuild(Target.GetComponent<IMonoCurve>());
        }
    }
}