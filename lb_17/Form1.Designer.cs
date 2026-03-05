namespace lb_17
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCreateMoney1 = new System.Windows.Forms.Button();
            this.lblMoney1Value = new System.Windows.Forms.TextBox();
            this.txtMoney1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblMoney2Value = new System.Windows.Forms.TextBox();
            this.lblFraction1Value = new System.Windows.Forms.TextBox();
            this.lblFraction2Value = new System.Windows.Forms.TextBox();
            this.txtMoney2 = new System.Windows.Forms.TextBox();
            this.txtFraction1 = new System.Windows.Forms.TextBox();
            this.txtFraction2 = new System.Windows.Forms.TextBox();
            this.btnCreateMoney2 = new System.Windows.Forms.Button();
            this.btnCreateFraction1 = new System.Windows.Forms.Button();
            this.btnCreateFraction2 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::lb_17.Properties.Resources.Знімок_екрана_2026_03_05_153116;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(634, 94);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnCreateMoney1
            // 
            this.btnCreateMoney1.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCreateMoney1.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnCreateMoney1.Location = new System.Drawing.Point(221, 102);
            this.btnCreateMoney1.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateMoney1.Name = "btnCreateMoney1";
            this.btnCreateMoney1.Size = new System.Drawing.Size(90, 33);
            this.btnCreateMoney1.TabIndex = 34;
            this.btnCreateMoney1.Text = "Створити";
            this.btnCreateMoney1.UseVisualStyleBackColor = false;
            this.btnCreateMoney1.Click += new System.EventHandler(this.BtnCreateMoney1_Click);
            // 
            // lblMoney1Value
            // 
            this.lblMoney1Value.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblMoney1Value.Enabled = false;
            this.lblMoney1Value.Location = new System.Drawing.Point(428, 105);
            this.lblMoney1Value.Margin = new System.Windows.Forms.Padding(2);
            this.lblMoney1Value.Multiline = true;
            this.lblMoney1Value.Name = "lblMoney1Value";
            this.lblMoney1Value.Size = new System.Drawing.Size(163, 20);
            this.lblMoney1Value.TabIndex = 33;
            // 
            // txtMoney1
            // 
            this.txtMoney1.Location = new System.Drawing.Point(80, 109);
            this.txtMoney1.Margin = new System.Windows.Forms.Padding(2);
            this.txtMoney1.Name = "txtMoney1";
            this.txtMoney1.Size = new System.Drawing.Size(96, 20);
            this.txtMoney1.TabIndex = 32;
            this.txtMoney1.Text = "0,0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 116);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 31;
            this.label2.Text = "Money 1:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 155);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Money 2:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 193);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 36;
            this.label3.Text = "Fraction 1:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 231);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 13);
            this.label4.TabIndex = 37;
            this.label4.Text = "Fraction 2:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(362, 112);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 38;
            this.label5.Text = "Поточне:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(362, 151);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 13);
            this.label6.TabIndex = 39;
            this.label6.Text = "Поточне:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(362, 189);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 13);
            this.label7.TabIndex = 40;
            this.label7.Text = "Поточне:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(362, 227);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 13);
            this.label8.TabIndex = 41;
            this.label8.Text = "Поточне:";
            // 
            // lblMoney2Value
            // 
            this.lblMoney2Value.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblMoney2Value.Enabled = false;
            this.lblMoney2Value.Location = new System.Drawing.Point(428, 144);
            this.lblMoney2Value.Margin = new System.Windows.Forms.Padding(2);
            this.lblMoney2Value.Multiline = true;
            this.lblMoney2Value.Name = "lblMoney2Value";
            this.lblMoney2Value.Size = new System.Drawing.Size(163, 20);
            this.lblMoney2Value.TabIndex = 42;
            // 
            // lblFraction1Value
            // 
            this.lblFraction1Value.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblFraction1Value.Enabled = false;
            this.lblFraction1Value.Location = new System.Drawing.Point(428, 182);
            this.lblFraction1Value.Margin = new System.Windows.Forms.Padding(2);
            this.lblFraction1Value.Multiline = true;
            this.lblFraction1Value.Name = "lblFraction1Value";
            this.lblFraction1Value.Size = new System.Drawing.Size(163, 20);
            this.lblFraction1Value.TabIndex = 43;
            // 
            // lblFraction2Value
            // 
            this.lblFraction2Value.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblFraction2Value.Enabled = false;
            this.lblFraction2Value.Location = new System.Drawing.Point(428, 220);
            this.lblFraction2Value.Margin = new System.Windows.Forms.Padding(2);
            this.lblFraction2Value.Multiline = true;
            this.lblFraction2Value.Name = "lblFraction2Value";
            this.lblFraction2Value.Size = new System.Drawing.Size(163, 20);
            this.lblFraction2Value.TabIndex = 44;
            // 
            // txtMoney2
            // 
            this.txtMoney2.Location = new System.Drawing.Point(80, 148);
            this.txtMoney2.Margin = new System.Windows.Forms.Padding(2);
            this.txtMoney2.Name = "txtMoney2";
            this.txtMoney2.Size = new System.Drawing.Size(96, 20);
            this.txtMoney2.TabIndex = 45;
            this.txtMoney2.Text = "0,0";
            // 
            // txtFraction1
            // 
            this.txtFraction1.Location = new System.Drawing.Point(80, 186);
            this.txtFraction1.Margin = new System.Windows.Forms.Padding(2);
            this.txtFraction1.Name = "txtFraction1";
            this.txtFraction1.Size = new System.Drawing.Size(96, 20);
            this.txtFraction1.TabIndex = 46;
            this.txtFraction1.Text = "0,0";
            // 
            // txtFraction2
            // 
            this.txtFraction2.Location = new System.Drawing.Point(80, 224);
            this.txtFraction2.Margin = new System.Windows.Forms.Padding(2);
            this.txtFraction2.Name = "txtFraction2";
            this.txtFraction2.Size = new System.Drawing.Size(96, 20);
            this.txtFraction2.TabIndex = 47;
            this.txtFraction2.Text = "0,0";
            // 
            // btnCreateMoney2
            // 
            this.btnCreateMoney2.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCreateMoney2.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnCreateMoney2.Location = new System.Drawing.Point(221, 141);
            this.btnCreateMoney2.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateMoney2.Name = "btnCreateMoney2";
            this.btnCreateMoney2.Size = new System.Drawing.Size(90, 33);
            this.btnCreateMoney2.TabIndex = 48;
            this.btnCreateMoney2.Text = "Створити";
            this.btnCreateMoney2.UseVisualStyleBackColor = false;
            this.btnCreateMoney2.Click += new System.EventHandler(this.BtnCreateMoney2_Click);
            // 
            // btnCreateFraction1
            // 
            this.btnCreateFraction1.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCreateFraction1.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnCreateFraction1.Location = new System.Drawing.Point(221, 179);
            this.btnCreateFraction1.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateFraction1.Name = "btnCreateFraction1";
            this.btnCreateFraction1.Size = new System.Drawing.Size(90, 33);
            this.btnCreateFraction1.TabIndex = 49;
            this.btnCreateFraction1.Text = "Створити";
            this.btnCreateFraction1.UseVisualStyleBackColor = false;
            this.btnCreateFraction1.Click += new System.EventHandler(this.BtnCreateFraction1_Click);
            // 
            // btnCreateFraction2
            // 
            this.btnCreateFraction2.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCreateFraction2.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnCreateFraction2.Location = new System.Drawing.Point(221, 217);
            this.btnCreateFraction2.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateFraction2.Name = "btnCreateFraction2";
            this.btnCreateFraction2.Size = new System.Drawing.Size(90, 33);
            this.btnCreateFraction2.TabIndex = 50;
            this.btnCreateFraction2.Text = "Створити";
            this.btnCreateFraction2.UseVisualStyleBackColor = false;
            this.btnCreateFraction2.Click += new System.EventHandler(this.BtnCreateFraction2_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Gainsboro;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAdd.Location = new System.Drawing.Point(36, 272);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 33);
            this.btnAdd.TabIndex = 51;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // btnSubtract
            // 
            this.btnSubtract.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSubtract.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnSubtract.Location = new System.Drawing.Point(152, 272);
            this.btnSubtract.Margin = new System.Windows.Forms.Padding(2);
            this.btnSubtract.Name = "btnSubtract";
            this.btnSubtract.Size = new System.Drawing.Size(90, 33);
            this.btnSubtract.TabIndex = 52;
            this.btnSubtract.Text = "Відняти";
            this.btnSubtract.UseVisualStyleBackColor = false;
            this.btnSubtract.Click += new System.EventHandler(this.BtnSubtract_Click);
            // 
            // btnMultiply
            // 
            this.btnMultiply.BackColor = System.Drawing.Color.Gainsboro;
            this.btnMultiply.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMultiply.Location = new System.Drawing.Point(265, 272);
            this.btnMultiply.Margin = new System.Windows.Forms.Padding(2);
            this.btnMultiply.Name = "btnMultiply";
            this.btnMultiply.Size = new System.Drawing.Size(90, 33);
            this.btnMultiply.TabIndex = 53;
            this.btnMultiply.Text = "Множити";
            this.btnMultiply.UseVisualStyleBackColor = false;
            this.btnMultiply.Click += new System.EventHandler(this.BtnMultiply_Click);
            // 
            // btnDivide
            // 
            this.btnDivide.BackColor = System.Drawing.Color.Gainsboro;
            this.btnDivide.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDivide.Location = new System.Drawing.Point(374, 272);
            this.btnDivide.Margin = new System.Windows.Forms.Padding(2);
            this.btnDivide.Name = "btnDivide";
            this.btnDivide.Size = new System.Drawing.Size(90, 33);
            this.btnDivide.TabIndex = 54;
            this.btnDivide.Text = "Ділити";
            this.btnDivide.UseVisualStyleBackColor = false;
            this.btnDivide.Click += new System.EventHandler(this.BtnDivide_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 342);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 55;
            this.label9.Text = "Результат:";
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblResult.Enabled = false;
            this.lblResult.Location = new System.Drawing.Point(107, 342);
            this.lblResult.Margin = new System.Windows.Forms.Padding(2);
            this.lblResult.Multiline = true;
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(214, 48);
            this.lblResult.TabIndex = 56;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnCreateFraction2);
            this.Controls.Add(this.btnCreateFraction1);
            this.Controls.Add(this.btnCreateMoney2);
            this.Controls.Add(this.txtFraction2);
            this.Controls.Add(this.txtFraction1);
            this.Controls.Add(this.txtMoney2);
            this.Controls.Add(this.lblFraction2Value);
            this.Controls.Add(this.lblFraction1Value);
            this.Controls.Add(this.lblMoney2Value);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCreateMoney1);
            this.Controls.Add(this.lblMoney1Value);
            this.Controls.Add(this.txtMoney1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnCreateMoney1;
        private System.Windows.Forms.TextBox lblMoney1Value;
        private System.Windows.Forms.TextBox txtMoney1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox lblMoney2Value;
        private System.Windows.Forms.TextBox lblFraction1Value;
        private System.Windows.Forms.TextBox lblFraction2Value;
        private System.Windows.Forms.TextBox txtMoney2;
        private System.Windows.Forms.TextBox txtFraction1;
        private System.Windows.Forms.TextBox txtFraction2;
        private System.Windows.Forms.Button btnCreateMoney2;
        private System.Windows.Forms.Button btnCreateFraction1;
        private System.Windows.Forms.Button btnCreateFraction2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox lblResult;
    }
}

