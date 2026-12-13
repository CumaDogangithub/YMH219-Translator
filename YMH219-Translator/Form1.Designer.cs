namespace YMH219_Translator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbKaynakDil = new ComboBox();
            this.cmbHedefDil = new ComboBox();
            this.txtKaynakMetin = new TextBox();
            this.txtHedefMetin = new TextBox();
            lblDurum = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnCevir = new Button();
            SuspendLayout();
            // 
            // cmbKaynakDil
            // 
            this.cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.FormattingEnabled = true;
            this.cmbKaynakDil.Location = new Point(117, 45);
            this.cmbKaynakDil.Name = "cmbKaynakDil";
            this.cmbKaynakDil.Size = new Size(121, 23);
            this.cmbKaynakDil.TabIndex = 0;
            this.cmbKaynakDil.SelectedIndexChanged += this.comboBox1_SelectedIndexChanged;
            // 
            // cmbHedefDil
            // 
            this.cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHedefDil.FormattingEnabled = true;
            this.cmbHedefDil.Location = new Point(523, 45);
            this.cmbHedefDil.Name = "cmbHedefDil";
            this.cmbHedefDil.Size = new Size(121, 23);
            this.cmbHedefDil.TabIndex = 1;
            // 
            // txtKaynakMetin
            // 
            this.txtKaynakMetin.Location = new Point(117, 110);
            this.txtKaynakMetin.Multiline = true;
            this.txtKaynakMetin.Name = "txtKaynakMetin";
            this.txtKaynakMetin.Size = new Size(100, 23);
            this.txtKaynakMetin.TabIndex = 2;
            // 
            // txtHedefMetin
            // 
            this.txtHedefMetin.Location = new Point(523, 99);
            this.txtHedefMetin.Multiline = true;
            this.txtHedefMetin.Name = "txtHedefMetin";
            this.txtHedefMetin.ReadOnly = true;
            this.txtHedefMetin.Size = new Size(100, 23);
            this.txtHedefMetin.TabIndex = 3;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(117, 570);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(38, 15);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(117, 27);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 5;
            label2.Text = "Kaynak Dil";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(523, 27);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 6;
            label3.Text = "Hedef Dil";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(117, 92);
            label4.Name = "label4";
            label4.Size = new Size(98, 15);
            label4.TabIndex = 7;
            label4.Text = "Kaynak Dil Girdisi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(523, 81);
            label5.Name = "label5";
            label5.Size = new Size(91, 15);
            label5.TabIndex = 8;
            label5.Text = "Hedef Dil Çıktısı";
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(392, 188);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(75, 23);
            btnCevir.TabIndex = 9;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1312, 624);
            Controls.Add(btnCevir);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblDurum);
            Controls.Add(this.txtHedefMetin);
            Controls.Add(this.txtKaynakMetin);
            Controls.Add(this.cmbHedefDil);
            Controls.Add(this.cmbKaynakDil);
            Name = "Form1";
            Text = "Çok Dilli Çeviri Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label lblDurum;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnCevir;
    }
}
