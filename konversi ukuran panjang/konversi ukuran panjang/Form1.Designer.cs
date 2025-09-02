namespace konversi_ukuran_panjang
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
            label1 = new Label();
            kilometertxt = new TextBox();
            metertxt = new TextBox();
            centimetertxt = new TextBox();
            Inchitxt = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label = new Label();
            label5 = new Label();
            konversibtn = new Button();
            fileSystemWatcher1 = new FileSystemWatcher();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 28);
            label1.Name = "label1";
            label1.Size = new Size(311, 37);
            label1.TabIndex = 0;
            label1.Text = "Konversi Ukuran Panjang";
            // 
            // kilometertxt
            // 
            kilometertxt.Location = new Point(27, 91);
            kilometertxt.Name = "kilometertxt";
            kilometertxt.Size = new Size(100, 23);
            kilometertxt.TabIndex = 1;
            kilometertxt.TextChanged += textBox1_TextChanged;
            // 
            // metertxt
            // 
            metertxt.Location = new Point(27, 194);
            metertxt.Name = "metertxt";
            metertxt.Size = new Size(100, 23);
            metertxt.TabIndex = 2;
            // 
            // centimetertxt
            // 
            centimetertxt.Location = new Point(27, 235);
            centimetertxt.Name = "centimetertxt";
            centimetertxt.Size = new Size(100, 23);
            centimetertxt.TabIndex = 3;
            // 
            // Inchitxt
            // 
            Inchitxt.Location = new Point(27, 275);
            Inchitxt.Name = "Inchitxt";
            Inchitxt.Size = new Size(100, 23);
            Inchitxt.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(145, 94);
            label2.Name = "label2";
            label2.Size = new Size(25, 15);
            label2.TabIndex = 6;
            label2.Text = "Km";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(145, 197);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 7;
            label3.Text = "Meter";
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(145, 238);
            label.Name = "label";
            label.Size = new Size(66, 15);
            label.TabIndex = 8;
            label.Text = "CentiMeter";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(145, 283);
            label5.Name = "label5";
            label5.Size = new Size(23, 15);
            label5.TabIndex = 9;
            label5.Text = "Inc";
            // 
            // konversibtn
            // 
            konversibtn.Location = new Point(27, 138);
            konversibtn.Name = "konversibtn";
            konversibtn.Size = new Size(131, 34);
            konversibtn.TabIndex = 12;
            konversibtn.Text = "Konversi";
            konversibtn.UseVisualStyleBackColor = true;
            konversibtn.Click += button2_Click;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(396, 335);
            Controls.Add(konversibtn);
            Controls.Add(label5);
            Controls.Add(label);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Inchitxt);
            Controls.Add(centimetertxt);
            Controls.Add(metertxt);
            Controls.Add(kilometertxt);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Konversi Ukuran Panjang";
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox kilometertxt;
        private TextBox metertxt;
        private TextBox centimetertxt;
        private TextBox Inchitxt;
        private Label label2;
        private Label label3;
        private Label label;
        private Label label5;
        private Button konversibtn;
        private FileSystemWatcher fileSystemWatcher1;
    }
}
