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
    public partial class Form1 : Form
    {
        List<Student> listStudent = new List<Student>();
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BindGrid(listStudent);
        }
        private void BindGrid(List<Student> students)
        {
            dgvSinhVien.Rows.Clear();
            int stt = 1;
            foreach (var item in students)
            {
                int index = dgvSinhVien.Rows.Add();
                dgvSinhVien.Rows[index].Cells[0].Value = stt++;
                dgvSinhVien.Rows[index].Cells[1].Value = item.MaSo;
                dgvSinhVien.Rows[index].Cells[2].Value = item.HoTen;
                dgvSinhVien.Rows[index].Cells[3].Value = item.Khoa;
                dgvSinhVien.Rows[index].Cells[4].Value = item.DiemTB;
            }
        }

        private void tsTxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = tsTxtTimKiem.Text.ToLower();
            if (string.IsNullOrEmpty(keyword))
            {
                BindGrid(listStudent);
            }
            else
            {
                var search = listStudent.Where(s => s.HoTen.ToLower().Contains(keyword)).ToList();
                BindGrid(search);
            }
        }

        private void tsBtnThem_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            if (f.ShowDialog() == DialogResult.OK)
            {
                listStudent.Add(f.StudentData);
                BindGrid(listStudent);
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}