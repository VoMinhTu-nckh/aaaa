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
    public partial class frmBaitap4 : Form
    {
        public frmBaitap4()
        {
            InitializeComponent();
        }

        private void btnTinhNghiem_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(txtThamSoA.Text);
                double b = Convert.ToDouble(txtThamSoB.Text);
                if (a == 0)
                {
                    if (b == 0)
                    {
                        txtNghiem.Text = "Phương trình vô số nghiệm";
                    }
                    else
                    {
                        txtNghiem.Text = "Phương trình vô nghiệm";
                    }
                }
                else
                {
                    double x = -b / a;
                    txtNghiem.Text = "x =" + x.ToString();
                }
            } catch(Exception ex)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ! " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
