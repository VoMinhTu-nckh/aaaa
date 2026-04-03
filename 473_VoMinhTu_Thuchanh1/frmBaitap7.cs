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
    public partial class frmBaitap7 : Form
    {
        public frmBaitap7()
        {
            InitializeComponent();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            string[] arr1= new string[10] { "Canh", "Tân", "Nhâm", "Quý", "Giáp", "Ất", "Bính", "Đinh", "Mậu", "Kỷ"};
            string[] arr2 = new string[12] { "Thân", "Dậu", "Tuất", "Hợi", "Tý", "Sửu", "Dần", "Mẹo", "Thìn", "Tỵ", "Ngọ", "Mùi"};
            int res=int.Parse(textNamDL.Text);
            int res1 = res % 10;
            int res2 = res % 12;
            textNAL.Text = arr1[res1] + " " + arr2[res2];
        }

        private void textNamDL_TextChanged(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            if (textNamDL.Text.Length > 0 && !char.IsDigit(textNamDL.Text[textNamDL.Text.Length - 1]))
            {
                errorProvider1.SetError(ctr, "Vui lòng nhập năm dương lịch hợp lệ!");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }
        }
    }
}
