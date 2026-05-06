namespace WinFormsApp1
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
            Jelovnik = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            btnBiftek = new Button();
            btnVratina = new Button();
            btnCevapi = new Button();
            btnPizza = new Button();
            btnVoda = new Button();
            btnPivo = new Button();
            btnSok = new Button();
            btnKava = new Button();
            groupBox1 = new GroupBox();
            btnNoviRacun = new Button();
            btnObrisi = new Button();
            btnNaplati = new Button();
            lblUkupno = new Label();
            lstRacun = new ListBox();
            Jelovnik.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Jelovnik
            // 
            Jelovnik.Controls.Add(label2);
            Jelovnik.Controls.Add(label1);
            Jelovnik.Controls.Add(btnBiftek);
            Jelovnik.Controls.Add(btnVratina);
            Jelovnik.Controls.Add(btnCevapi);
            Jelovnik.Controls.Add(btnPizza);
            Jelovnik.Controls.Add(btnVoda);
            Jelovnik.Controls.Add(btnPivo);
            Jelovnik.Controls.Add(btnSok);
            Jelovnik.Controls.Add(btnKava);
            Jelovnik.Location = new Point(12, 21);
            Jelovnik.Name = "Jelovnik";
            Jelovnik.Size = new Size(399, 417);
            Jelovnik.TabIndex = 0;
            Jelovnik.TabStop = false;
            Jelovnik.Text = "Jelovnik";
            Jelovnik.Enter += Jelovnik_Enter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 98);
            label2.Name = "label2";
            label2.Size = new Size(50, 30);
            label2.TabIndex = 9;
            label2.Text = "Jela";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 42);
            label1.Name = "label1";
            label1.Size = new Size(53, 30);
            label1.TabIndex = 8;
            label1.Text = "Pića";
            // 
            // btnBiftek
            // 
            btnBiftek.Location = new Point(318, 78);
            btnBiftek.Name = "btnBiftek";
            btnBiftek.Size = new Size(75, 50);
            btnBiftek.TabIndex = 7;
            btnBiftek.Text = "Biftek";
            btnBiftek.UseVisualStyleBackColor = true;
            btnBiftek.Click += btnBiftek_Click;
            // 
            // btnVratina
            // 
            btnVratina.Location = new Point(237, 78);
            btnVratina.Name = "btnVratina";
            btnVratina.Size = new Size(75, 50);
            btnVratina.TabIndex = 6;
            btnVratina.Text = "Vratina";
            btnVratina.UseVisualStyleBackColor = true;
            btnVratina.Click += btnVratina_Click;
            // 
            // btnCevapi
            // 
            btnCevapi.Location = new Point(156, 78);
            btnCevapi.Name = "btnCevapi";
            btnCevapi.Size = new Size(75, 50);
            btnCevapi.TabIndex = 5;
            btnCevapi.Text = "Čevapi";
            btnCevapi.UseVisualStyleBackColor = true;
            btnCevapi.Click += btnCevapi_Click;
            // 
            // btnPizza
            // 
            btnPizza.Location = new Point(75, 78);
            btnPizza.Name = "btnPizza";
            btnPizza.Size = new Size(75, 50);
            btnPizza.TabIndex = 4;
            btnPizza.Text = "Pizza";
            btnPizza.UseVisualStyleBackColor = true;
            btnPizza.Click += btnPizza_Click;
            // 
            // btnVoda
            // 
            btnVoda.Location = new Point(318, 22);
            btnVoda.Name = "btnVoda";
            btnVoda.Size = new Size(75, 50);
            btnVoda.TabIndex = 3;
            btnVoda.Text = "Voda";
            btnVoda.UseVisualStyleBackColor = true;
            btnVoda.Click += btnVoda_Click;
            // 
            // btnPivo
            // 
            btnPivo.Location = new Point(237, 22);
            btnPivo.Name = "btnPivo";
            btnPivo.Size = new Size(75, 50);
            btnPivo.TabIndex = 2;
            btnPivo.Text = "Pivo";
            btnPivo.UseVisualStyleBackColor = true;
            btnPivo.Click += btnPivo_Click;
            // 
            // btnSok
            // 
            btnSok.Location = new Point(156, 22);
            btnSok.Name = "btnSok";
            btnSok.Size = new Size(75, 50);
            btnSok.TabIndex = 1;
            btnSok.Text = "Sok";
            btnSok.UseVisualStyleBackColor = true;
            btnSok.Click += btnSok_Click;
            // 
            // btnKava
            // 
            btnKava.Location = new Point(75, 22);
            btnKava.Name = "btnKava";
            btnKava.Size = new Size(75, 50);
            btnKava.TabIndex = 0;
            btnKava.Text = "Kava";
            btnKava.UseVisualStyleBackColor = true;
            btnKava.Click += btnKava_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnNoviRacun);
            groupBox1.Controls.Add(btnObrisi);
            groupBox1.Controls.Add(btnNaplati);
            groupBox1.Controls.Add(lblUkupno);
            groupBox1.Controls.Add(lstRacun);
            groupBox1.Location = new Point(417, 21);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(371, 417);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Trenutna narudžba";
            // 
            // btnNoviRacun
            // 
            btnNoviRacun.BackColor = Color.FromArgb(192, 192, 255);
            btnNoviRacun.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNoviRacun.Location = new Point(6, 317);
            btnNoviRacun.Name = "btnNoviRacun";
            btnNoviRacun.Size = new Size(198, 58);
            btnNoviRacun.TabIndex = 4;
            btnNoviRacun.Text = "NOVI RAČUN";
            btnNoviRacun.UseVisualStyleBackColor = false;
            btnNoviRacun.Click += btnNoviRacun_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.Red;
            btnObrisi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnObrisi.Location = new Point(116, 232);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(88, 62);
            btnObrisi.TabIndex = 3;
            btnObrisi.Text = "OBRIŠI";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnNaplati
            // 
            btnNaplati.BackColor = Color.Lime;
            btnNaplati.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNaplati.Location = new Point(6, 232);
            btnNaplati.Name = "btnNaplati";
            btnNaplati.Size = new Size(88, 62);
            btnNaplati.TabIndex = 2;
            btnNaplati.Text = "NAPLATI";
            btnNaplati.UseVisualStyleBackColor = false;
            btnNaplati.Click += btnNaplati_Click;
            // 
            // lblUkupno
            // 
            lblUkupno.AutoSize = true;
            lblUkupno.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUkupno.Location = new Point(6, 181);
            lblUkupno.Name = "lblUkupno";
            lblUkupno.Size = new Size(158, 30);
            lblUkupno.TabIndex = 1;
            lblUkupno.Text = "Ukupno: 0.00€";
            // 
            // lstRacun
            // 
            lstRacun.FormattingEnabled = true;
            lstRacun.ItemHeight = 15;
            lstRacun.Location = new Point(6, 22);
            lstRacun.Name = "lstRacun";
            lstRacun.Size = new Size(198, 139);
            lstRacun.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(Jelovnik);
            Name = "Form1";
            Text = "Form1";
            Jelovnik.ResumeLayout(false);
            Jelovnik.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Jelovnik;
        private Button btnBiftek;
        private Button btnVratina;
        private Button btnCevapi;
        private Button btnPizza;
        private Button btnVoda;
        private Button btnPivo;
        private Button btnSok;
        private Button btnKava;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private ListBox lstRacun;
        private Button btnNoviRacun;
        private Button btnObrisi;
        private Button btnNaplati;
        private Label lblUkupno;
    }
}
