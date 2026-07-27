# CS 3502 Project 2 - CPU Scheduling Simulator

Extended C# Windows Forms CPU scheduling simulator implementing FCFS, SJF, non-preemptive Priority, Round Robin, SRTF, and HRRN.

## Requirements
- Windows 10/11
- Visual Studio 2022 with the .NET desktop development workload
- .NET 8 SDK

## Build and run
1. Open `CpuScheduler.sln` in Visual Studio.
2. Restore NuGet packages if prompted.
3. Choose **Build > Build Solution**.
4. Press **F5**.
5. In Scheduler, enter a process count or load a CSV, then select an algorithm.

## Added project work
- `Core/SchedulingAlgorithms.cs`: SRTF and HRRN implementations.
- `Core/MetricsCalculator.cs`: AWT, ATT, response time, CPU utilization, and throughput.
- `Core/WorkloadGenerator.cs`: deterministic CPU-bound, I/O-bound, and mixed workloads.
- `CpuSchedulerForm.Extensions.cs`: SRTF/HRRN UI buttons and metric display.
- Original algorithms now display CPU utilization and throughput.

## Metric definitions
- Waiting time = turnaround time - burst time
- Turnaround time = finish time - arrival time
- Response time = first start time - arrival time
- CPU utilization = total burst time / elapsed simulation time * 100
- Throughput = completed processes / elapsed simulation time

Higher priority numbers are treated as higher priority. Round Robin uses a user-entered quantum; use 4 for the report experiments.
