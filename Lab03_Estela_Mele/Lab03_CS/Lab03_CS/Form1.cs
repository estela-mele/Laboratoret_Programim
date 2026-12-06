namespace Lab03_CS
{
    public partial class Form1 : Form
    {
        private readonly Random _random = new();

        private int _drejtimX = 1;
        private int _drejtimY = 1;
        public Form1()
        {
            InitializeComponent();

            VendosNeQender();
            PerditesoStatusin();
        }

        private void VendosNeQender()
        {
            int x = (ClientSize.Width - lblFTI.Width) / 2;
            int y = (ClientSize.Height - lblFTI.Height) / 2;
            lblFTI.Location = new Point(x, y);
        }

        private Point LlogaritPozicionin(Point pozicioniAktual, int dx, int dy)
        {
            int newX = pozicioniAktual.X + dx;
            int newY = pozicioniAktual.Y + dy;

            int maxX = ClientSize.Width - lblFTI.Width;
            int maxY = ClientSize.Height - lblFTI.Height;

            if (newX < 0 || newX > maxX)
            {
                _drejtimX *= -1;
                newX = Math.Clamp(newX, 0, maxX);
            }
            if (newY < 0 || newY > maxY)
            {
                _drejtimY *= -1;
                newY = Math.Clamp(newY, 0, maxY);
            }
            return new Point(newX, newY);
        }

        private void BtnLevizX_Click(object sender, EventArgs e)
        {
            int hapi = (int)nudHapi.Value;
            Point pozicioniRi = LlogaritPozicionin(
                lblFTI.Location,
                hapi * _drejtimX,
                0
            );
            lblFTI.Location = pozicioniRi;
            NdryshoNgjyren();
            PerditesoStatusin();
        }

        private void BtnLevizY_Click(object sender, EventArgs e)
        {
            int hapi = (int)nudHapi.Value;
            Point pozicioniRi = LlogaritPozicionin(
                lblFTI.Location,
                0,
                hapi * _drejtimY
            );
            lblFTI.Location = pozicioniRi;
            NdryshoNgjyren();
            PerditesoStatusin();
        }

        private void NdryshoNgjyren()
        {
            int r = _random.Next(256);
            int g = _random.Next(256);
            int b = _random.Next(256);
            lblFTI.ForeColor = Color.FromArgb(r, g, b);
        }

        private void PerditesoStatusin()
        {
            Color ngjyra = lblFTI.ForeColor;
            string hex = $"#{ngjyra.R:X2}{ngjyra.G:X2}{ngjyra.B:X2}";
            lblStatusi.Text = $"X: {lblFTI.Left} | Y: {lblFTI.Top} | Ngjyra: {hex}";
        }

        private void BtnRivendos_Click(object sender, EventArgs e)
        {
            timerLevizje.Stop();
            VendosNeQender();
            _drejtimX = 1;
            _drejtimY = 1;
            NdryshoNgjyren();
            PerditesoStatusin();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            timerLevizje.Stop();
            VendosNeQender();
            PerditesoStatusin();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int hapi = (int)nudHapi.Value;
            switch (e.KeyCode)
            {
                case Keys.Right:
                    lblFTI.Location = LlogaritPozicionin(lblFTI.Location, hapi * _drejtimX, 0);
                    break;
                case Keys.Left:
                    lblFTI.Location = LlogaritPozicionin(lblFTI.Location, -hapi * _drejtimX, 0);
                    break;
                case Keys.Down:
                    lblFTI.Location = LlogaritPozicionin(lblFTI.Location, 0, hapi * _drejtimY);
                    break;
                case Keys.Up:
                    lblFTI.Location = LlogaritPozicionin(lblFTI.Location, 0, -hapi * _drejtimY);
                    break;
                default:
                    return;
            }
            NdryshoNgjyren();
            PerditesoStatusin();
            e.Handled = true;
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            timerLevizje.Start();
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            timerLevizje.Stop();
        }

        private void TimerLevizje_Tick(object sender, EventArgs e)
        {
            int hapi = (int)nudHapi.Value;
            lblFTI.Location = LlogaritPozicionin(lblFTI.Location, hapi * _drejtimX, hapi * _drejtimY);
            NdryshoNgjyren();
            PerditesoStatusin();
        }
    }
}
