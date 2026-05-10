using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace SRTNsimulator
{
    public partial class Form2 : Form
    {
        int processCounter = 1;

        List<int> burstTimes = new List<int>();
        List<int> arrivalTimes = new List<int>();

        public Form2()
        {
            InitializeComponent();
            txtBurstTime.Focus();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // -------------------------
        // ADD PROCESS BUTTON
        // -------------------------
        private void btnAddJob_Click(object sender, EventArgs e)
        {
            int burstTime;
            int arrivalTime;

            if (!int.TryParse(txtBurstTime.Text, out burstTime) ||
                !int.TryParse(txtArrivalTime.Text, out arrivalTime))
            {
                MessageBox.Show("Enter valid numbers.");
                return;
            }

            if (burstTime < 3 || burstTime > 20)
            {
                MessageBox.Show("Burst Time must be 3–20.");
                return;
            }

            if (arrivalTime < 0 || arrivalTime > 20)
            {
                MessageBox.Show("Arrival Time must be 0–20.");
                return;
            }

            if (burstTimes.Count >= 5)
            {
                MessageBox.Show("Maximum 5 processes only.");
                return;
            }

            burstTimes.Add(burstTime);
            arrivalTimes.Add(arrivalTime);

            txtInputDislay.AppendText(
                $"P{processCounter}\n" +
                 $"Arrival Time: {arrivalTime} msec\n" +
                 $"Burst Time: {burstTime} msec\n" +
                     "----------------------\n"
 );

            processCounter++;

            txtBurstTime.Clear();
            txtArrivalTime.Clear();
            txtBurstTime.Focus();
        }

        // -------------------------
        // SHOW OUTPUT → FORM 3
        // -------------------------
        private void btnShowOutput_Click(object sender, EventArgs e)
        {
            if (burstTimes.Count < 3)
            {
                MessageBox.Show("Minimum 3 processes required.");
                return;
            }

            List<Process> processes = new List<Process>();

            for (int i = 0; i < burstTimes.Count; i++)
            {
                processes.Add(new Process
                {
                    ProcessID = "P" + (i + 1),
                    BurstTime = burstTimes[i],
                    ArrivalTime = arrivalTimes[i],
                    RemainingTime = burstTimes[i]
                });
            }

            Form3 f3 = new Form3(processes);
            f3.Show();
            this.Hide();
        }

        // -------------------------
        // UNUSED EVENTS
        // -------------------------
        private void txtInputDislay_TextChanged(object sender, EventArgs e) { }
        private void lblArrivalTime_Click(object sender, EventArgs e) { }
        private void txtArrivalTime_TextChanged(object sender, EventArgs e) { }
        private void lblBurstTime_Click(object sender, EventArgs e) { }
        private void txtBurstTime_TextChanged(object sender, EventArgs e) { }
    }
}