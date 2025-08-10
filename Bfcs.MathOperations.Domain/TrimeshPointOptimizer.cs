// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Linq;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Services;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class TrimeshPointOptimizer : ITrimeshPointOptimizer
    {
        private readonly ITrimeshPropertyNormalsService m_normalsService;

        public TrimeshPointOptimizer(ITrimeshPropertyNormalsService normalsService)
        {
            m_normalsService = normalsService;
        }

        public void Optimize(ITrimesh trimesh)
        {
            var boundingBox = trimesh.GetBoundingBox();

            var minX = boundingBox.MinX;
            var maxX = boundingBox.MaxX;
            var minY = boundingBox.MinY;
            var maxY = boundingBox.MaxY;
            // var minZ = boundingBox.MinZ;
            // var maxZ = boundingBox.MaxZ;

            var lengthX = maxX - minX + 0.001;
            var lengthY = maxY - minY + 0.001;
            // var lengthZ = maxZ - minZ + 0.001;

            // Create 100 boxes inside the bounding box of the 1/10 size.
            var boxWithPoints = new List<List<IPoint>>(100);
            var pointInBoxIndex = new List<List<int>>(100);
            for (int i = 0; i < 100; ++i)
            {
                boxWithPoints.Add(new List<IPoint>());
                pointInBoxIndex.Add(new List<int>());
            }

            var pointIndices = new List<int>();
            var points = new List<IPoint>();
            var normals = new List<IVector>();

            var trimeshNormals = m_normalsService.GetNormals(trimesh).ToArray();
            int vertexIndex = 0;
            foreach (var point in trimesh.Vertices)
            {
                var ix = (int)(10.0 * (point.X - minX) / lengthX);
                var iy = (int)(10.0 * (point.Y - minY) / lengthY);
                var boxIndex = ix * 10 + iy;

                var pointIndex = -1;
                int index = 0;
                foreach (var p in boxWithPoints[boxIndex])
                {
                    if (p.IsSame(point))
                    {
                        pointIndex = pointInBoxIndex[boxIndex][index];
                        break;
                    }

                    ++index;
                }

                if (pointIndex < 0)
                {
                    boxWithPoints[boxIndex].Add(point);
                    pointIndex = points.Count;
                    pointInBoxIndex[boxIndex].Add(pointIndex);
                    points.Add(point);

                    var normal = trimeshNormals[vertexIndex];
                    if (normal != null)
                    {
                        normals.Add(normal);
                    }
                }

                pointIndices.Add(pointIndex);

                ++vertexIndex;
            }

            var triangleVertexIndices = new List<int>();
            foreach (var triangleVertexIndex in trimesh.TriangleVertexIndices)
            {
                triangleVertexIndices.Add(pointIndices[triangleVertexIndex]);
            }

            trimesh.Clear();
            trimesh.Add(triangleVertexIndices, points);
            m_normalsService.AddNormals(trimesh, normals);
        }
    }
}
