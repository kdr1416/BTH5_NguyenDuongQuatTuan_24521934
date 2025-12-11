using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        //-------------Form load------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBoxFont();
            LoadComboBoxSize();
            LoadTxtShow();
            LoadBtnColor();
        }
        private void LoadComboBoxFont()
        {
            comboBoxFont.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFont.Items.Clear();
            foreach (FontFamily font in FontFamily.Families)
            {
                comboBoxFont.Items.Add(font.Name);
            }
            comboBoxFont.Text = txtShow.Font.Name;
            comboBoxFont.SelectedIndexChanged += ApplyFontAndSize;
        }
        private void LoadComboBoxSize()
        {
            comboBoxSize.Items.Clear();
            for (int i = 8; i <= 72; i += 2)
            {
                comboBoxSize.Items.Add(i.ToString());
            }
            comboBoxSize.Text = txtShow.Font.Size.ToString();
            comboBoxSize.SelectedIndexChanged += ApplyFontAndSize;
        }
        private void LoadTxtShow()
        {
            txtShow.Text = "Hello";
        }
        private void LoadBtnColor()
        {
            btnColor.BackColor = txtShow.ForeColor;
        }

        //----------------------------------------
        private void ApplyFontAndSize(object sender, EventArgs e) //gán vào sự kiện SelectedIndexChanged của cả 2 combobox
        {
            string fontName = comboBoxFont.Text;
            float fontSize = float.Parse(comboBoxSize.Text);
            FontStyle style = txtShow.Font.Style;
            txtShow.Font = new Font(fontName, fontSize, style);
        }

        private void ApplyFontStyle(object sender, EventArgs e)
        {
            FontStyle style = FontStyle.Regular;
            if (checkBoxBold.Checked)
            {
                style |= FontStyle.Bold;
            }
            if (checkBoxItalic.Checked)
            {
                style |= FontStyle.Italic;
            }
            if (checkBoxUnderline.Checked)
            {
                style |= FontStyle.Underline;
            }
            string fontName = comboBoxFont.Text;
            float fontSize = float.Parse(comboBoxSize.Text);
            txtShow.Font = new Font(fontName, fontSize, style);
        }
        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked && rb.Text == "Right")
            {
                txtShow.TextAlign = HorizontalAlignment.Right;
            }
            else if (rb.Checked && rb.Text == "Center")
            {
                txtShow.TextAlign = HorizontalAlignment.Center;
            }
            else
            {
                txtShow.TextAlign = HorizontalAlignment.Left;

            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            var colorDialog = new ColorDialog();
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                txtShow.ForeColor = colorDialog.Color;
                LoadBtnColor();
            }
        }
    }
}
