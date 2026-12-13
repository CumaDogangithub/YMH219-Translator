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
            cmbKaynakDil = new ComboBox();
            cmbHedefDil = new ComboBox();
            txtKaynakMetin = new TextBox();
            txtHedefMetin = new TextBox();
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
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(117, 45);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(250, 23);
            cmbKaynakDil.TabIndex = 0;
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(523, 45);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(250, 23);
            cmbHedefDil.TabIndex = 1;
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.Location = new Point(117, 110);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.Size = new Size(250, 122);
            txtKaynakMetin.TabIndex = 2;
            // 
            // txtHedefMetin
            // 
            txtHedefMetin.Location = new Point(523, 110);
            txtHedefMetin.Multiline = true;
            txtHedefMetin.Name = "txtHedefMetin";
            txtHedefMetin.ReadOnly = true;
            txtHedefMetin.Size = new Size(250, 122);
            txtHedefMetin.TabIndex = 3;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(430, 313);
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
            btnCevir.Location = new Point(368, 345);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(162, 37);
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
            Controls.Add(txtHedefMetin);
            Controls.Add(txtKaynakMetin);
            Controls.Add(cmbHedefDil);
            Controls.Add(cmbKaynakDil);
            Name = "Form1";
            Text = "Çok Dilli Çeviri Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbKaynakDil;
        private ComboBox cmbHedefDil;
        private TextBox txtKaynakMetin;
        private TextBox txtHedefMetin;
        private Label lblDurum;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnCevir;
    }
}
