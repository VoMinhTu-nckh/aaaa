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
    public partial class frmBaitap3 : Form
    {
        public frmBaitap3()
        {
            InitializeComponent();
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            try
            {
                double so1 = Convert.ToDouble(txtSoThu1.Text);
                double so2 = Convert.ToDouble(txtSoThu2.Text);
                double kq = so1 + so2;
                txtKetqua.Text = kq.ToString();
                txtKetqua.ReadOnly = true;
            }
            catch (Exception ex) {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            try
            {
                double so1 = Convert.ToDouble(txtSoThu1.Text);
                double so2 = Convert.ToDouble(txtSoThu2.Text);
                double kq = so1 - so2;
                txtKetqua.Text = kq.ToString();
                txtKetqua.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            try
            {
                double so1 = Convert.ToDouble(txtSoThu1.Text);
                double so2 = Convert.ToDouble(txtSoThu2.Text);
                double kq = so1 * so2;
                txtKetqua.Text = kq.ToString();
                txtKetqua.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            try
            {
                double so1 = Convert.ToDouble(txtSoThu1.Text);
                double so2 = Convert.ToDouble(txtSoThu2.Text);
                if(so2==0|| so1 == 0)
                {
                    MessageBox.Show("Vui lòng nhập số hợp lệ! ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                double kq = so1 / so2;
                txtKetqua.Text = kq.ToString();
                txtKetqua.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
