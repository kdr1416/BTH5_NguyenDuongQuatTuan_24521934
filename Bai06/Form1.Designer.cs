namespace Bai06
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBoxFont = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // listBoxFont
            // 
            this.listBoxFont.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxFont.FormattingEnabled = true;
            this.listBoxFont.ItemHeight = 16;
            this.listBoxFont.Location = new System.Drawing.Point(0, 0);
            this.listBoxFont.Name = "listBoxFont";
            this.listBoxFont.Size = new System.Drawing.Size(800, 450);
            this.listBoxFont.TabIndex = 0;
            this.listBoxFont.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listBoxFont_DrawItem);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listBoxFont);
            this.Name = "Form1";
            this.Text = "AllFont";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxFont;
    }
}

