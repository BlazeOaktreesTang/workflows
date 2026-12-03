using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDAQTest1.Models
{
    public interface IVisionInspectionAlgorithm
    {
        string AlgorithmType { get; }
        ValueTask<VisionInspectionResult> InspectAsync(
            VisionFrame frame,
            VisionInspectionTask task,
            CancellationToken cancellationToken = default);
    }
}
