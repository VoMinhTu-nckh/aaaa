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
    public partial class frmBaitap1 : Form
    {
        public frmBaitap1()
        {
            InitializeComponent();
        }

        private void btnTinhTong_Click(object sender, EventArgs e)
        {
            try
            {
                int Tong = int.Parse(txtSohang1.Text) + int.Parse(txtSohang2.Text);
                txtTong.Text = Tong.ToString();
            }
            catch (Exception ex) { 
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
