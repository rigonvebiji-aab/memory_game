using System;
using System.Windows.Forms;

namespace projekti01
{
    public partial class Finish : Form
    {
        public Finish()
        {
            InitializeComponent();
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            Form1 newGame = new Form1();
            newGame.Show();
            this.Close();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void Finish_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

    }
}
