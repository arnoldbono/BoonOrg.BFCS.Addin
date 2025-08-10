// (c) 2017 Roland Boon

using System;

namespace Bfcs.MathObjects.DTOs
{
    public class TrajectoryDTO
    {
        public Guid TrajectoryId { get; set; }
        public double InitialLength { get; set; } = 0.0;
        public double FinalLength { get; set; } = 0.0;
    }
}
