using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai4
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
            int[] sizes = {
        8,
        9,
        10,
        11,
        12,
        14,
        16,
        18,
        20,
        22,
        24,
        26,
        28,
        36,
        48,
        72
      };
            foreach (int size in sizes)
            {
                cmbSizes.Items.Add(size);
            }
            cmbSizes.SelectedItem = 14;
            cmbFonts.SelectedItem = "Tahoma";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void mnuMoi_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            currentFilePath = "";
            cmbFonts.SelectedItem = "Tahoma";
            cmbSizes.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void mnuMo_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Text Files (*.txt)|*.txt|RTF Files (*.rtf)|*.rtf";
            if (op.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = op.FileName;
                try
                {
                    if (currentFilePath.EndsWith(".rtf"))
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Mở văn bản thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi mở file: " + ex.Message);
                }
            }
        }

        private void mnuLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog sv = new SaveFileDialog();
                sv.Filter = "RTF Files (*.rtf)|*.rtf";
                if (sv.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = sv.FileName;
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo");
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void ChangeFontOrSize()
        {
            if (richTextBox1.SelectionFont == null) return;
            string fontName = cmbFonts.Text;
            float fontSize = 14;
            if (!float.TryParse(cmbSizes.Text, out fontSize)) fontSize = 14;
            FontStyle currentStyle = richTextBox1.SelectionFont.Style;

            richTextBox1.SelectionFont = new Font(fontName, fontSize, currentStyle);
        }

        private void cmbFonts_Click(object sender, EventArgs e)
        {

        }
        private void cmbSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeFontOrSize();
        }
        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }
        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }
        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }
        private void ToggleStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont == null) return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
                newStyle = currentFont.Style & ~style;
            else
                newStyle = currentFont.Style | style;

            richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
        }

        private void địnhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.ShowColor = true;
            fontDialog.Font = richTextBox1.SelectionFont;
            fontDialog.Color = richTextBox1.SelectionColor;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog.Font;
                richTextBox1.SelectionColor = fontDialog.Color;
            }
        }

        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}