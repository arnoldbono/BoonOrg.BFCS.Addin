// (c) 2023 Roland Boon

using System;

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Surfaces;
using BoonOrg.Storage;

using BoonOrg.DrawingTools.Textures;
using BoonOrg.DrawingTools.Rendering;
using BoonOrg.Geometry.Visualization;

namespace Bfcs.MathOperations.Logic.Drawing
{
    internal sealed class OperationDrawTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IRepresentationFactory m_representationFactory;
        private readonly IDocumentServer m_documentServer;
        private readonly IViewContainer m_viewContainer;

        // An operation to draw a trimesh does not make the much sense.
        public OperationDrawTrimesh(IParameterCollection parameters, IRepresentationFactory representationFactory,
            IViewContainer viewContainer, IDocumentServer documentServer) : base(parameters)
        {
            m_representationFactory = representationFactory;
            m_viewContainer = viewContainer;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();
            if (!Parameters.GetString(@"trimesh", out var trimeshName) &&
                !Parameters.Get(@"color", container, out IColor color))
            {
                return false;
            }

            // Optional parameters
            Parameters.GetString(@"texture", out var textureName);
            Parameters.GetInt(@"colorset", out var colorSetIndex);

            IBitmapTexture texture = null;
            if (!string.IsNullOrEmpty(textureName))
            {
                texture = container.FindByName<IBitmapTexture>(textureName);
                if (texture != null)
                {
                    return false;
                }
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer.Get(trimeshName) is not ITrimesh trimesh)
            {
                return false;
            }

            var view = m_viewContainer.ActiveView;
            if (view == null)
            {
                return false;
            }

            var geometryAttributes = view.Attributes;
            
            // ROBOCOP: Do we really need to create a representation?
            // var representation = m_representationFactory.Create(trimesh, geometryAttributes, texture, colorSetIndex);

            // ROBOCOP: If a type of view determines which renderer is used, it is of no use to create a render item.
            // ROBOCOP: IView is part of OpenGL. As such it is not possible to reuse this in a render pipeline.
            return true;
        }
    }
}
