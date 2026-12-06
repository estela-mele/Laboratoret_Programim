namespace Lab03_CS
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
            components = new System.ComponentModel.Container();
            lblFTI = new Label();
            btnLevizX = new Button();
            btnLevizY = new Button();
            btnRivendos = new Button();
            lblHapi = new Label();
            nudHapi = new NumericUpDown();
            lblStatusi = new Label();
            btnStart = new Button();
            btnStop = new Button();
            timerLevizje = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)nudHapi).BeginInit();
            SuspendLayout();
            // 
            // lblFTI
            // 
            lblFTI.AutoSize = true;
            lblFTI.Font = new Font("Algerian", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFTI.Location = new Point(311, 212);
            lblFTI.Name = "lblFTI";
            lblFTI.Size = new Size(55, 30);
            lblFTI.TabIndex = 0;
            lblFTI.Text = "FTI";
            // 
            // btnLevizX
            // 
            btnLevizX.BackColor = SystemColors.GradientActiveCaption;
            btnLevizX.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLevizX.Location = new Point(14, 12);
            btnLevizX.Name = "btnLevizX";
            btnLevizX.Size = new Size(88, 38);
            btnLevizX.TabIndex = 1;
            btnLevizX.Text = "Lëviz X";
            btnLevizX.UseVisualStyleBackColor = false;
            btnLevizX.Click += BtnLevizX_Click;
            // 
            // btnLevizY
            // 
            btnLevizY.BackColor = SystemColors.GradientInactiveCaption;
            btnLevizY.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLevizY.Location = new Point(108, 12);
            btnLevizY.Name = "btnLevizY";
            btnLevizY.Size = new Size(88, 38);
            btnLevizY.TabIndex = 2;
            btnLevizY.Text = "Lëviz Y";
            btnLevizY.UseVisualStyleBackColor = false;
            btnLevizY.Click += BtnLevizY_Click;
            // 
            // btnRivendos
            // 
            btnRivendos.BackColor = Color.Pink;
            btnRivendos.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRivendos.Location = new Point(202, 12);
            btnRivendos.Name = "btnRivendos";
            btnRivendos.Size = new Size(88, 38);
            btnRivendos.TabIndex = 3;
            btnRivendos.Text = "Rivendos";
            btnRivendos.UseVisualStyleBackColor = false;
            btnRivendos.Click += BtnRivendos_Click;
            // 
            // lblHapi
            // 
            lblHapi.AutoSize = true;
            lblHapi.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHapi.Location = new Point(14, 69);
            lblHapi.Name = "lblHapi";
            lblHapi.Size = new Size(74, 20);
            lblHapi.TabIndex = 4;
            lblHapi.Text = "Hapi (px):";
            // 
            // nudHapi
            // 
            nudHapi.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudHapi.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudHapi.Location = new Point(91, 67);
            nudHapi.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudHapi.Name = "nudHapi";
            nudHapi.Size = new Size(47, 27);
            nudHapi.TabIndex = 5;
            nudHapi.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblStatusi
            // 
            lblStatusi.AutoSize = true;
            lblStatusi.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusi.Location = new Point(14, 409);
            lblStatusi.Name = "lblStatusi";
            lblStatusi.Size = new Size(201, 21);
            lblStatusi.TabIndex = 6;
            lblStatusi.Text = "X: 0 | Y: 0 | Ngjyra: #000000";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.YellowGreen;
            btnStart.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnStart.Location = new Point(14, 111);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(61, 31);
            btnStart.TabIndex = 7;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += BtnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnStop.Location = new Point(14, 148);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(61, 31);
            btnStop.TabIndex = 8;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += BtnStop_Click;
            // 
            // timerLevizje
            // 
            timerLevizje.Interval = 200;
            timerLevizje.Tick += TimerLevizje_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblStatusi);
            Controls.Add(nudHapi);
            Controls.Add(lblHapi);
            Controls.Add(btnRivendos);
            Controls.Add(btnLevizY);
            Controls.Add(btnLevizX);
            Controls.Add(lblFTI);
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "C# - Levizja e Label-it";
            KeyDown += Form1_KeyDown;
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)nudHapi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFTI;
        private Button btnLevizX;
        private Button btnLevizY;
        private Button btnRivendos;
        private Label lblHapi;
        private NumericUpDown nudHapi;
        private Label lblStatusi;
        private Button btnStart;
        private Button btnStop;
        private System.Windows.Forms.Timer timerLevizje;
    }
}
