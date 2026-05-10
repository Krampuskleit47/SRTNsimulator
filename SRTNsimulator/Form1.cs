using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SRTNsimulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Optional: Centers the window on your monitor
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // --- Navigation Buttons ---

        private void btnProceed_Click(object sender, EventArgs e)
        {
            // Initializes the next page
            Form2 inputPage = new Form2();

            // Show the next page
            inputPage.Show();

            // Hide this landing page
            this.Hide();
        }

        private void btinExit_Click(object sender, EventArgs e)
        {
            // closes the application
            Application.Exit();
        }

        //--- Developer Photo Click Events ---

        private void picZamboangnon_Click(object sender, EventArgs e)
        {
            // Logic for Ryle Joshua
        }

        private void picVillarojo_Click(object sender, EventArgs e)
        {
            // Logic for Georgina
        }

        private void picGodinez_Click(object sender, EventArgs e)
        {
            // Logic for Jodena
        }

        private void picMontejo_Click(object sender, EventArgs e)
        {
            // Logic for Jerrylyn Mae
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // 
        }
    }
}