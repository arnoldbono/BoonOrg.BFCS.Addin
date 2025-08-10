// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IStreamSurfaceToTrimeshConverter
    {
        ITrimesh SurfaceToTrimesh(ITrajectorySurface3D surface, string trimeshName, int pointsOnCurve, bool reverseOrientation);

        IList<ITrimesh> SurfaceToTrimeshes(ITrajectorySurface3D surface, string trimeshName, string[] materialNames, int stride, int pointsOnCurve, bool reverseOrientation);

        ITrimesh SurfaceToTrimesh(ITrajectorySurface3D surface, IWavefront[] wavefronts, string trimeshName, int pointsOnCurve, bool reverseOrientation);
    }
}
