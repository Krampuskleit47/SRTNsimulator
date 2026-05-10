namespace SRTNsimulator
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lblGanttChart = new System.Windows.Forms.Label();
            this.lblStatistics = new System.Windows.Forms.Label();
            this.dgvGantt = new System.Windows.Forms.DataGridView();
            this.P1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.P2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.P3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.P4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.P5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvStats = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEnd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGantt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(321, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "SRTN Output";
            // 
            // lblGanttChart
            // 
            this.lblGanttChart.AutoSize = true;
            this.lblGanttChart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGanttChart.Location = new System.Drawing.Point(82, 64);
            this.lblGanttChart.Name = "lblGanttChart";
            this.lblGanttChart.Size = new System.Drawing.Size(88, 18);
            this.lblGanttChart.TabIndex = 1;
            this.lblGanttChart.Text = "Gantt Chart:";
            // 
            // lblStatistics
            // 
            this.lblStatistics.AutoSize = true;
            this.lblStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatistics.Location = new System.Drawing.Point(82, 173);
            this.lblStatistics.Name = "lblStatistics";
            this.lblStatistics.Size = new System.Drawing.Size(72, 18);
            this.lblStatistics.TabIndex = 3;
            this.lblStatistics.Text = "Statistics:";
            // 
            // dgvGantt
            // 
            this.dgvGantt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGantt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.P1,
            this.P2,
            this.P3,
            this.P4,
            this.P5});
            this.dgvGantt.Location = new System.Drawing.Point(85, 100);
            this.dgvGantt.Name = "dgvGantt";
            this.dgvGantt.RowHeadersWidth = 51;
            this.dgvGantt.RowTemplate.Height = 24;
            this.dgvGantt.Size = new System.Drawing.Size(677, 70);
            this.dgvGantt.TabIndex = 4;
            this.dgvGantt.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGantt_CellContentClick);
            // 
            // P1
            // 
            this.P1.HeaderText = "P1";
            this.P1.MinimumWidth = 6;
            this.P1.Name = "P1";
            this.P1.Width = 125;
            // 
            // P2
            // 
            this.P2.HeaderText = "P2";
            this.P2.MinimumWidth = 6;
            this.P2.Name = "P2";
            this.P2.Width = 125;
            // 
            // P3
            // 
            this.P3.HeaderText = "P3";
            this.P3.MinimumWidth = 6;
            this.P3.Name = "P3";
            this.P3.Width = 125;
            // 
            // P4
            // 
            this.P4.HeaderText = "P4";
            this.P4.MinimumWidth = 6;
            this.P4.Name = "P4";
            this.P4.Width = 125;
            // 
            // P5
            // 
            this.P5.HeaderText = "P5";
            this.P5.MinimumWidth = 6;
            this.P5.Name = "P5";
            this.P5.Width = 125;
            // 
            // dgvStats
            // 
            this.dgvStats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStats.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.AT,
            this.BT,
            this.CT,
            this.TAT,
            this.WT});
            this.dgvStats.Location = new System.Drawing.Point(85, 194);
            this.dgvStats.Name = "dgvStats";
            this.dgvStats.RowHeadersWidth = 51;
            this.dgvStats.RowTemplate.Height = 24;
            this.dgvStats.Size = new System.Drawing.Size(662, 243);
            this.dgvStats.TabIndex = 5;
            this.dgvStats.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStats_CellContentClick);
            // 
            // ID
            // 
            this.ID.HeaderText = "P I.D";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.Width = 125;
            // 
            // AT
            // 
            this.AT.HeaderText = "Arrival Time";
            this.AT.MinimumWidth = 6;
            this.AT.Name = "AT";
            this.AT.Width = 125;
            // 
            // BT
            // 
            this.BT.HeaderText = "Burst Time";
            this.BT.MinimumWidth = 6;
            this.BT.Name = "BT";
            this.BT.Width = 125;
            // 
            // CT
            // 
            this.CT.HeaderText = "Completion Time";
            this.CT.MinimumWidth = 6;
            this.CT.Name = "CT";
            this.CT.Width = 125;
            // 
            // TAT
            // 
            this.TAT.HeaderText = "Turn Around Time (TAT)";
            this.TAT.MinimumWidth = 6;
            this.TAT.Name = "TAT";
            this.TAT.Width = 125;
            // 
            // WT
            // 
            this.WT.HeaderText = "Waiting Time(WT)";
            this.WT.MinimumWidth = 6;
            this.WT.Name = "WT";
            this.WT.Width = 125;
            // 
            // btnEnd
            // 
            this.btnEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnEnd.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEnd.Location = new System.Drawing.Point(363, 453);
            this.btnEnd.Name = "btnEnd";
            this.btnEnd.Size = new System.Drawing.Size(101, 41);
            this.btnEnd.TabIndex = 6;
            this.btnEnd.Text = "End Program";
            this.btnEnd.UseVisualStyleBackColor = false;
            this.btnEnd.Click += new System.EventHandler(this.btnEnd_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(804, 528);
            this.Controls.Add(this.btnEnd);
            this.Controls.Add(this.dgvStats);
            this.Controls.Add(this.dgvGantt);
            this.Controls.Add(this.lblStatistics);
            this.Controls.Add(this.lblGanttChart);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "Form3";
            this.Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGantt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGanttChart;
        private System.Windows.Forms.Label lblStatistics;
        private System.Windows.Forms.DataGridView dgvGantt;
        private System.Windows.Forms.DataGridViewTextBoxColumn P1;
        private System.Windows.Forms.DataGridViewTextBoxColumn P2;
        private System.Windows.Forms.DataGridViewTextBoxColumn P3;
        private System.Windows.Forms.DataGridViewTextBoxColumn P4;
        private System.Windows.Forms.DataGridViewTextBoxColumn P5;
        private System.Windows.Forms.DataGridView dgvStats;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AT;
        private System.Windows.Forms.DataGridViewTextBoxColumn BT;
        private System.Windows.Forms.DataGridViewTextBoxColumn CT;
        private System.Windows.Forms.DataGridViewTextBoxColumn TAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn WT;
        private System.Windows.Forms.Button btnEnd;
    }
}