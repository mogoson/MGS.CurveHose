/*************************************************************************
 *  Copyright © 2025 Mogoson. All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  MonoCurveHose.cs
 *  Description  :  Define MonoCurveHose to render dynamic hose mesh
 *                  base on mono curve.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0
 *  Date         :  3/20/2018
 *  Description  :  Initial development version.
 *************************************************************************/

using System.Collections.Generic;
using MGS.Curve;
using UnityEngine;

namespace MGS.CurveHose
{
    /// <summary>
    /// Render dynamic hose mesh base on mono curve.
    /// </summary>
    [ExecuteInEditMode]
    public abstract class MonoCurveHose : MonoCurveRenderer, IMonoCurveHose
    {
        /// <summary>
        /// Mesh of hose.
        /// </summary>
        [SerializeField]
        [HideInInspector]
        protected Mesh mesh;

        /// <summary>
        /// Polygon of hose cross section.
        /// </summary>
        [SerializeField]
        protected int polygon = 8;

        /// <summary>
        /// Radius of hose mesh.
        /// </summary>
        [SerializeField]
        protected float radius = 0.1f;

        /// <summary>
        /// Is seal at both ends of hose?
        /// </summary>
        [SerializeField]
        protected bool seal = false;

        /// <summary>
        /// Mesh of hose.
        /// </summary>
        public Mesh Mesh { get { return mesh; } }

        /// <summary>
        /// Polygon of hose cross section.
        /// </summary>
        public int Polygon
        {
            set { polygon = value; }
            get { return polygon; }
        }

        /// <summary>
        /// Radius of hose mesh.
        /// </summary>
        public float Radius
        {
            set { radius = value; }
            get { return radius; }
        }

        /// <summary>
        /// Is seal at both ends of hose?
        /// </summary>
        public bool Seal
        {
            set { seal = value; }
            get { return seal; }
        }

        protected override void Reset()
        {
            mesh = CreateMesh();
            base.Reset();
        }

        /// <summary>
        /// Create mesh instance for hose.
        /// </summary>
        /// <returns></returns>
        protected virtual Mesh CreateMesh()
        {
            var mesh = new Mesh { name = $"{nameof(MonoCurveHose)}" };
            mesh.MarkDynamic();
            return mesh;
        }

        /// <summary>
        /// Rebuild renderer base curve.
        /// </summary>
        /// <param name="curve"></param>
        public override void OnCurveRebuild(IMonoCurve curve)
        {
#if UNITY_EDITOR
            if (mesh == null)
            {
                mesh = CreateMesh();
            }
#endif
            Rebuild(mesh, curve);
            OnMeshRebuild(mesh);
            Renderer.localBounds = mesh.bounds;
        }

        /// <summary>
        /// On the mesh of hose has been rebuild.
        /// </summary>
        /// <param name="mesh"></param>
        protected abstract void OnMeshRebuild(Mesh mesh);

        /// <summary>
        /// Rebuild the mesh of hose.
        /// </summary>
        /// <param name="mesh"></param>
        /// <param name="curve"></param>
        protected virtual void Rebuild(Mesh mesh, IMonoCurve curve)
        {
            mesh.Clear();
            if (curve == null || curve.Length == 0)
            {
                Segments = 0;
                mesh.RecalculateBounds();
                return;
            }

            Segments = MonoCurveUtility.CalculateSegment(curve, segment, out float differ) + 1;
            var isSeal = seal && polygon > 2;

            mesh.vertices = CreateVertices(curve, Segments, differ, isSeal);
            mesh.uv = CreateUV(Segments, isSeal);
            mesh.triangles = CreateTriangles(Segments, isSeal);

            if (isSeal)
            {
                if (mesh.subMeshCount < 2)
                {
                    mesh.subMeshCount = 2;
                }
                mesh.SetTriangles(CreateSideTriangles(Segments), 1);
            }

#if !UNITY_5_5_OR_NEWER
            //Mesh.Optimize was removed in version 5.5.2p4.
            mesh.Optimize();
#endif
            mesh.RecalculateNormals();
#if UNITY_5_6_OR_NEWER
            mesh.RecalculateTangents();
#endif
            mesh.RecalculateBounds();
        }

        /// <summary>
        /// Create the vertices of hose mesh.
        /// </summary>
        /// <param name="curve"></param>
        /// <param name="segments"></param>
        /// <param name="differ"></param>
        /// <param name="isSeal">Is seal at both ends of hose?</param>
        /// <returns>Vertices array.</returns>
        protected Vector3[] CreateVertices(IMonoCurve curve, int segments, float differ, bool isSeal = false)
        {
            var vertices = new List<Vector3>();
            for (int i = 0; i < segments - 1; i++)
            {
                var len = differ * i;
                var node = curve.LocalEvaluate(len);
                var tangent = (curve.LocalEvaluate(len + differ) - node);
                vertices.AddRange(GeometryMeshUtility.BuildPolygonVertices(polygon, radius, node, Quaternion.LookRotation(tangent)));
            }
            var lastNode = curve.LocalEvaluate(curve.Length);
            var lastTangent = (lastNode - curve.LocalEvaluate(curve.Length - differ));
            vertices.AddRange(GeometryMeshUtility.BuildPolygonVertices(polygon, radius, lastNode, Quaternion.LookRotation(lastTangent)));

            if (isSeal)
            {
                var polygonVertices = polygon + 1;
                vertices.Add(curve.LocalEvaluate(0));
                vertices.AddRange(vertices.GetRange(0, polygonVertices));

                var lastPolygonStart = polygonVertices * (segments - 1);
                vertices.Add(lastNode);
                vertices.AddRange(vertices.GetRange(lastPolygonStart, polygonVertices));
            }
            return vertices.ToArray();
        }

        /// <summary>
        /// Create triangles of hose mesh.
        /// </summary>
        /// <param name="segments"></param>
        /// <param name="isSeal">Is seal at both ends of hose?</param>
        /// <returns>Triangles array.</returns>
        protected int[] CreateTriangles(int segments, bool isSeal = false)
        {
            var triangles = GeometryMeshUtility.BuildPrismTriangles(polygon, segments, 0);
            return triangles.ToArray();
        }

        /// <summary>
        /// Create triangles of hose side mesh.
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        protected int[] CreateSideTriangles(int segments)
        {
            var polygonVertices = polygon + 1;
            var firstSide = polygonVertices * segments;
            var triangles = GeometryMeshUtility.BuildPolygonTriangles(polygon, firstSide, firstSide + 1, false);

            var lastSide = firstSide + polygonVertices + 1;
            triangles.AddRange(GeometryMeshUtility.BuildPolygonTriangles(polygon, lastSide, lastSide + 1));
            return triangles.ToArray();
        }

        /// <summary>
        /// Create uv of hose mesh.
        /// </summary>
        /// <param name="segments"></param>
        /// <param name="isSeal">Is seal at both ends of hose?</param>
        /// <returns>UV array.</returns>
        protected Vector2[] CreateUV(int segments, bool isSeal = false)
        {
            var uv = GeometryMeshUtility.BuildPrismUV(polygon, segments);
            if (isSeal)
            {
                for (int i = 0; i < 2; i++)
                {
                    uv.Add(Vector2.one * 0.5f);
                    uv.AddRange(GeometryMeshUtility.BuildPolygonUV(polygon, i == 0));
                }
            }
            return uv.ToArray();
        }
    }
}