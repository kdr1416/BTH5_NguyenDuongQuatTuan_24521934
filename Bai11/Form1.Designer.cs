namespace Bai11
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
            this.panelControl = new System.Windows.Forms.Panel();
            this.panelPaint = new System.Windows.Forms.Panel();
            this.groupBoxShapes = new System.Windows.Forms.GroupBox();
            this.groupBoxPen = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radLine = new System.Windows.Forms.RadioButton();
            this.radRec = new System.Windows.Forms.RadioButton();
            this.radEllipse = new System.Windows.Forms.RadioButton();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtWid = new System.Windows.Forms.TextBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.radSolic = new System.Windows.Forms.RadioButton();
            this.radHatch = new System.Windows.Forms.RadioButton();
            this.radTexture = new System.Windows.Forms.RadioButton();
            this.radLinearG = new System.Windows.Forms.RadioButton();
            this.panelControl.SuspendLayout();
            this.groupBoxShapes.SuspendLayout();
            this.groupBoxPen.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelControl
            // 
            this.panelControl.Controls.Add(this.groupBox1);
            this.panelControl.Controls.Add(this.groupBoxPen);
            this.panelControl.Controls.Add(this.groupBoxShapes);
            this.panelControl.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelControl.Location = new System.Drawing.Point(0, 0);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(242, 468);
            this.panelControl.TabIndex = 0;
            // 
            // panelPaint
            // 
            this.panelPaint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPaint.Location = new System.Drawing.Point(242, 0);
            this.panelPaint.Name = "panelPaint";
            this.panelPaint.Size = new System.Drawing.Size(558, 468);
            this.panelPaint.TabIndex = 1;
            this.panelPaint.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelPaint_MouseClick);
            // 
            // groupBoxShapes
            // 
            this.groupBoxShapes.Controls.Add(this.radEllipse);
            this.groupBoxShapes.Controls.Add(this.radRec);
            this.groupBoxShapes.Controls.Add(this.radLine);
            this.groupBoxShapes.Location = new System.Drawing.Point(12, 12);
            this.groupBoxShapes.Name = "groupBoxShapes";
            this.groupBoxShapes.Size = new System.Drawing.Size(200, 126);
            this.groupBoxShapes.TabIndex = 0;
            this.groupBoxShapes.TabStop = false;
            this.groupBoxShapes.Text = "Shapes";
            // 
            // groupBoxPen
            // 
            this.groupBoxPen.Controls.Add(this.btnColor);
            this.groupBoxPen.Controls.Add(this.txtWid);
            this.groupBoxPen.Controls.Add(this.lblWidth);
            this.groupBoxPen.Location = new System.Drawing.Point(12, 175);
            this.groupBoxPen.Name = "groupBoxPen";
            this.groupBoxPen.Size = new System.Drawing.Size(200, 89);
            this.groupBoxPen.TabIndex = 1;
            this.groupBoxPen.TabStop = false;
            this.groupBoxPen.Text = "Pen";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radLinearG);
            this.groupBox1.Controls.Add(this.radTexture);
            this.groupBox1.Controls.Add(this.radHatch);
            this.groupBox1.Controls.Add(this.radSolic);
            this.groupBox1.Location = new System.Drawing.Point(12, 302);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 150);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Brushes";
            // 
            // radLine
            // 
            this.radLine.AutoSize = true;
            this.radLine.Location = new System.Drawing.Point(23, 31);
            this.radLine.Name = "radLine";
            this.radLine.Size = new System.Drawing.Size(53, 20);
            this.radLine.TabIndex = 0;
            this.radLine.TabStop = true;
            this.radLine.Text = "Line";
            this.radLine.UseVisualStyleBackColor = true;
            // 
            // radRec
            // 
            this.radRec.AutoSize = true;
            this.radRec.Location = new System.Drawing.Point(23, 57);
            this.radRec.Name = "radRec";
            this.radRec.Size = new System.Drawing.Size(90, 20);
            this.radRec.TabIndex = 1;
            this.radRec.TabStop = true;
            this.radRec.Text = "Rectangle";
            this.radRec.UseVisualStyleBackColor = true;
            // 
            // radEllipse
            // 
            this.radEllipse.AutoSize = true;
            this.radEllipse.Location = new System.Drawing.Point(23, 83);
            this.radEllipse.Name = "radEllipse";
            this.radEllipse.Size = new System.Drawing.Size(69, 20);
            this.radEllipse.TabIndex = 2;
            this.radEllipse.TabStop = true;
            this.radEllipse.Text = "Ellipse";
            this.radEllipse.UseVisualStyleBackColor = true;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(23, 22);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(44, 16);
            this.lblWidth.TabIndex = 0;
            this.lblWidth.Text = "Width:";
            // 
            // txtWid
            // 
            this.txtWid.Location = new System.Drawing.Point(74, 15);
            this.txtWid.Name = "txtWid";
            this.txtWid.Size = new System.Drawing.Size(76, 22);
            this.txtWid.TabIndex = 1;
            // 
            // btnColor
            // 
            this.btnColor.Location = new System.Drawing.Point(48, 52);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(75, 23);
            this.btnColor.TabIndex = 2;
            this.btnColor.Text = "Color...";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click_1);
            // 
            // radSolic
            // 
            this.radSolic.AutoSize = true;
            this.radSolic.Location = new System.Drawing.Point(26, 31);
            this.radSolic.Name = "radSolic";
            this.radSolic.Size = new System.Drawing.Size(92, 20);
            this.radSolic.TabIndex = 1;
            this.radSolic.TabStop = true;
            this.radSolic.Text = "SolicBrush";
            this.radSolic.UseVisualStyleBackColor = true;
            // 
            // radHatch
            // 
            this.radHatch.AutoSize = true;
            this.radHatch.Location = new System.Drawing.Point(26, 57);
            this.radHatch.Name = "radHatch";
            this.radHatch.Size = new System.Drawing.Size(97, 20);
            this.radHatch.TabIndex = 2;
            this.radHatch.TabStop = true;
            this.radHatch.Text = "HatchBrush";
            this.radHatch.UseVisualStyleBackColor = true;
            // 
            // radTexture
            // 
            this.radTexture.AutoSize = true;
            this.radTexture.Location = new System.Drawing.Point(26, 83);
            this.radTexture.Name = "radTexture";
            this.radTexture.Size = new System.Drawing.Size(107, 20);
            this.radTexture.TabIndex = 3;
            this.radTexture.TabStop = true;
            this.radTexture.Text = "TextureBrush";
            this.radTexture.UseVisualStyleBackColor = true;
            // 
            // radLinearG
            // 
            this.radLinearG.AutoSize = true;
            this.radLinearG.Location = new System.Drawing.Point(26, 109);
            this.radLinearG.Name = "radLinearG";
            this.radLinearG.Size = new System.Drawing.Size(150, 20);
            this.radLinearG.TabIndex = 4;
            this.radLinearG.TabStop = true;
            this.radLinearG.Text = "LinearGradientBrush";
            this.radLinearG.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 468);
            this.Controls.Add(this.panelPaint);
            this.Controls.Add(this.panelControl);
            this.Name = "Form1";
            this.Text = "Bai11";
            this.panelControl.ResumeLayout(false);
            this.groupBoxShapes.ResumeLayout(false);
            this.groupBoxShapes.PerformLayout();
            this.groupBoxPen.ResumeLayout(false);
            this.groupBoxPen.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.GroupBox groupBoxPen;
        private System.Windows.Forms.GroupBox groupBoxShapes;
        private System.Windows.Forms.Panel panelPaint;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.RadioButton radEllipse;
        private System.Windows.Forms.RadioButton radRec;
        private System.Windows.Forms.RadioButton radLine;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.TextBox txtWid;
        private System.Windows.Forms.RadioButton radLinearG;
        private System.Windows.Forms.RadioButton radTexture;
        private System.Windows.Forms.RadioButton radHatch;
        private System.Windows.Forms.RadioButton radSolic;
    }
}

