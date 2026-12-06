namespace Lab02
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
            grpTeDhenat = new GroupBox();
            lblMosha = new Label();
            txtMosha = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblMbiemri = new Label();
            txtMbiemri = new TextBox();
            lblEmri = new Label();
            txtEmri = new TextBox();
            lblTitulli = new Label();
            grpNiveliStudimeve = new GroupBox();
            rdbDoktorature = new RadioButton();
            rdbMaster = new RadioButton();
            rdbBachelor = new RadioButton();
            grpInteresat = new GroupBox();
            chkSiguria = new CheckBox();
            chkRrjeta = new CheckBox();
            chkAI = new CheckBox();
            chkMobile = new CheckBox();
            chkDatabaza = new CheckBox();
            chkDesktop = new CheckBox();
            chkWeb = new CheckBox();
            chkPranoj = new CheckBox();
            lineDivider = new Panel();
            lblPlotesimiFormes = new Label();
            prgPlotesimi = new ProgressBar();
            lblPerqindja = new Label();
            lblStatusi = new Label();
            btnRegjistro = new Button();
            btnPastro = new Button();
            lineDivider2 = new Panel();
            lstStudentet = new ListBox();
            lblStudentRegjistruar = new Label();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            grpTeDhenat.SuspendLayout();
            grpNiveliStudimeve.SuspendLayout();
            grpInteresat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // grpTeDhenat
            // 
            grpTeDhenat.Controls.Add(lblMosha);
            grpTeDhenat.Controls.Add(txtMosha);
            grpTeDhenat.Controls.Add(lblEmail);
            grpTeDhenat.Controls.Add(txtEmail);
            grpTeDhenat.Controls.Add(lblMbiemri);
            grpTeDhenat.Controls.Add(txtMbiemri);
            grpTeDhenat.Controls.Add(lblEmri);
            grpTeDhenat.Controls.Add(txtEmri);
            grpTeDhenat.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpTeDhenat.Location = new Point(26, 46);
            grpTeDhenat.Name = "grpTeDhenat";
            grpTeDhenat.Size = new Size(622, 79);
            grpTeDhenat.TabIndex = 0;
            grpTeDhenat.TabStop = false;
            grpTeDhenat.Text = "Të Dhënat Personale";
            // 
            // lblMosha
            // 
            lblMosha.AutoSize = true;
            lblMosha.Location = new Point(507, 28);
            lblMosha.Name = "lblMosha";
            lblMosha.Size = new Size(48, 17);
            lblMosha.TabIndex = 7;
            lblMosha.Text = "Mosha";
            // 
            // txtMosha
            // 
            txtMosha.Location = new Point(507, 46);
            txtMosha.Name = "txtMosha";
            txtMosha.PlaceholderText = "Mosha";
            txtMosha.Size = new Size(100, 25);
            txtMosha.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(313, 28);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 17);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.BottomCenter;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(313, 46);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "email@shembull.com";
            txtEmail.Size = new Size(143, 25);
            txtEmail.TabIndex = 4;
            // 
            // lblMbiemri
            // 
            lblMbiemri.AutoSize = true;
            lblMbiemri.Location = new Point(162, 28);
            lblMbiemri.Name = "lblMbiemri";
            lblMbiemri.Size = new Size(57, 17);
            lblMbiemri.TabIndex = 3;
            lblMbiemri.Text = "Mbiemri";
            // 
            // txtMbiemri
            // 
            txtMbiemri.Location = new Point(162, 46);
            txtMbiemri.Name = "txtMbiemri";
            txtMbiemri.PlaceholderText = "Mbiemri";
            txtMbiemri.Size = new Size(100, 25);
            txtMbiemri.TabIndex = 2;
            // 
            // lblEmri
            // 
            lblEmri.AutoSize = true;
            lblEmri.Location = new Point(13, 28);
            lblEmri.Name = "lblEmri";
            lblEmri.Size = new Size(34, 17);
            lblEmri.TabIndex = 1;
            lblEmri.Text = "Emri";
            // 
            // txtEmri
            // 
            txtEmri.Location = new Point(13, 46);
            txtEmri.Name = "txtEmri";
            txtEmri.PlaceholderText = "Emri";
            txtEmri.Size = new Size(100, 25);
            txtEmri.TabIndex = 0;
            // 
            // lblTitulli
            // 
            lblTitulli.AutoSize = true;
            lblTitulli.Font = new Font("Segoe UI", 15F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblTitulli.Location = new Point(236, 9);
            lblTitulli.Name = "lblTitulli";
            lblTitulli.Size = new Size(220, 33);
            lblTitulli.TabIndex = 1;
            lblTitulli.Text = "Regjistrimi i Studentit";
            lblTitulli.TextAlign = ContentAlignment.TopCenter;
            lblTitulli.UseCompatibleTextRendering = true;
            // 
            // grpNiveliStudimeve
            // 
            grpNiveliStudimeve.Controls.Add(rdbDoktorature);
            grpNiveliStudimeve.Controls.Add(rdbMaster);
            grpNiveliStudimeve.Controls.Add(rdbBachelor);
            grpNiveliStudimeve.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpNiveliStudimeve.Location = new Point(26, 131);
            grpNiveliStudimeve.Name = "grpNiveliStudimeve";
            grpNiveliStudimeve.Size = new Size(622, 64);
            grpNiveliStudimeve.TabIndex = 2;
            grpNiveliStudimeve.TabStop = false;
            grpNiveliStudimeve.Text = "Niveli i Studimeve";
            // 
            // rdbDoktorature
            // 
            rdbDoktorature.AutoSize = true;
            rdbDoktorature.Location = new Point(313, 32);
            rdbDoktorature.Name = "rdbDoktorature";
            rdbDoktorature.Size = new Size(96, 21);
            rdbDoktorature.TabIndex = 2;
            rdbDoktorature.TabStop = true;
            rdbDoktorature.Text = "Doktoraturë";
            rdbDoktorature.UseVisualStyleBackColor = true;
            // 
            // rdbMaster
            // 
            rdbMaster.AutoSize = true;
            rdbMaster.Location = new Point(162, 32);
            rdbMaster.Name = "rdbMaster";
            rdbMaster.Size = new Size(67, 21);
            rdbMaster.TabIndex = 1;
            rdbMaster.TabStop = true;
            rdbMaster.Text = "Master";
            rdbMaster.UseVisualStyleBackColor = true;
            // 
            // rdbBachelor
            // 
            rdbBachelor.AutoSize = true;
            rdbBachelor.Location = new Point(13, 32);
            rdbBachelor.Name = "rdbBachelor";
            rdbBachelor.Size = new Size(76, 21);
            rdbBachelor.TabIndex = 0;
            rdbBachelor.TabStop = true;
            rdbBachelor.Text = "Bachelor";
            rdbBachelor.UseVisualStyleBackColor = true;
            // 
            // grpInteresat
            // 
            grpInteresat.Controls.Add(chkSiguria);
            grpInteresat.Controls.Add(chkRrjeta);
            grpInteresat.Controls.Add(chkAI);
            grpInteresat.Controls.Add(chkMobile);
            grpInteresat.Controls.Add(chkDatabaza);
            grpInteresat.Controls.Add(chkDesktop);
            grpInteresat.Controls.Add(chkWeb);
            grpInteresat.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpInteresat.Location = new Point(26, 201);
            grpInteresat.Name = "grpInteresat";
            grpInteresat.Size = new Size(622, 100);
            grpInteresat.TabIndex = 3;
            grpInteresat.TabStop = false;
            grpInteresat.Text = "Interesat";
            // 
            // chkSiguria
            // 
            chkSiguria.AutoSize = true;
            chkSiguria.Location = new Point(488, 31);
            chkSiguria.Name = "chkSiguria";
            chkSiguria.Size = new Size(67, 21);
            chkSiguria.TabIndex = 6;
            chkSiguria.Text = "Siguria";
            chkSiguria.UseVisualStyleBackColor = true;
            // 
            // chkRrjeta
            // 
            chkRrjeta.AutoSize = true;
            chkRrjeta.Location = new Point(313, 68);
            chkRrjeta.Name = "chkRrjeta";
            chkRrjeta.Size = new Size(61, 21);
            chkRrjeta.TabIndex = 5;
            chkRrjeta.Text = "Rrjeta";
            chkRrjeta.UseVisualStyleBackColor = true;
            // 
            // chkAI
            // 
            chkAI.AutoSize = true;
            chkAI.Location = new Point(154, 68);
            chkAI.Name = "chkAI";
            chkAI.Size = new Size(38, 21);
            chkAI.TabIndex = 4;
            chkAI.Text = "AI";
            chkAI.UseVisualStyleBackColor = true;
            // 
            // chkMobile
            // 
            chkMobile.AutoSize = true;
            chkMobile.Location = new Point(16, 68);
            chkMobile.Name = "chkMobile";
            chkMobile.Size = new Size(68, 21);
            chkMobile.TabIndex = 3;
            chkMobile.Text = "Mobile";
            chkMobile.UseVisualStyleBackColor = true;
            // 
            // chkDatabaza
            // 
            chkDatabaza.AutoSize = true;
            chkDatabaza.Location = new Point(313, 31);
            chkDatabaza.Name = "chkDatabaza";
            chkDatabaza.Size = new Size(82, 21);
            chkDatabaza.TabIndex = 2;
            chkDatabaza.Text = "Databaza";
            chkDatabaza.UseVisualStyleBackColor = true;
            // 
            // chkDesktop
            // 
            chkDesktop.AutoSize = true;
            chkDesktop.Location = new Point(154, 31);
            chkDesktop.Name = "chkDesktop";
            chkDesktop.Size = new Size(75, 21);
            chkDesktop.TabIndex = 1;
            chkDesktop.Text = "Desktop";
            chkDesktop.UseVisualStyleBackColor = true;
            // 
            // chkWeb
            // 
            chkWeb.AutoSize = true;
            chkWeb.Location = new Point(16, 31);
            chkWeb.Name = "chkWeb";
            chkWeb.Size = new Size(53, 21);
            chkWeb.TabIndex = 0;
            chkWeb.Text = "Web";
            chkWeb.UseVisualStyleBackColor = true;
            // 
            // chkPranoj
            // 
            chkPranoj.AutoSize = true;
            chkPranoj.BackColor = Color.GreenYellow;
            chkPranoj.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkPranoj.Location = new Point(26, 313);
            chkPranoj.Name = "chkPranoj";
            chkPranoj.Padding = new Padding(5, 3, 5, 0);
            chkPranoj.Size = new Size(124, 24);
            chkPranoj.TabIndex = 4;
            chkPranoj.Text = "Pranoj kushtet";
            chkPranoj.UseVisualStyleBackColor = false;
            // 
            // lineDivider
            // 
            lineDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lineDivider.BackColor = SystemColors.ButtonShadow;
            lineDivider.BackgroundImageLayout = ImageLayout.None;
            lineDivider.Location = new Point(26, 354);
            lineDivider.Margin = new Padding(1);
            lineDivider.Name = "lineDivider";
            lineDivider.Size = new Size(624, 2);
            lineDivider.TabIndex = 5;
            // 
            // lblPlotesimiFormes
            // 
            lblPlotesimiFormes.AutoSize = true;
            lblPlotesimiFormes.BackColor = SystemColors.ControlLight;
            lblPlotesimiFormes.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlotesimiFormes.Location = new Point(25, 367);
            lblPlotesimiFormes.Name = "lblPlotesimiFormes";
            lblPlotesimiFormes.Size = new Size(116, 17);
            lblPlotesimiFormes.TabIndex = 6;
            lblPlotesimiFormes.Text = "Plotësimi i formës";
            // 
            // prgPlotesimi
            // 
            prgPlotesimi.Location = new Point(25, 395);
            prgPlotesimi.Name = "prgPlotesimi";
            prgPlotesimi.Size = new Size(625, 16);
            prgPlotesimi.TabIndex = 7;
            // 
            // lblPerqindja
            // 
            lblPerqindja.AutoSize = true;
            lblPerqindja.Location = new Point(26, 414);
            lblPerqindja.Name = "lblPerqindja";
            lblPerqindja.Size = new Size(76, 15);
            lblPerqindja.TabIndex = 8;
            lblPerqindja.Text = "Përqindja 0%";
            // 
            // lblStatusi
            // 
            lblStatusi.AutoSize = true;
            lblStatusi.Location = new Point(532, 414);
            lblStatusi.Name = "lblStatusi";
            lblStatusi.Size = new Size(101, 15);
            lblStatusi.TabIndex = 9;
            lblStatusi.Text = "Statusi: Në proces";
            // 
            // btnRegjistro
            // 
            btnRegjistro.BackColor = SystemColors.ActiveCaption;
            btnRegjistro.Enabled = false;
            btnRegjistro.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegjistro.Location = new Point(440, 461);
            btnRegjistro.Name = "btnRegjistro";
            btnRegjistro.Size = new Size(98, 37);
            btnRegjistro.TabIndex = 10;
            btnRegjistro.Text = "Regjistro";
            btnRegjistro.UseVisualStyleBackColor = false;
            // 
            // btnPastro
            // 
            btnPastro.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPastro.Location = new Point(570, 464);
            btnPastro.Name = "btnPastro";
            btnPastro.Size = new Size(75, 30);
            btnPastro.TabIndex = 11;
            btnPastro.Text = "Pastro";
            btnPastro.UseVisualStyleBackColor = true;
            // 
            // lineDivider2
            // 
            lineDivider2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lineDivider2.BackColor = SystemColors.ButtonShadow;
            lineDivider2.BackgroundImageLayout = ImageLayout.None;
            lineDivider2.Location = new Point(26, 445);
            lineDivider2.Margin = new Padding(1);
            lineDivider2.Name = "lineDivider2";
            lineDivider2.Size = new Size(622, 2);
            lineDivider2.TabIndex = 6;
            // 
            // lstStudentet
            // 
            lstStudentet.BackColor = Color.WhiteSmoke;
            lstStudentet.FormattingEnabled = true;
            lstStudentet.Location = new Point(26, 505);
            lstStudentet.Name = "lstStudentet";
            lstStudentet.Size = new Size(619, 94);
            lstStudentet.TabIndex = 12;
            // 
            // lblStudentRegjistruar
            // 
            lblStudentRegjistruar.AutoSize = true;
            lblStudentRegjistruar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentRegjistruar.Location = new Point(26, 478);
            lblStudentRegjistruar.Name = "lblStudentRegjistruar";
            lblStudentRegjistruar.Size = new Size(162, 20);
            lblStudentRegjistruar.TabIndex = 13;
            lblStudentRegjistruar.Text = "Studentët e regjistruar";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(684, 611);
            Controls.Add(lblStudentRegjistruar);
            Controls.Add(lstStudentet);
            Controls.Add(lineDivider2);
            Controls.Add(btnPastro);
            Controls.Add(btnRegjistro);
            Controls.Add(lblStatusi);
            Controls.Add(lblPerqindja);
            Controls.Add(prgPlotesimi);
            Controls.Add(lblPlotesimiFormes);
            Controls.Add(lineDivider);
            Controls.Add(chkPranoj);
            Controls.Add(grpInteresat);
            Controls.Add(grpNiveliStudimeve);
            Controls.Add(lblTitulli);
            Controls.Add(grpTeDhenat);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Regjistrimi i Studentit";
            grpTeDhenat.ResumeLayout(false);
            grpTeDhenat.PerformLayout();
            grpNiveliStudimeve.ResumeLayout(false);
            grpNiveliStudimeve.PerformLayout();
            grpInteresat.ResumeLayout(false);
            grpInteresat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpTeDhenat;
        private Label lblTitulli;
        private Label lblEmri;
        private TextBox txtEmri;
        private Label lblMbiemri;
        private TextBox txtMbiemri;
        private Label lblMosha;
        private TextBox txtMosha;
        private Label lblEmail;
        private TextBox txtEmail;
        private GroupBox grpNiveliStudimeve;
        private RadioButton rdbDoktorature;
        private RadioButton rdbMaster;
        private RadioButton rdbBachelor;
        private GroupBox grpInteresat;
        private CheckBox chkRrjeta;
        private CheckBox chkAI;
        private CheckBox chkMobile;
        private CheckBox chkDatabaza;
        private CheckBox chkDesktop;
        private CheckBox chkWeb;
        private CheckBox chkSiguria;
        private CheckBox chkPranoj;
        private Panel lineDivider;
        private Label lblPlotesimiFormes;
        private ProgressBar prgPlotesimi;
        private Label lblPerqindja;
        private Label lblStatusi;
        private Button btnRegjistro;
        private Button btnPastro;
        private Panel lineDivider2;
        private ListBox lstStudentet;
        private Label lblStudentRegjistruar;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
