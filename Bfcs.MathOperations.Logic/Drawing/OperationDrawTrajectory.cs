// (c) 2017 Roland Boon

using System.Linq;

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Drawing
{
    internal sealed class OperationDrawTrajectory : Operation, IExecuteWithCommandExecuter
    {
        private readonly ICylinderCreator m_cylinderCreator;
        private readonly IRotatorAndTranslator m_translator;
        private readonly IVectorLogic m_vectorLogic;
        private readonly IVectorCreator m_vectorCreator;
        private readonly IDocumentServer m__documentServer;

        public OperationDrawTrajectory(IParameterCollection parameters,
            ICylinderCreator cylinderCreator,
            IRotatorAndTranslator translator,
            IVectorLogic vectorLogic,
            IVectorCreator vectorCreator,
            IDocumentServer documentServer) : base(parameters)
        {
            m_cylinderCreator = cylinderCreator;
            m_translator = translator;
            m_vectorLogic = vectorLogic;
            m_vectorCreator = vectorCreator;
            m__documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m__documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();
            if (!Parameters.GetIdentifiable(@"trajectory", container, out ITrajectory3D trajectory) &&
                !Parameters.GetIdentifiable(@"name", container, out trajectory) ||
                !Parameters.Get(@"radius", container, out double radius))
            {
                return false;
            }

            // Optional parameters
            if (!Parameters.GetInt(@"resolution", out int resolution))
            {
                resolution = 20;
            }

            int pointCount = trajectory.Count();
            if (pointCount < 2)
            {
                // No points, that is okay
                return true;
            }

            var geometryContainer = document.Get<IGeometryContainer>();

            ITrajectoryPoint3D previousPoint = trajectory[0];

            for (int pointIndex = 1; pointIndex < pointCount; ++pointIndex)
            {
                ITrajectoryPoint3D point = trajectory[pointIndex];

                if (previousPoint.StepSize == 0.0)
                {
                    previousPoint = point;
                    continue;
                }

                IPoint previousPosition = previousPoint.Position;
                IPoint position = point.Position;
                var vector = m_vectorCreator.Create();
                vector.Set(m_vectorLogic.Subtract(previousPosition, position));
                double length = vector.Length;

                m_vectorLogic.AimZ(vector, out double rotateX, out double rotateY);

                ICylinder cylinder = m_cylinderCreator.Create(radius, radius, length, resolution);

                var triangles = cylinder.Create();
                triangles.Identification.Rename(geometryContainer.GetUniqueName(trajectory.Identification.Name + geometryContainer.Count));
                m_translator.TransformXY(triangles, previousPosition, rotateX, rotateY);

                geometryContainer.AddGeometry(triangles);

                previousPoint = point;
            }

            return true;
        }
    }
}
