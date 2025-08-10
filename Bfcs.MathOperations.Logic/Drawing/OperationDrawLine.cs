// (c) 2017 Roland Boon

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
    internal sealed class OperationDrawLine : Operation, IExecuteWithCommandExecuter
    {
        private readonly ICylinderCreator m_cylinderCreator;
        private readonly IRotatorAndTranslator m_translator;
        private readonly IVectorLogic m_vectorLogic;
        private readonly IVectorCreator m_vectorCreator;
        private readonly IDocumentServer m_documentServer;

        public OperationDrawLine(IParameterCollection parameters,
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
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();
            if (!Parameters.GetIdentifiable(@"line", container, out ILine3D line) ||
                !Parameters.Get(@"radius", container, out double radius))
            {
                return false;
            }

            // Optional parameters
            if (!Parameters.GetInt(@"resolution", out int resolution))
            {
                resolution = 20;
            }

            var geometryContainer = document.Get<IGeometryContainer>();

            IPoint point1 = line[0];
            IPoint point2 = line[1];

            var tangent = m_vectorCreator.Create();
            tangent.Set(m_vectorLogic.Subtract(point2, point1));
            double length = tangent.Length;

            m_vectorLogic.AimZ(tangent, out double rotateX, out double rotateY);

            ICylinder cylinder = m_cylinderCreator.Create(radius, radius, length, resolution);

            var triangles = cylinder.Create();
            triangles.Identification.Rename(geometryContainer.GetUniqueName(line.Identification.Name));

            // Cylinder runs from 0 to height
            m_translator.TransformXY(triangles, point1, -rotateX, -rotateY);

            geometryContainer.AddGeometry(triangles);
            return true;
        }
    }
}
