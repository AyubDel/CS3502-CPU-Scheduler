using System;
using System.Collections.Generic;
using System.Linq;

namespace CpuScheduler.Core
{
    public static class SchedulingAlgorithms
    {
        public static ScheduleRun Srtf(IEnumerable<SchedulerProcess> source)
        {
            var processes = ValidateAndClone(source);
            var remaining = processes.ToDictionary(p => p.ProcessId, p => p.BurstTime);
            var firstStart = new Dictionary<string, int>();
            var finish = new Dictionary<string, int>();
            var timeline = new List<ExecutionSlice>();
            int completed = 0;
            int time = processes.Min(p => p.ArrivalTime);

            while (completed < processes.Count)
            {
                var next = processes
                    .Where(p => p.ArrivalTime <= time && remaining[p.ProcessId] > 0)
                    .OrderBy(p => remaining[p.ProcessId])
                    .ThenBy(p => p.ArrivalTime)
                    .ThenBy(p => p.ProcessId, StringComparer.Ordinal)
                    .FirstOrDefault();

                if (next == null)
                {
                    time = processes.Where(p => remaining[p.ProcessId] > 0).Min(p => p.ArrivalTime);
                    continue;
                }

                if (!firstStart.ContainsKey(next.ProcessId)) firstStart[next.ProcessId] = time;
                AddSlice(timeline, next.ProcessId, time, time + 1);
                remaining[next.ProcessId]--;
                time++;
                if (remaining[next.ProcessId] == 0)
                {
                    finish[next.ProcessId] = time;
                    completed++;
                }
            }

            return BuildRun("SRTF - Shortest Remaining Time First", processes, firstStart, finish, timeline);
        }

        public static ScheduleRun Hrrn(IEnumerable<SchedulerProcess> source)
        {
            var processes = ValidateAndClone(source);
            var pending = new List<SchedulerProcess>(processes);
            var firstStart = new Dictionary<string, int>();
            var finish = new Dictionary<string, int>();
            var timeline = new List<ExecutionSlice>();
            int time = processes.Min(p => p.ArrivalTime);

            while (pending.Count > 0)
            {
                var ready = pending.Where(p => p.ArrivalTime <= time).ToList();
                if (ready.Count == 0)
                {
                    time = pending.Min(p => p.ArrivalTime);
                    continue;
                }

                var next = ready
                    .OrderByDescending(p => ((double)(time - p.ArrivalTime) + p.BurstTime) / p.BurstTime)
                    .ThenBy(p => p.ArrivalTime)
                    .ThenBy(p => p.ProcessId, StringComparer.Ordinal)
                    .First();

                firstStart[next.ProcessId] = time;
                AddSlice(timeline, next.ProcessId, time, time + next.BurstTime);
                time += next.BurstTime;
                finish[next.ProcessId] = time;
                pending.Remove(next);
            }

            return BuildRun("HRRN - Highest Response Ratio Next", processes, firstStart, finish, timeline);
        }

        private static ScheduleRun BuildRun(string name, List<SchedulerProcess> processes,
            Dictionary<string, int> starts, Dictionary<string, int> finishes, List<ExecutionSlice> timeline)
        {
            var results = processes.Select(p =>
            {
                int turnaround = finishes[p.ProcessId] - p.ArrivalTime;
                return new ProcessResult
                {
                    ProcessId = p.ProcessId,
                    ArrivalTime = p.ArrivalTime,
                    BurstTime = p.BurstTime,
                    Priority = p.Priority,
                    StartTime = starts[p.ProcessId],
                    FinishTime = finishes[p.ProcessId],
                    TurnaroundTime = turnaround,
                    WaitingTime = turnaround - p.BurstTime,
                    ResponseTime = starts[p.ProcessId] - p.ArrivalTime
                };
            }).OrderBy(r => r.StartTime).ThenBy(r => r.ProcessId, StringComparer.Ordinal).ToList();

            return new ScheduleRun { AlgorithmName = name, Results = results, Timeline = timeline, Metrics = MetricsCalculator.Calculate(results) };
        }

        private static List<SchedulerProcess> ValidateAndClone(IEnumerable<SchedulerProcess> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            var list = source.Select(p => new SchedulerProcess
            {
                ProcessId = p.ProcessId,
                ArrivalTime = p.ArrivalTime,
                BurstTime = p.BurstTime,
                Priority = p.Priority
            }).ToList();
            if (list.Count == 0) throw new ArgumentException("At least one process is required.", nameof(source));
            if (list.Any(p => string.IsNullOrWhiteSpace(p.ProcessId))) throw new ArgumentException("Every process needs an ID.");
            if (list.GroupBy(p => p.ProcessId).Any(g => g.Count() > 1)) throw new ArgumentException("Process IDs must be unique.");
            if (list.Any(p => p.ArrivalTime < 0)) throw new ArgumentException("Arrival times cannot be negative.");
            if (list.Any(p => p.BurstTime <= 0)) throw new ArgumentException("Burst times must be positive.");
            return list;
        }

        private static void AddSlice(List<ExecutionSlice> timeline, string id, int start, int end)
        {
            var last = timeline.LastOrDefault();
            if (last != null && last.ProcessId == id && last.EndTime == start) last.EndTime = end;
            else timeline.Add(new ExecutionSlice { ProcessId = id, StartTime = start, EndTime = end });
        }
    }
}
