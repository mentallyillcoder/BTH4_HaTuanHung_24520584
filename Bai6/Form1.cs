using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnChonNguon_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            folderDlg.Description = "Chọn thư mục nguồn";
            if (folderDlg.ShowDialog() == DialogResult.OK)
            {
                txtSource.Text = folderDlg.SelectedPath;
            }
        }

        private void btnChonDich_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            folderDlg.Description = "Chọn thư mục đích";
            if (folderDlg.ShowDialog() == DialogResult.OK)
            {
                txtDest.Text = folderDlg.SelectedPath;
            }
        }

        private async void button3_Click_1(object sender, EventArgs e)
        {
            string sourceDir = txtSource.Text;
            string destDir = txtDest.Text;

            if (string.IsNullOrEmpty(sourceDir) || string.IsNullOrEmpty(destDir))
            {
                MessageBox.Show("Vui lòng chọn đầy đủ đường dẫn nguồn và đích!");
                return;
            }

            if (!Directory.Exists(sourceDir))
            {
                MessageBox.Show("Thư mục nguồn không tồn tại!");
                return;
            }

            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            string[] files = Directory.GetFiles(sourceDir);

            progressBar1.Minimum = 0;
            progressBar1.Maximum = files.Length;
            progressBar1.Value = 0;

            btnSaoChep.Enabled = false;

            try
            {
                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(destDir, fileName);
                    lblStatus.Text = "Đang sao chép: " + fileName;
                    await Task.Run(() => {
                        File.Copy(file, destFile, true);
                    });

                    // Tăng thanh tiến trình
                    progressBar1.Value++;
                }

                MessageBox.Show("Sao chép hoàn tất!");
                lblStatus.Text = "Đã hoàn tất.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
            finally
            {
                // Mở lại nút bấm sau khi xong
                btnSaoChep.Enabled = true;
                progressBar1.Value = 0; // Reset thanh
            }

        }
    }
}