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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmBaitap1 frm1 = new frmBaitap1();
            frm1.ShowDialog();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            frmBaitap2 frm2 = new frmBaitap2();
            frm2.ShowDialog();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            frmBaitap3 frm3 = new frmBaitap3();
            frm3.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmBaitap4 frm4 = new frmBaitap4();
            frm4.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmBaitap5 frm5 = new frmBaitap5();
            frm5.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmBaitap6 frm6 = new frmBaitap6();
            frm6.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            frmBaitap7 frm7 = new frmBaitap7();
            frm7.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            frmCalculator frm8 = new frmCalculator();
            frm8.ShowDialog();
        }
    }
}
