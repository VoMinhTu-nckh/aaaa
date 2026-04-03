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
    public partial class frmBaitap5 : Form
    {
        public frmBaitap5()
        {
            InitializeComponent();
        }
        public int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        public int BCNN(int a, int b)
        {
            return (a * b) / UCLN(a, b);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textSoA.Text, out int soA) || !int.TryParse(textSoB.Text, out int soB))
                {
                    MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (soA <= 0 || soB <= 0)
                {
                    MessageBox.Show("Vui lòng nhập số nguyên dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int res = UCLN(soA, soB);
                textUocSoChungLonNhat.Text = res.ToString();
                res = BCNN(soA, soB);
                textBoiSoChungNhoNhat.Text = res.ToString();
                textBoiSoChungNhoNhat.ReadOnly = true;
                textUocSoChungLonNhat.ReadOnly = true;
            }
            catch (Exception ex)
            { 
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            textSoA.Clear();
            textSoB.Clear();
            textBoiSoChungNhoNhat.Clear();
            textUocSoChungLonNhat.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var res=MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(res== DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
