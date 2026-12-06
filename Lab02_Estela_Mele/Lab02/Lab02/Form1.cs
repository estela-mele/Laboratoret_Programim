using System.Text.RegularExpressions;

namespace Lab02
{
    public partial class Form1 : Form
    {
        private readonly List<Studenti> _studentet = new();
        public Form1()
        {
            InitializeComponent();

            AcceptButton = btnRegjistro;
            CancelButton = btnPastro;

            Load += Form1_Load;
            FormClosing += Form1_FormClosing;

            txtEmri.KeyPress += EmriMbiemri_KeyPress;
            txtMbiemri.KeyPress += EmriMbiemri_KeyPress;
            txtMosha.KeyPress += TxtMosha_KeyPress;

            txtEmri.Validating += FushaEDetyrueshme_Validating;
            txtMbiemri.Validating += FushaEDetyrueshme_Validating;
            txtEmail.Validating += TxtEmail_Validating;
            txtMosha.Validating += TxtMosha_Validating;

            txtEmri.TextChanged += Fushat_Ndryshuan;
            txtMbiemri.TextChanged += Fushat_Ndryshuan;
            txtEmail.TextChanged += Fushat_Ndryshuan;
            txtMosha.TextChanged += Fushat_Ndryshuan;

            rdbBachelor.CheckedChanged += Fushat_Ndryshuan;
            rdbMaster.CheckedChanged += Fushat_Ndryshuan;
            rdbDoktorature.CheckedChanged += Fushat_Ndryshuan;

            chkWeb.CheckedChanged += Interesat_CheckedChanged;
            chkDesktop.CheckedChanged += Interesat_CheckedChanged;
            chkDatabaza.CheckedChanged += Interesat_CheckedChanged;
            chkAI.CheckedChanged += Interesat_CheckedChanged;
            chkRrjeta.CheckedChanged += Interesat_CheckedChanged;
            chkSiguria.CheckedChanged += Interesat_CheckedChanged;
            chkMobile.CheckedChanged += Interesat_CheckedChanged;
            chkPranoj.CheckedChanged += Fushat_Ndryshuan;

            btnRegjistro.Click += BtnRegjistro_Click;
            btnPastro.Click += BtnPastro_Click;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            toolTip1.SetToolTip(grpTeDhenat, "Plotësoni të gjitha të dhënat saktë");
            toolTip1.SetToolTip(grpNiveliStudimeve, "Zgjidhni nivelin e studimeve");
            toolTip1.SetToolTip(grpInteresat, "Zgjidhni të paktën dy interesa");
            btnRegjistro.Enabled = chkPranoj.Checked;
            PerditesoProgresin();
        }

        private void EmriMbiemri_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-')
                e.Handled = true;
        }

