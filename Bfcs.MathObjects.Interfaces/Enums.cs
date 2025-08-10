// (c) 1993, 2011, 2016, 2017 Roland Boon

using System;

namespace Bfcs.MathObjects
{
    public enum IntegrationTechnique
    {
        Linear = 0,
        RK4
    };

    [Flags]
    public enum ETrajectoryProperties
    {
        None = 0x0000,
        MaxIntegrationStepsReached = 0x0001,
        SingularityReached = 0x0002,
        OutsideDomain = 0x0004,
        StopIntegration = 0x0008
    };

    public enum ETrajectoryDirection
    {
        Forward,
        Reverse
    };

    [Flags]
    public enum Marker
    {
        None = 0x0000,
        SingularityReached = 0x0001,
        OutsideDomain = 0x0002,
        Step = 0x0004,
        Clip = 0x0008,
        ClipCritical = 0x0010,
        GuideLine = 0x0020,
        ControlLine = 0x0040,
        AccuracyLine = 0x0080,
        Isoline = 0x0100
    };
}
