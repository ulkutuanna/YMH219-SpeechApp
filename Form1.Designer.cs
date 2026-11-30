namespace SpeechApp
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
            grpTTS = new GroupBox();
            txtOkunacakMetin = new TextBox();
            btnOkut = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            lblTTSDurum = new Label();
            grpSTT = new GroupBox();
            txtTaninanMetin = new TextBox();
            btnDinle = new Button();
            btnDinleDurdur = new Button();
            btnSTTTemizle = new Button();
            lblSTTDurum = new Label();
            grpTTS.SuspendLayout();
            grpSTT.SuspendLayout();
            SuspendLayout();
            // 
            // grpTTS
            // 
            grpTTS.Controls.Add(lblTTSDurum);
            grpTTS.Controls.Add(btnTemizle);
            grpTTS.Controls.Add(btnDurdur);
            grpTTS.Controls.Add(btnOkut);
            grpTTS.Controls.Add(txtOkunacakMetin);
            grpTTS.Location = new Point(12, 12);
            grpTTS.Name = "grpTTS";
            grpTTS.Size = new Size(430, 480);
            grpTTS.TabIndex = 0;
            grpTTS.TabStop = false;
            grpTTS.Text = "Metinden Sese";
            // 
            // txtOkunacakMetin
            // 
            txtOkunacakMetin.Location = new Point(15, 30);
            txtOkunacakMetin.Multiline = true;
            txtOkunacakMetin.Name = "txtOkunacakMetin";
            txtOkunacakMetin.Size = new Size(400, 340);
            txtOkunacakMetin.TabIndex = 0;
            // 
            // btnOkut
            // 
            btnOkut.Location = new Point(15, 385);
            btnOkut.Name = "btnOkut";
            btnOkut.Size = new Size(120, 40);
            btnOkut.TabIndex = 1;
            btnOkut.Text = "Başlat";
            btnOkut.UseVisualStyleBackColor = true;
            btnOkut.Click += btnOkut_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(145, 385);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(120, 40);
            btnDurdur.TabIndex = 2;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(275, 385);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(120, 40);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblTTSDurum
            // 
            lblTTSDurum.Location = new Point(15, 440);
            lblTTSDurum.Name = "lblTTSDurum";
            lblTTSDurum.Size = new Size(400, 23);
            lblTTSDurum.TabIndex = 4;
            lblTTSDurum.Text = "Durum: Hazır";
            // 
            // grpSTT
            // 
            grpSTT.Controls.Add(lblSTTDurum);
            grpSTT.Controls.Add(btnSTTTemizle);
            grpSTT.Controls.Add(btnDinleDurdur);
            grpSTT.Controls.Add(btnDinle);
            grpSTT.Controls.Add(txtTaninanMetin);
            grpSTT.Location = new Point(460, 12);
            grpSTT.Name = "grpSTT";
            grpSTT.Size = new Size(410, 480);
            grpSTT.TabIndex = 1;
            grpSTT.TabStop = false;
            grpSTT.Text = "Sesten Metne";
            // 
            // txtTaninanMetin
            // 
            txtTaninanMetin.Location = new Point(15, 30);
            txtTaninanMetin.Multiline = true;
            txtTaninanMetin.Name = "txtTaninanMetin";
            txtTaninanMetin.Size = new Size(380, 340);
            txtTaninanMetin.TabIndex = 0;
            // 
            // btnDinle
            // 
            btnDinle.Location = new Point(15, 385);
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(140, 40);
            btnDinle.TabIndex = 1;
            btnDinle.Text = "Dinlemeyi Başlat";
            btnDinle.UseVisualStyleBackColor = true;
            // 
            // btnDinleDurdur
            // 
            btnDinleDurdur.Location = new Point(165, 385);
            btnDinleDurdur.Name = "btnDinleDurdur";
            btnDinleDurdur.Size = new Size(110, 40);
            btnDinleDurdur.TabIndex = 2;
            btnDinleDurdur.Text = "Durdur";
            btnDinleDurdur.UseVisualStyleBackColor = true;
            // 
            // btnSTTTemizle
            // 
            btnSTTTemizle.Location = new Point(285, 385);
            btnSTTTemizle.Name = "btnSTTTemizle";
            btnSTTTemizle.Size = new Size(100, 40);
            btnSTTTemizle.TabIndex = 3;
            btnSTTTemizle.Text = "Temizle";
            btnSTTTemizle.UseVisualStyleBackColor = true;
            // 
            // lblSTTDurum
            // 
            lblSTTDurum.Location = new Point(15, 440);
            lblSTTDurum.Name = "lblSTTDurum";
            lblSTTDurum.Size = new Size(380, 23);
            lblSTTDurum.TabIndex = 4;
            lblSTTDurum.Text = "Durum: Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 513);
            Controls.Add(grpSTT);
            Controls.Add(grpTTS);
            Name = "Form1";
            Text = "Konuşma Uygulaması";
            grpTTS.ResumeLayout(false);
            grpTTS.PerformLayout();
            grpSTT.ResumeLayout(false);
            grpSTT.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTTS;
        private TextBox txtOkunacakMetin;
        private Label lblTTSDurum;
        private Button btnTemizle;
        private Button btnDurdur;
        private Button btnOkut;
        private GroupBox grpSTT;
        private Button btnSTTTemizle;
        private Button btnDinleDurdur;
        private Button btnDinle;
        private TextBox txtTaninanMetin;
        private Label lblSTTDurum;
    }
}
