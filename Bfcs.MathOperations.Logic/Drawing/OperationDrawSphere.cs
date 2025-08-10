// (c) 2017 Roland Boon

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Drawing
{
    internal sealed class OperationDrawSphere : Operation, IExecuteWithCommandExecuter
    {
        private readonly IEllipsoidCreator m_ellipsoidCreator;
        private readonly IRotatorAndTranslator m_translator;
        private readonly IDocumentServer m_documentServer;

        public OperationDrawSphere(IParameterCollection parameters,
            IEllipsoidCreator ellipsoidCreator,
            IRotatorAndTranslator translator,
            IDocumentServer documentServer) : base(parameters)
        {
            m_ellipsoidCreator = ellipsoidCreator;
            m_translator = translator;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();
            if (!Parameters.GetString(@"name", out string name) ||
                !Parameters.GetIdentifiable(@"name", container, out ISphere3D sphere))
            {
                return false;
            }

            double radius = sphere.Radius;
            var ellipsoid = m_ellipsoidCreator.Create(radius, radius, radius, 20);

            var triangles = ellipsoid.Create();
            triangles.Identification.Rename(name);
            m_translator.Translate(triangles, sphere.Origin);

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddGeometry(triangles);
            return true;
        }
    }
}
