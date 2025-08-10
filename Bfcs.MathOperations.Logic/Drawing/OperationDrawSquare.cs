// (c) 2017 Roland Boon

using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Commands;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace Bfcs.MathOperations.Logic.Drawing
{
    internal sealed class OperationDrawSquare : Operation, IExecuteWithCommandExecuter
    {
        private readonly IDocumentServer m_documentServer;

        public OperationDrawSquare(IParameterCollection parameters, IDocumentServer documentServer) : base(parameters)
        {
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();
            if (!Parameters.GetIdentifiable(@"square", container, out ITriangleContainer square))
            {
                return false;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddGeometry(square);
            return true;
        }
    }
}
