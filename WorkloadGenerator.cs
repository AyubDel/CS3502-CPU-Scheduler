using System;
using System.Collections.Generic;
using System.Linq;

namespace CpuScheduler.Core
{
    public static class MetricsCalculator
    {
        public static PerformanceMetrics Calculate(IReadOnlyList<ProcessResult> results)
        {
            if (results == null || results.Count == 0)
                throw new ArgumentException("At least one completed process is required.", nameof(results));

            int firstArrival = results.Min(r => r.ArrivalTime);
            int finalFinish = results.Max(r => r.FinishTime);
            int elapsed = Math.Max(1, finalFinish - firstArrival);
            int busy = results.Sum(r => r.BurstTime);

            return new PerformanceMetrics
            {
                AverageWaitingTime = results.Average(r => r.WaitingTime),
                AverageTurnaroundTime = results.Average(r => r.TurnaroundTime),
                AverageResponseTime = results.Average(r => r.ResponseTime),
                CpuUtilizationPercent = 100.0 * busy / elapsed,
                Throughput = (double)results.Count / elapsed,
                ElapsedTime = elapsed
            };
        }
    }
}
