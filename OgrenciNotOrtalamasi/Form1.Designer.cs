namespace OgrenciNotOrtalamasi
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
            name = new Label();
            surname = new Label();
            midtermscore = new Label();
            finalscore = new Label();
            calculate = new Button();
            clear = new Button();
            exit = new Button();
            average = new Label();
            nametxt = new TextBox();
            surnametxt = new TextBox();
            midtermtxt = new TextBox();
            finaltxt = new TextBox();
            averagelbl = new Label();
            lettergradelbl = new Label();
            lattergrade = new Label();
            situationlbl = new Label();
            situation = new Label();
            SuspendLayout();
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Segoe UI Semibold", 14.9433966F, FontStyle.Bold | FontStyle.Italic);
            name.Location = new Point(48, 79);
            name.Name = "name";
            name.Size = new Size(149, 30);
            name.TabIndex = 0;
            name.Text = "ÖĞRENCİ ADI";
            // 
            // surname
            // 
            surname.AutoSize = true;
            surname.Font = new Font("Segoe UI Semibold", 14.9433966F, FontStyle.Bold | FontStyle.Italic);
            surname.Location = new Point(48, 131);
            surname.Name = "surname";
            surname.Size = new Size(190, 30);
            surname.TabIndex = 1;
            surname.Text = "ÖĞRENCİ SOYADI";
            // 
            // midtermscore
            // 
            midtermscore.AutoSize = true;
            midtermscore.Font = new Font("Segoe UI Semibold", 14.9433966F, FontStyle.Bold | FontStyle.Italic);
            midtermscore.Location = new Point(48, 182);
            midtermscore.Name = "midtermscore";
            midtermscore.Size = new Size(125, 30);
            midtermscore.TabIndex = 2;
            midtermscore.Text = "VİZE NOTU";
            // 
            // finalscore
            // 
            finalscore.AutoSize = true;
            finalscore.Font = new Font("Segoe UI Semibold", 14.9433966F, FontStyle.Bold | FontStyle.Italic);
            finalscore.Location = new Point(48, 230);
            finalscore.Name = "finalscore";
            finalscore.RightToLeft = RightToLeft.Yes;
            finalscore.Size = new Size(141, 30);
            finalscore.TabIndex = 3;
            finalscore.Text = "FİNAL NOTU";
            // 
            // calculate
            // 
            calculate.BackColor = Color.FromArgb(255, 128, 255);
            calculate.Font = new Font("Times New Roman", 16.3018875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            calculate.Location = new Point(173, 287);
            calculate.Name = "calculate";
            calculate.Size = new Size(220, 47);
            calculate.TabIndex = 4;
            calculate.Text = "HESAPLA";
            calculate.UseVisualStyleBackColor = false;
            calculate.Click += calculate_Click;
            // 
            // clear
            // 
            clear.BackColor = Color.FromArgb(255, 224, 192);
            clear.Location = new Point(73, 531);
            clear.Name = "clear";
            clear.Size = new Size(180, 37);
            clear.TabIndex = 5;
            clear.Text = "TEMİZLE";
            clear.UseVisualStyleBackColor = false;
            clear.Click += clear_Click;
            // 
            // exit
            // 
            exit.BackColor = Color.FromArgb(255, 224, 192);
            exit.Location = new Point(336, 531);
            exit.Name = "exit";
            exit.Size = new Size(189, 37);
            exit.TabIndex = 6;
            exit.Text = "ÇIKIŞ";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // average
            // 
            average.AutoSize = true;
            average.Font = new Font("Microsoft YaHei", 14.2641506F, FontStyle.Bold | FontStyle.Italic);
            average.Location = new Point(159, 371);
            average.Name = "average";
            average.Size = new Size(110, 28);
            average.TabIndex = 7;
            average.Text = "Ortalama";
            // 
            // nametxt
            // 
            nametxt.BackColor = Color.FromArgb(255, 192, 192);
            nametxt.Location = new Point(268, 79);
            nametxt.Name = "nametxt";
            nametxt.RightToLeft = RightToLeft.Yes;
            nametxt.Size = new Size(275, 25);
            nametxt.TabIndex = 10;
            // 
            // surnametxt
            // 
            surnametxt.BackColor = Color.FromArgb(255, 192, 192);
            surnametxt.Location = new Point(268, 131);
            surnametxt.Name = "surnametxt";
            surnametxt.Size = new Size(275, 25);
            surnametxt.TabIndex = 11;
            // 
            // midtermtxt
            // 
            midtermtxt.BackColor = Color.FromArgb(255, 192, 192);
            midtermtxt.Location = new Point(268, 182);
            midtermtxt.Name = "midtermtxt";
            midtermtxt.Size = new Size(275, 25);
            midtermtxt.TabIndex = 12;
            // 
            // finaltxt
            // 
            finaltxt.BackColor = Color.FromArgb(255, 192, 192);
            finaltxt.Location = new Point(268, 237);
            finaltxt.Name = "finaltxt";
            finaltxt.Size = new Size(275, 25);
            finaltxt.TabIndex = 13;
            // 
            // averagelbl
            // 
            averagelbl.AutoSize = true;
            averagelbl.Font = new Font("Microsoft YaHei", 14.2641506F, FontStyle.Bold | FontStyle.Italic);
            averagelbl.Location = new Point(393, 371);
            averagelbl.Name = "averagelbl";
            averagelbl.Size = new Size(0, 28);
            averagelbl.TabIndex = 14;
            // 
            // lettergradelbl
            // 
            lettergradelbl.AutoSize = true;
            lettergradelbl.Font = new Font("Microsoft YaHei", 14.2641506F, FontStyle.Bold | FontStyle.Italic);
            lettergradelbl.Location = new Point(393, 421);
            lettergradelbl.Name = "lettergradelbl";
            lettergradelbl.Size = new Size(0, 28);
            lettergradelbl.TabIndex = 16;
            // 
            // lattergrade
            // 
            lattergrade.AutoSize = true;
            lattergrade.Font = new Font("Microsoft YaHei", 14.2641506F, FontStyle.Bold | FontStyle.Italic);
            lattergrade.Location = new Point(159, 421);
            lattergrade.Name = "lattergrade";
            lattergrade.Size = new Size(120, 28);
            lattergrade.TabIndex = 15;
            lattergrade.Text = "Harf Notu";
            // 
            // situationlbl
            // 
            situationlbl.AutoSize = true;
            situationlbl.Font = new Font("Microsoft YaHei", 14.2641506F, FontStyle.Bold | FontStyle.Italic);
            situationlbl.Location = new Point(393, 469);
            situationlbl.Name = "situationlbl";
            situationlbl.Size = new Size(0, 28);
            situationlbl.TabIndex = 18;
            // 
            // situation
            // 
            situation.AutoSize = true;
            situation.Font = new Font("Microsoft YaHei", 14.2641506F, FontStyle.Bold | FontStyle.Italic);
            situation.Location = new Point(159, 469);
            situation.Name = "situation";
            situation.Size = new Size(87, 28);
            situation.TabIndex = 17;
            situation.Text = "Durum";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(628, 610);
            Controls.Add(situationlbl);
            Controls.Add(situation);
            Controls.Add(lettergradelbl);
            Controls.Add(lattergrade);
            Controls.Add(averagelbl);
            Controls.Add(finaltxt);
            Controls.Add(midtermtxt);
            Controls.Add(surnametxt);
            Controls.Add(nametxt);
            Controls.Add(average);
            Controls.Add(exit);
            Controls.Add(clear);
            Controls.Add(calculate);
            Controls.Add(finalscore);
            Controls.Add(midtermscore);
            Controls.Add(surname);
            Controls.Add(name);
            Font = new Font("Segoe UI Semibold", 8.830189F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label name;
        private Label surname;
        private Label midtermscore;
        private Label finalscore;
        private Button calculate;
        private Button clear;
        private Button exit;
        private Label average;
        private TextBox nametxt;
        private TextBox surnametxt;
        private TextBox midtermtxt;
        private TextBox finaltxt;
        private Label averagelbl;
        private Label lettergradelbl;
        private Label lattergrade;
        private Label situationlbl;
        private Label situation;
    }
}
