// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddVectorFieldArrows : Operation, IExecuteWithCommandExecuter
    {
        private readonly Func<ICone> m_coneFunc;
        private readonly Func<ICylinder> m_cylinderFunc;
        private readonly Func<ITrimeshCreator> m_trimeshCreatorFunc;
        private readonly IPointCreator m_pointCreator;
        private readonly IVectorCreator m_vectorCreator;
        private readonly Func<IInstanceMatrices> m_instanceMatricesFunc;
        private readonly Func<IInstancedShape> m_instancedShapeFunc;
        private readonly IDocumentServer m_documentServer;

        public OperationAddVectorFieldArrows(IParameterCollection parameters,
            Func<ICone> coneFunc,
            Func<ICylinder> cylinderFunc,
            Func<ITrimeshCreator> trimeshCreatorFunc,
            IPointCreator pointCreator,
            IVectorCreator vectorCreator,
            Func<IInstanceMatrices> instanceMatricesFunc,
            Func<IInstancedShape> instancedShapeFunc,
            IDocumentServer documentServer) : base(parameters)
        {
            m_coneFunc = coneFunc;
            m_cylinderFunc = cylinderFunc;
            m_trimeshCreatorFunc = trimeshCreatorFunc;
            m_pointCreator = pointCreator;
            m_vectorCreator = vectorCreator;
            m_instanceMatricesFunc = instanceMatricesFunc;
            m_instancedShapeFunc = instancedShapeFunc;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();
            if (!Parameters.GetString(@"surface", out var surface) ||
                !Parameters.Get(@"vectorfield", container, out IVectorField vectorField) ||
                !Parameters.GetValue(@"arrowradius", out double arrowradius) ||
                !Parameters.GetValue(@"coneradius", out double coneradius) ||
                !Parameters.GetValue(@"arrowlength", out double arrowLength) ||
                !Parameters.GetValue(@"conefraction", out double coneFraction) ||
                !Parameters.GetValue(@"resolution", out int resolution) ||
                !Parameters.GetString(@"name", out var name))
            {
                return false;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer.Get(surface) is not ITrimesh surfaceTrimesh)
            {
                return false;
            }

            var cylinder = m_cylinderFunc();
            var cone = m_coneFunc();

            var rotationMatrix = Matrix4x4.CreateRotationY((float)(Math.PI / 2.0));

            cylinder.Set(arrowradius, arrowradius, arrowLength * (1.0 - coneFraction), resolution);
            cone.Set(coneradius, coneradius, arrowLength * coneFraction, resolution);

            var translationCone = Matrix4x4.CreateTranslation((float)cylinder.Height, 0.0f, 0.0f);

            var cylinderTrimesh = cylinder.Create();
            var cylinderVertices = Transform(cylinderTrimesh.Vertices, rotationMatrix).ToArray();
            var cylinderNormals = Transform(cylinderTrimesh.Normals, rotationMatrix).ToArray();
            var cylinderTriangleVertexIndices = cylinderTrimesh.TriangleVertexIndices.ToArray();

            var coneTrimesh = cone.Create();
            var coneVertices = Transform(coneTrimesh.Vertices, rotationMatrix * translationCone).ToArray();
            var coneNormals = Transform(coneTrimesh.Normals, rotationMatrix).ToArray();
            var coneTriangleVertexIndices = coneTrimesh.TriangleVertexIndices.ToArray();

            var trimeshCreator = m_trimeshCreatorFunc();
            var trimeshCreatorCone = m_trimeshCreatorFunc();
            var trimeshCreatorCylinder = m_trimeshCreatorFunc();

            trimeshCreator.AddTrimesh(trimeshCreatorCone.Create(coneTriangleVertexIndices, coneVertices, coneNormals, @"cone"));
            trimeshCreator.AddTrimesh(trimeshCreatorCylinder.Create(cylinderTriangleVertexIndices, cylinderVertices, cylinderNormals, @"cylinder"));

            var instancedShape = m_instancedShapeFunc();
            instancedShape.Trimesh = trimeshCreator.Create(name);

            // WORK IN PROGRESS: Changing to an OpenGL instancing solution.
            //trimeshCreator.Clear();

            var instanceMatricesList = new List<IInstanceMatrices>();

            foreach (var point in surfaceTrimesh.Vertices)
            {
                var tangent = vectorField.Evaluate(point, container);

                rotationMatrix = Matrix4x4.Identity;

                var r = tangent.X * tangent.X + tangent.Y * tangent.Y;
                if (Math.Abs(r) > 1.0e-20 && Math.Abs(tangent.Z) > 1.0e-20)
                {
                    var angleX = Math.Atan2(tangent.Z, Math.Sqrt(r));
                    rotationMatrix = Matrix4x4.CreateRotationX((float)angleX);
                }

                var angleZ = Math.Atan2(tangent.Y, tangent.X);
                rotationMatrix = Matrix4x4.CreateRotationZ((float)angleZ) * rotationMatrix;

                var instanceMatrices = m_instanceMatricesFunc();
                instanceMatrices.SetTranslation(point);
                instanceMatrices.Rotation = rotationMatrix;
                instanceMatricesList.Add(instanceMatrices);

                //var mv = instanceMatrices.ModelView;

                //var tCylinderVertices = Transform(cylinderVertices, mv);
                //var tConeVertices = Transform(coneVertices, mv);

                //trimeshCreatorCone.Clear();
                //trimeshCreatorCylinder.Clear();

                //trimeshCreator.AddTrimesh(trimeshCreatorCone.Create(coneTriangleVertexIndices, tConeVertices, @"cone"));
                //trimeshCreator.AddTrimesh(trimeshCreatorCylinder.Create(cylinderTriangleVertexIndices, tCylinderVertices, @"cylinder"));
            }

            instancedShape.InstanceMatrices = instanceMatricesList.ToArray();

            //var trimesh = trimeshCreator.Create(name);
            //geometryContainer.AddGeometry(trimesh);

            instancedShape.Identification.Rename(name);

            geometryContainer.AddGeometry(instancedShape);

            return true;
        }

        private IEnumerable<IPoint> Transform(IEnumerable<IPoint> points, Matrix4x4 matrix)
        {
            return points.Select(v => Vector3.Transform(new Vector3((float)v.X, (float)v.Y, (float)v.Z), matrix)).Select(u => m_pointCreator.Create(u.X, u.Y, u.Z));
        }

        private IEnumerable<IVector> Transform(IEnumerable<IVector> vectors, Matrix4x4 matrix)
        {
            return vectors.Select(v => Vector3.Transform(new Vector3((float)v.X, (float)v.Y, (float)v.Z), matrix)).Select(u => m_vectorCreator.Create(u.X, u.Y, u.Z));
        }
    }
}
