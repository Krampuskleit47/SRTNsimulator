namespace SRTNsimulator
{
    partial class Form2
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
            this.txtArrivalTime = new System.Windows.Forms.TextBox();
            this.txtBurstTime = new System.Windows.Forms.TextBox();
            this.btnAddJob = new System.Windows.Forms.Button();
            this.lblArrivalTime = new System.Windows.Forms.Label();
            this.lblBurstTime = new System.Windows.Forms.Label();
            this.txtInputDislay = new System.Windows.Forms.RichTextBox();
            this.btnShowOutput = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(210, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(380, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enter The Following To Simulate";
            // 
            // txtArrivalTime
            // 
            this.txtArrivalTime.Location = new System.Drawing.Point(215, 124);
            this.txtArrivalTime.Name = "txtArrivalTime";
            this.txtArrivalTime.Size = new System.Drawing.Size(158, 22);
            this.txtArrivalTime.TabIndex = 1;
            this.txtArrivalTime.TextChanged += new System.EventHandler(this.txtArrivalTime_TextChanged);
            // 
            // txtBurstTime
            // 
            this.txtBurstTime.Location = new System.Drawing.Point(432, 124);
            this.txtBurstTime.Name = "txtBurstTime";
            this.txtBurstTime.Size = new System.Drawing.Size(158, 22);
            this.txtBurstTime.TabIndex = 2;
            this.txtBurstTime.TextChanged += new System.EventHandler(this.txtBurstTime_TextChanged);
            // 
            // btnAddJob
            // 
            this.btnAddJob.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAddJob.Location = new System.Drawing.Point(347, 190);
            this.btnAddJob.Name = "btnAddJob";
            this.btnAddJob.Size = new System.Drawing.Size(117, 34);
            this.btnAddJob.TabIndex = 3;
            this.btnAddJob.Text = "Add Job";
            this.btnAddJob.UseVisualStyleBackColor = false;
            this.btnAddJob.Click += new System.EventHandler(this.btnAddJob_Click);
            // 
            // lblArrivalTime
            // 
            this.lblArrivalTime.AutoSize = true;
            this.lblArrivalTime.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblArrivalTime.Location = new System.Drawing.Point(238, 149);
            this.lblArrivalTime.Name = "lblArrivalTime";
            this.lblArrivalTime.Size = new System.Drawing.Size(113, 16);
            this.lblArrivalTime.TabIndex = 4;
            this.lblArrivalTime.Text = "Enter Arrival Time";
            this.lblArrivalTime.Click += new System.EventHandler(this.lblArrivalTime_Click);
            // 
            // lblBurstTime
            // 
            this.lblBurstTime.AutoSize = true;
            this.lblBurstTime.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblBurstTime.Location = new System.Drawing.Point(460, 149);
            this.lblBurstTime.Name = "lblBurstTime";
            this.lblBurstTime.Size = new System.Drawing.Size(105, 16);
            this.lblBurstTime.TabIndex = 5;
            this.lblBurstTime.Text = "Enter Burst Time";
            this.lblBurstTime.Click += new System.EventHandler(this.lblBurstTime_Click);
            // 
            // txtInputDislay
            // 
            this.txtInputDislay.BackColor = System.Drawing.Color.Black;
            this.txtInputDislay.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInputDislay.Location = new System.Drawing.Point(215, 243);
            this.txtInputDislay.Name = "txtInputDislay";
            this.txtInputDislay.Size = new System.Drawing.Size(375, 149);
            this.txtInputDislay.TabIndex = 6;
            this.txtInputDislay.Text = "";
            this.txtInputDislay.TextChanged += new System.EventHandler(this.txtInputDislay_TextChanged);
            // 
            // btnShowOutput
            // 
            this.btnShowOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnShowOutput.Location = new System.Drawing.Point(347, 398);
            this.btnShowOutput.Name = "btnShowOutput";
            this.btnShowOutput.Size = new System.Drawing.Size(117, 34);
            this.btnShowOutput.TabIndex = 7;
            this.btnShowOutput.Text = "Show Output";
            this.btnShowOutput.UseVisualStyleBackColor = false;
            this.btnShowOutput.Click += new System.EventHandler(this.btnShowOutput_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(805, 449);
            this.Controls.Add(this.btnShowOutput);
            this.Controls.Add(this.txtInputDislay);
            this.Controls.Add(this.lblBurstTime);
            this.Controls.Add(this.lblArrivalTime);
            this.Controls.Add(this.btnAddJob);
            this.Controls.Add(this.txtBurstTime);
            this.Controls.Add(this.txtArrivalTime);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtArrivalTime;
        private System.Windows.Forms.TextBox txtBurstTime;
        private System.Windows.Forms.Button btnAddJob;
        private System.Windows.Forms.Label lblArrivalTime;
        private System.Windows.Forms.Label lblBurstTime;
        private System.Windows.Forms.RichTextBox txtInputDislay;
        private System.Windows.Forms.Button btnShowOutput;
    }
}