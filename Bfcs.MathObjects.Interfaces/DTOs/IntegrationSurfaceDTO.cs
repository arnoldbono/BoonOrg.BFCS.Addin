// (c) 2017 Roland Boon

namespace Bfcs.MathObjects.DTOs
{
    public class IntegrationSurfaceDTO
    {
        public ITrajectorySurface3D Surface { get; set; }
        public int ColorBand { get; set; }
        public int IntegrationStep { get; set; }
    }
}
