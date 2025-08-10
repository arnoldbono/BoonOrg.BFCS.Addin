// (c) 2016, 2017 Roland Boon

using System.Collections.Generic;

namespace Bfcs.MathObjects.DTOs
{
    public class IsolineDTO
    {
        public List<PointDTO> Points { get; set; }
        public double Length { get; set; } = 0.0;
    }
}
