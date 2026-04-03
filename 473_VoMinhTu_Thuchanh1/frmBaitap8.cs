using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh1
{
    public partial class frmCalculator : Form
    {
        double A, B, K, Q;

        private void btnOp_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;
            A=Convert.ToDouble(txtResult.Text);
            txtResult.Text = "";
            Op=bt.Text[0];
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;
            A = Convert.ToDouble(txtResult.Text);
            txtResult.Text = "";
            Op = bt.Text[0];
        }

        private void btnMuti_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;
            A = Convert.ToDouble(txtResult.Text);
            txtResult.Text = "";
            Op = bt.Text[0];
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;
            A = Convert.ToDouble(txtResult.Text);
            txtResult.Text = "";
            Op = bt.Text[0];
        }

        private void btnCal_Click(object sender, EventArgs e)
        {
            B = Convert.ToDouble(txtResult.Text);
            switch(Op)
            {
                case '+':
                    K = A + B;
                    break;
                case '-':
                    K = A - B;
                    break;
                case '*':
                    K = A * B;
                    break;
                case '/':
                    if (B != 0)
                        K = A / B;
                    else
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    break;
            }
            txtResult.Text = K.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtResult.Clear();
        }

        private void btnNumber_Click(object sender, EventArgs e)
        {
            Button bt =(Button)sender;
            txtResult.Text += bt.Text;
        }

        char Op;
        public frmCalculator()
        {
            InitializeComponent();
        }
    }
}
