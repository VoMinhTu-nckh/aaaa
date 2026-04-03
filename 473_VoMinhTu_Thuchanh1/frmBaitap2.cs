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
    public partial class frmBaitap2 : Form
    {
        public frmBaitap2()
        {
            InitializeComponent();
        }
        private void txtYearOfBirth_TextChanged(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            if (ctr.Text.Length>0 && !char.IsDigit(ctr.Text[ctr.Text.Length-1]))
            {
                errorProvider.SetError(ctr, "Vui lòng nhập năm sinh hợp lệ!");
            }
            else
            {
                errorProvider.Clear();
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            MessageBox.Show("My Name is: "+txtYourName.Text + "\nAge: " + txtYearOfBirth.Text, "Thông tin cá nhân", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtYourName.Clear();
            txtYearOfBirth.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
                this.Close();
        }

        private void frmBaitap2_FormClosing(object sender, FormClosingEventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void txtYourName_Leave(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            if (ctr.Text.Trim().Length == 0)
            {
                errorProvider.SetError(txtYourName, "Vui lòng nhập tên của bạn!");
            }
            else
            {
                this.errorProvider.Clear();
            }
        }
    }
}
