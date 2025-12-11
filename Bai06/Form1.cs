using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadFont();
        }
        private void LoadFont()
        {
            var ifc = new InstalledFontCollection();
            listBoxFont.Items.Clear();
            listBoxFont.MeasureItem += (s, e) =>
            {
                if (e.Index >= 0)
                {
                    string fontName = listBoxFont.Items[e.Index].ToString();
                    using (Font font = new Font(fontName, 16))
                    {
                        SizeF size = e.Graphics.MeasureString(fontName, font);
                        e.ItemHeight = (int)size.Height + 2;
                        e.ItemWidth = (int)size.Width + 2;
                    }
                }
            };
            listBoxFont.DrawMode = DrawMode.OwnerDrawVariable;
            foreach (var font in ifc.Families)
            {
                listBoxFont.Items.Add(font.Name);
            }
        }
        private FontStyle PickStyle(string fontName)
        {
            FontFamily fontFamily = new FontFamily(fontName);
            if (fontFamily.IsStyleAvailable(FontStyle.Regular)) return FontStyle.Regular;
            if (fontFamily.IsStyleAvailable(FontStyle.Bold)) return FontStyle.Bold;
            if (fontFamily.IsStyleAvailable(FontStyle.Italic)) return FontStyle.Italic;
            return FontStyle.Regular;
        }
        private void listBoxFont_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index >= 0)
            {
                var fore = (e.State & DrawItemState.Selected) != 0
               ? SystemColors.HighlightText
               : SystemColors.ControlText;
                string fontName = listBoxFont.Items[e.Index].ToString();
                Font font;
                FontStyle style = PickStyle(fontName);
                font = new Font(fontName, 16f, style);
                using (font)
                {
                    TextRenderer.DrawText(e.Graphics, fontName, font, e.Bounds.Location, fore);
                }
                e.DrawFocusRectangle();
            }
        }
    }
}
