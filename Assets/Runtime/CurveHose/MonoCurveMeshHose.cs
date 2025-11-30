/*************************************************************************
 *  Copyright © 2025 Mogoson. All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  MonoCurveMeshHose.cs
 *  Description  :  Render dynamic hose mesh base on MeshFilter
 *                  and MeshRenderer.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0
 *  Date         :  3/20/2018
 *  Description  :  Initial development version.
 *************************************************************************/

using UnityEngine;

namespace MGS.CurveHose
{
    /// <summary>
    /// Render dynamic hose mesh base on MeshFilter and MeshRenderer.
    /// </summary>
    [AddComponentMenu("MGS/CurveHose/Mono Curve Mesh Hose")]
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    public class MonoCurveMeshHose : MonoCurveHose, IMonoCurveHose
    {
        [SerializeField]
        [HideInInspector]
        protected MeshFilter meshFilter;

        [SerializeField]
        [HideInInspector]
        protected MeshRenderer meshRenderer;

        /// <summary>
        /// Renderer of mono hose.
        /// </summary>
        public override Renderer Renderer { get { return meshRenderer; } }

        protected override void Reset()
        {
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();
            base.Reset();
        }

        /// <summary>
        /// On the mesh of hose has been rebuild.
        /// </summary>
        /// <param name="mesh"></param>
        protected override void OnMeshRebuild(Mesh mesh)
        {
            meshFilter.sharedMesh = mesh;
        }
    }
}