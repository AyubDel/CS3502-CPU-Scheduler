using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CpuScheduler.Core;

namespace CpuScheduler
{
    public partial class CpuSchedulerForm
    {
        private void InitializeProjectExtensions()
        {
            var srtf = CreateAlgorithmButton("SRTF", SrtfButton_Click);
            var hrrn = CreateAlgorithmButton("HRRN", HrrnButton_Click);
            algorithmButtonPanel.Controls.Add(srtf);
            algorithmButtonPanel.Controls.Add(hrrn);
        }

        private Button CreateAlgorithmButton(string text, EventHandler handler)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(140, 50),
                Margin = new Padding(10, 5, 10, 5),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold),
                BackColor = Color.Honeydew,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.Click += handler;
            return button;
        }

        private List<SchedulerProcess> GetCoreProcesses()
        {
            return GetProcessDataFromGrid().Select(p => new SchedulerProcess
            {
                ProcessId = p.ProcessID,
                ArrivalTime = p.ArrivalTime,
                BurstTime = p.BurstTime,
                Priority = p.Priority
            }).ToList();
        }

        private void SrtfButton_Click(object sender, EventArgs e) => RunNewAlgorithm(SchedulingAlgorithms.Srtf);
        private void HrrnButton_Click(object sender, EventArgs e) => RunNewAlgorithm(SchedulingAlgorithms.Hrrn);

        private void RunNewAlgorithm(Func<IEnumerable<SchedulerProcess>, ScheduleRun> algorithm)
        {
            try
            {
                var processes = GetCoreProcesses();
                if (processes.Count == 0)
                {
                    MessageBox.Show("Please load process data first.", "No Process Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DisplayCoreResults(algorithm(processes));
                ShowPanel(resultsPanel);
                sidePanel.Height = btnDashBoard.Height;
                sidePanel.Top = btnDashBoard.Top;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Scheduling Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayCoreResults(ScheduleRun run)
        {
            listView1.Clear();
            listView1.View = View.Details;
            listView1.Columns.Add("Process ID", 85, HorizontalAlignment.Center);
            listView1.Columns.Add("Arrival", 70, HorizontalAlignment.Center);
            listView1.Columns.Add("Burst", 65, HorizontalAlignment.Center);
            listView1.Columns.Add("Start", 65, HorizontalAlignment.Center);
            listView1.Columns.Add("Finish", 65, HorizontalAlignment.Center);
            listView1.Columns.Add("Waiting", 70, HorizontalAlignment.Center);
            listView1.Columns.Add("Turnaround", 85, HorizontalAlignment.Center);
            listView1.Columns.Add("Response", 75, HorizontalAlignment.Center);

            foreach (var r in run.Results)
            {
                var item = new ListViewItem(r.ProcessId);
                item.SubItems.Add(r.ArrivalTime.ToString());
                item.SubItems.Add(r.BurstTime.ToString());
                item.SubItems.Add(r.StartTime.ToString());
                item.SubItems.Add(r.FinishTime.ToString());
                item.SubItems.Add(r.WaitingTime.ToString());
                item.SubItems.Add(r.TurnaroundTime.ToString());
                item.SubItems.Add(r.ResponseTime.ToString());
                listView1.Items.Add(item);
            }

            var m = run.Metrics;
            var summary = new ListViewItem("METRICS");
            summary.SubItems.Add(run.AlgorithmName);
            summary.SubItems.Add("AWT " + m.AverageWaitingTime.ToString("F2"));
            summary.SubItems.Add("ATT " + m.AverageTurnaroundTime.ToString("F2"));
            summary.SubItems.Add("CPU " + m.CpuUtilizationPercent.ToString("F2") + "%");
            summary.SubItems.Add("TP " + m.Throughput.ToString("F4"));
            summary.SubItems.Add("RT " + m.AverageResponseTime.ToString("F2"));
            summary.SubItems.Add("Time " + m.ElapsedTime);
            listView1.Items.Add(summary);
        }
    }
}