        private void TxtMosha_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void FushaEDetyrueshme_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (sender is not TextBox tb)
                return;
            if (string.IsNullOrWhiteSpace(tb.Text))
                errorProvider1.SetError(tb, "Kjo fushë është e detyrushme.");
            else errorProvider1.SetError(tb, "");
        }
        private void TxtEmail_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!EmailIVlefshem(txtEmail.Text))
                errorProvider1.SetError(txtEmail, "Vendos një email të vlefshëm.");
            else
                errorProvider1.SetError(txtEmail, "");
        }

        private void TxtMosha_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!int.TryParse(txtMosha.Text, out int mosha) || mosha < 16 || mosha > 100)
                errorProvider1.SetError(txtMosha, "Mosha duhet të jetë 16-100.");
            else errorProvider1.SetError(txtMosha, "");
        }

        private static bool EmailIVlefshem(string s) => Regex.IsMatch(s.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private void Fushat_Ndryshuan(object? sender, EventArgs e)
        {
            if (sender == chkPranoj)
                btnRegjistro.Enabled = chkPranoj.Checked;
            PerditesoProgresin();
        }

        private int NumeroInteresat() => new[] { chkWeb, chkDesktop, chkDatabaza, chkAI, chkRrjeta, chkSiguria, chkMobile }.Count(c => c.Checked);

        private void Interesat_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is not CheckBox checkBox)
                return;
            if (NumeroInteresat() > 2)
            {
                checkBox.Checked = false;
                MessageBox.Show("Mund të zgjidhni vetëm dy interesa.", "Kufizim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            PerditesoProgresin();
        }

        private void PerditesoProgresin()
        {
            int plotesuar = 0;
            if (!string.IsNullOrWhiteSpace(txtEmri.Text))
                plotesuar++;
            if (!string.IsNullOrWhiteSpace(txtMbiemri.Text))
                plotesuar++;
            if (EmailIVlefshem(txtEmail.Text))
                plotesuar++;
            if (int.TryParse(txtMosha.Text, out int m) && m is >= 16 and <= 100)
                plotesuar++;
            if (grpNiveliStudimeve.Controls.OfType<RadioButton>().Any(r => r.Checked))
                plotesuar++;
            if (chkPranoj.Checked)
                plotesuar++;
            if (NumeroInteresat() >= 2)
                plotesuar++;

            int perqind = plotesuar * 100 / 7;
            prgPlotesimi.Value = perqind;
            lblPerqindja.Text = $"Përqindja {perqind}%";
            lblPerqindja.ForeColor = perqind < 50 ? Color.Red : perqind < 100 ? Color.Orange : Color.Green;
            lblStatusi.Text = perqind == 100 ? "Statusi: Gati për regjistrim" : "Statusi: Në proces";
        }

        private void BtnRegjistro_Click(object? sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;
            if (string.IsNullOrWhiteSpace(txtEmri.Text) || string.IsNullOrWhiteSpace(txtMbiemri.Text))
            {
                MessageBox.Show("Plotësoni emrin dhe mbiemrin.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!EmailIVlefshem(txtEmail.Text))
            {
                MessageBox.Show("Vendosni një email të vlefshëm.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (!int.TryParse(txtMosha.Text, out int mosha) || mosha < 16 || mosha > 100)
            {
                MessageBox.Show("Mosha duhet të jetë nga 16 deri në 100.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMosha.Focus();
                return;
            }
            if (grpNiveliStudimeve.Controls.OfType<RadioButton>().All(r => !r.Checked))
            {
                MessageBox.Show("Zgjidhni nivelin e studimeve.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (NumeroInteresat() < 2)
            {
                MessageBox.Show("Zgjidh të paktën dy interesa.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!chkPranoj.Checked)
            {
                MessageBox.Show("Duhet të pranoni kushtet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var niveli = grpNiveliStudimeve.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
            var student = new Studenti
            {
                Emri = txtEmri.Text.Trim(),
                Mbiemri = txtMbiemri.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Mosha = mosha,
                NiveliStudimeve = niveli?.Text ?? string.Empty
            };
            foreach (var interes in new[] { chkWeb, chkDesktop, chkDatabaza, chkAI, chkRrjeta, chkSiguria, chkMobile })
                if (interes.Checked)
                    student.Interesat.Add(interes.Text);
            _studentet.Add(student);
            lstStudentet.Items.Add(student);
            MessageBox.Show("Studenti u regjistrua me sukses!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RistartoFormen();
        }

        private void BtnPastro_Click(object? sender, EventArgs e)
        {
            var pergjigje = MessageBox.Show("Dëshironi të pastroni formën?", "Konfirmim", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (pergjigje == DialogResult.Yes)
                RistartoFormen();
        }

        private void RistartoFormen()
        {
            txtEmri.Clear();
            txtMbiemri.Clear();
            txtEmail.Clear();
            txtMosha.Clear();
            rdbBachelor.Checked = rdbMaster.Checked = rdbDoktorature.Checked = false;
            chkWeb.Checked = chkAI.Checked = chkDatabaza.Checked = chkDesktop.Checked = chkMobile.Checked = chkRrjeta.Checked = chkSiguria.Checked = false;
            errorProvider1.Clear();
            PerditesoProgresin();
            txtEmri.Focus();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            bool teParuajtura = !string.IsNullOrWhiteSpace(txtEmri.Text) || !string.IsNullOrWhiteSpace(txtMbiemri.Text) || !string.IsNullOrWhiteSpace(txtEmail.Text) || !string.IsNullOrWhiteSpace(txtMosha.Text) || chkAI.Checked || chkDatabaza.Checked || chkDesktop.Checked || chkMobile.Checked || chkRrjeta.Checked || chkSiguria.Checked || chkWeb.Checked || rdbBachelor.Checked || rdbDoktorature.Checked || rdbMaster.Checked;
            if (teParuajtura && e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult pergjigje = MessageBox.Show("Ka të dhena të paruajtura. Dëshironi ende të mbyllni formën?", "Konfirmim", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (pergjigje == DialogResult.No)
                    e.Cancel = true;
            }
        }
    }
}
