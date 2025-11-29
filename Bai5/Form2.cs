using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form2 : Form
    {
        public Student StudentData
        {
            get;
            set;
        }
        public Form2()
        {
            InitializeComponent();
            if (cmbKhoa.Items.Count > 0) cmbKhoa.SelectedIndex = 0;
        }

        private void txtMSSV_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text) || string.IsNullOrEmpty(txtTen.Text) || string.IsNullOrEmpty(txtDiem.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
            }
            try
            {
                float diem = float.Parse(txtDiem.Text);
                StudentData = new Student(txtMSSV.Text, txtTen.Text, cmbKhoa.Text, diem);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Điểm phải là số!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}