// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class PatchMesh : IPatchMesh
    {
        private readonly IPointCreator m_pointCreator;

        public IPoint[][] m_controlPointsTable;

        public int InlineControlPoints { get; set; } = 4;

        public int CrosslineControlPoints { get; set; } = 4;

        public PatchMesh(IPointCreator pointCreator)
        {
            m_pointCreator = pointCreator;
        }

        public void Copy(IPatchMesh patchMesh)
        {
            InlineControlPoints = patchMesh.InlineControlPoints;
            CrosslineControlPoints = patchMesh.CrosslineControlPoints;

            m_controlPointsTable = new IPoint[CrosslineControlPoints][];

            for (int j = 0; j < CrosslineControlPoints; ++j)
            {
                var controlPoints = new IPoint[InlineControlPoints];
                for (int i = 0; i < InlineControlPoints; ++i)
                {
                    controlPoints[i] = patchMesh.GetControlPoint(i, j).Clone();
                }

                m_controlPointsTable[j] = controlPoints;
            }
        }

        public void Initialize()
        {
            m_controlPointsTable = new IPoint[CrosslineControlPoints][];

            for (int j = 0; j < CrosslineControlPoints; ++j)
            {
                var controlPoints = new IPoint[InlineControlPoints];
                for (int i = 0; i < InlineControlPoints; ++i)
                {
                    controlPoints[i] = m_pointCreator.Create();
                }

                m_controlPointsTable[j] = controlPoints;
            }
        }

        public IPoint GetControlPoint(int inlineIndex, int crosslineIndex) => m_controlPointsTable[crosslineIndex][inlineIndex];
    }
}
