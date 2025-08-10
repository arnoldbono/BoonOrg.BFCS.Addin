// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Services;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class TrimeshJoiner : ITrimeshJoiner
    {
        private readonly ITrimeshCreator m_trimeshCreator;
        private readonly ITrimeshPropertyNormalsService m_normalsService;

        public TrimeshJoiner(ITrimeshCreator trimeshCreator, ITrimeshPropertyNormalsService normalsService)
        {
            m_trimeshCreator = trimeshCreator;
            m_normalsService = normalsService;
        }

        public ITrimesh Join(ITrimesh trimesh1, ITrimesh trimesh2, string name)
        {
            var vertices = new List<IPoint>();
            var normals = new List<IVector>();

            vertices.AddRange(trimesh1.Vertices);
            normals.AddRange(m_normalsService.GetNormals(trimesh1));

            int offset = vertices.Count;

            vertices.AddRange(trimesh2.Vertices);
            normals.AddRange(m_normalsService.GetNormals(trimesh2));

            var triangleVertexIndices = new List<int>();
            triangleVertexIndices.AddRange(trimesh1.TriangleVertexIndices);

            foreach (var triangleVertexIndex in trimesh2.TriangleVertexIndices)
            {
                var index = offset + triangleVertexIndex;
                triangleVertexIndices.Add(index);
            }

            return m_trimeshCreator.Create(triangleVertexIndices, vertices, normals, name);
        }
    }
}
