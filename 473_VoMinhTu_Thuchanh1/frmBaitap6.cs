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
    public partial class frmBaitap6 : Form
    {
        public frmBaitap6()
        {
            InitializeComponent();
        }

        private void btnVNDtoUSD_Click(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            try
            {
                if(string.IsNullOrWhiteSpace(txtTien.Text))
                {
                    errorProvider1.SetError(ctr, "Vui lòng nhập số tiền cần chuyển đổi!");
                    return;
                }
                if(double.Parse(txtTien.Text)< 21861)
                {
                    errorProvider1.SetError(ctr, "Số tiền phải lớn hơn hoặc bằng 21861 VND!");
                    return;
                }
                errorProvider1.Clear();
                double res = (double.Parse(txtTien.Text) / 21861);
                lblKetQua.Text=res.ToString("0.00") + " USD";
            }catch(Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUSDtoVND_Click(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            try
            {
                if (string.IsNullOrWhiteSpace(txtTien.Text))
                {
                    errorProvider1.SetError(ctr, "Vui lòng nhập số tiền cần chuyển đổi!");
                    return;
                }
                if(double.Parse(txtTien.Text) <= 0)
                {
                    errorProvider1.SetError(ctr, "Số tiền phải lớn hơn 0 USD!");
                    return;
                }
                errorProvider1.Clear();
                double res = (double.Parse(txtTien.Text) * 21861);
                lblKetQua.Text = res.ToString() + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVNDtoEUR_Click(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            try
            {
                if (string.IsNullOrWhiteSpace(txtTien.Text))
                {
                    errorProvider1.SetError(ctr, "Vui lòng nhập số tiền cần chuyển đổi!");
                    return;
                }
                if (double.Parse(txtTien.Text) < 27043)
                {
                    errorProvider1.SetError(ctr, "Số tiền phải lớn hơn hoặc bằng 27043 VND!");
                    return;
                }
                errorProvider1.Clear();
                double res = (double.Parse(txtTien.Text) / 27043);
                lblKetQua.Text = res.ToString("0.00") + " EUR";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEURtoVND_Click(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            try
            {
                if (string.IsNullOrWhiteSpace(txtTien.Text))
                {
                    errorProvider1.SetError(ctr, "Vui lòng nhập số tiền cần chuyển đổi!");
                    return;
                }
                if(double.Parse(txtTien.Text) <= 0)
                {
                    errorProvider1.SetError(ctr, "Số tiền phải lớn hơn 0 EUR!");
                    return;
                }
                errorProvider1.Clear();
                double res = (double.Parse(txtTien.Text) * 27043);
                lblKetQua.Text = res.ToString() + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmBaitap6_FormClosing(object sender, FormClosingEventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
