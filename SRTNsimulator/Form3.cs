using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SRTNsimulator
{
    public partial class Form3 : Form
    {
        List<Process> processes;

        public Form3(List<Process> processList)
        {
            InitializeComponent();

            processes = processList;

            this.StartPosition = FormStartPosition.CenterScreen;

            // -------------------------
            // GANTT SETTINGS
            // -------------------------
            dgvGantt.EnableHeadersVisualStyles = false;

            dgvGantt.RowHeadersVisible = false;

            dgvGantt.AllowUserToAddRows = false;
            dgvGantt.AllowUserToDeleteRows = false;

            dgvGantt.ReadOnly = true;

            dgvGantt.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            dgvGantt.MultiSelect = false;

            // -------------------------
            // STATISTICS SETTINGS
            // -------------------------
            dgvStats.EnableHeadersVisualStyles = false;

            dgvStats.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStats.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvStats.RowHeadersVisible = false;

            dgvStats.AllowUserToAddRows = false;
            dgvStats.AllowUserToDeleteRows = false;

            dgvStats.ReadOnly = true;

            dgvStats.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStats.MultiSelect = false;

            RunSRTN();
        }

        // -------------------------
        // SRTN SIMULATION
        // -------------------------
        private void RunSRTN()
        {
            int time = 0;
            int completed = 0;

            List<string> gantt = new List<string>();

            while (completed < processes.Count)
            {
                // Pick shortest remaining process
                var current = processes
                    .Where(p =>
                        p.ArrivalTime <= time &&
                        p.RemainingTime > 0)
                    .OrderBy(p => p.RemainingTime)
                    .ThenBy(p => p.ArrivalTime)
                    .ThenBy(p => p.ProcessID)
                    .FirstOrDefault();

                // CPU idle
                if (current == null)
                {
                    gantt.Add("IDLE");
                    time++;
                    continue;
                }

                // Add process to gantt
                gantt.Add(current.ProcessID);

                // Execute for 1 unit
                current.RemainingTime--;

                time++;

                // Process completed
                if (current.RemainingTime == 0)
                {
                    current.CompletionTime = time;

                    current.TurnaroundTime =
                        current.CompletionTime -
                        current.ArrivalTime;

                    current.WaitingTime =
                        current.TurnaroundTime -
                        current.BurstTime;

                    completed++;
                }
            }

            RenderGantt(gantt);
            RenderStats();
        }

        // -------------------------
        // GANTT CHART
        // -------------------------
        private void RenderGantt(List<string> gantt)
        {
            dgvGantt.Rows.Clear();
            dgvGantt.Columns.Clear();

            // Create columns dynamically
            for (int i = 0; i < gantt.Count; i++)
            {
                dgvGantt.Columns.Add(
                    "C" + i,
                    i.ToString()
                );

                dgvGantt.Columns[i].Width = 50;
            }

            // Add single row
            dgvGantt.Rows.Add();

            // Fill gantt chart
            for (int i = 0; i < gantt.Count; i++)
            {
                string pid = gantt[i];

                dgvGantt.Rows[0].Cells[i].Value = pid;

                Color c = GetColor(pid);

                dgvGantt.Rows[0].Cells[i]
                    .Style.BackColor = c;

                dgvGantt.Rows[0].Cells[i]
                    .Style.ForeColor = Color.Black;

                dgvGantt.Rows[0].Cells[i]
                    .Style.SelectionBackColor = c;

                dgvGantt.Rows[0].Cells[i]
                    .Style.SelectionForeColor = Color.Black;
            }

            dgvGantt.ClearSelection();
        }

        // -------------------------
        // PROCESS COLORS
        // -------------------------
        private Color GetColor(string pid)
        {
            switch (pid)
            {
                case "P1":
                    return Color.Red;

                case "P2":
                    return Color.Blue;

                case "P3":
                    return Color.Green;

                case "P4":
                    return Color.Yellow;

                case "P5":
                    return Color.Orange;

                default:
                    return Color.DimGray;
            }
        }

        // -------------------------
        // STATISTICS TABLE
        // -------------------------
        private void RenderStats()
        {
            dgvStats.Rows.Clear();

            double totalWT = 0;
            double totalTAT = 0;

            foreach (var p in processes)
            {
                dgvStats.Rows.Add(
                    p.ProcessID,
                    p.ArrivalTime + " msec",
                    p.BurstTime + " msec",
                    p.CompletionTime + " msec",
                    p.TurnaroundTime + " msec",
                    p.WaitingTime + " msec"
                );

                totalWT += p.WaitingTime;
                totalTAT += p.TurnaroundTime;
            }

            // Blank row
            dgvStats.Rows.Add(
                "",
                "",
                "",
                "",
                "",
                ""
            );

            // Average row
            dgvStats.Rows.Add(
                "AVG",
                "",
                "",
                "",
                (totalTAT / processes.Count)
                    .ToString("0.00") + " msec",

                (totalWT / processes.Count)
                    .ToString("0.00") + " msec"
            );

            // Auto resize
            dgvStats.AutoResizeRows();

            // Remove automatic selection
            dgvStats.ClearSelection();
        }

        // -------------------------
        // UNUSED EVENTS
        // -------------------------
        private void dgvGantt_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void dgvStats_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Program",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}