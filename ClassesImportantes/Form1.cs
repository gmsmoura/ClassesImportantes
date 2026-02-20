using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClassesImportantes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMessageBox_Click(object sender, EventArgs e)
        {
            // MessageBox.Show("Ola meus amigos !!!");
            // MessageBox.Show("Mensagem a ser impressa", "Titulo da mensagem");

            //DialogResult res = MessageBox.Show("Texto da Mesnagem", "Titulo", MessageBoxButtons.OKCancel);

            //if (res == DialogResult.OK)
            //{
            //    lblResultado.Text = "Clicou em Ok";
            //}
            //else if (res == DialogResult.Cancel)
            //{
            //    lblResultado.Text = "Clicou em Cancelar";
            //}

            // MessageBox.Show("Mensagem", "Titulo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            MessageBox.Show("Mensagem", "Titulo", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button3);
        }

        private void btnAleatorio_Click(object sender, EventArgs e)
        {
            Random r = new Random(DateTime.Now.Millisecond);

            int valor = r.Next(100);
            double valor2 = r.NextDouble() * 100;

            lblResultado.Text = "Numero : " + valor2;
        }

        // manipulando intervalos de tempo com TimeSpan
        private void btnTimeSpan_Click(object sender, EventArgs e)
        {
            // lblResultado.Text = TimeSpan.FromTicks(1000000000).ToString();

            // lblResultado.Text = TimeSpan.TicksPerMinute.ToString();

            TimeSpan inicio = new TimeSpan(1, 0, 0); // 1 hora, 0 minutos, 0 segundos

            TimeSpan fim = new TimeSpan(3, 30, 0); // 3 horas, 30 minutos, 0 segundos

            //TimeSpan intervalo = fim - inicio;

            TimeSpan intervalo = fim.Subtract(inicio); // Subtract subtrai um TimeSpan de outro

            lblResultado.Text = intervalo.ToString();
        }

        // manipulando datas com DateTime
        private void btnDateTime_Click(object sender, EventArgs e)
        {
            //lblResultado.Text = DateTime.Now.ToString();
            //lblResultado.Text = DateTime.Today.ToString();
            //lblResultado.Text = DateTime.DaysInMonth(2020,07).ToString();     // dias no mes
            //lblResultado.Text = DateTime.IsLeapYear(2019).ToString();         // ano bissexto
            //lblResultado.Text = DateTime.Now.ToLongDateString();              // data por extenso
            //lblResultado.Text = DateTime.Now.ToShortDateString();             // data curta
            //lblResultado.Text = DateTime.Now.ToLongTimeString();              // hora por extenso
            //lblResultado.Text = DateTime.Now.ToShortTimeString();             // hora curta
            //lblResultado.Text = DateTime.Now.ToUniversalTime().ToString();    // hora universal (GMT)
            //lblResultado.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"); // formatando data e hora

            DateTime data = new DateTime(2026, 2, 1);

            //lblResultado.Text = data.AddYears(2).ToString();

            //TimeSpan tempo = new TimeSpan(5, 10, 5, 20);
            //lblResultado.Text = data.Add(tempo).ToString();

            lblResultado.Text = data.DayOfWeek.ToString();

            //lblResultado.Text = data.DayOfYear.ToString();
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            Color vermelho = Color.Red;
            Color amarelo = Color.Yellow;

            //Color cor1 = Color.FromArgb(100, Color.DarkGreen);
            //Color cor1 = Color.FromArgb(255, 100, 50, 135);
            Color cor1 = Color.FromArgb(100, 50, 135);
            Color cor2 = Color.FromKnownColor(KnownColor.Control);
            Color cor3 = Color.FromName("LightGray");

            lblResultado.BackColor = cor3;
            //lblResultado.ForeColor = cor2;

            Color cor4 = lblResultado.BackColor;

            btnColor.BackColor = cor4;
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            Font letra = new Font("Helvetica, Arial, sans-serif", 36, FontStyle.Italic | FontStyle.Bold, GraphicsUnit.Pixel);

            Font letra2 = new Font(FontFamily.GenericMonospace, 36, FontStyle.Regular, GraphicsUnit.Pixel);

            lblResultado.Text = "Bem vindo ao C#, Trabalho com fontes";

            lblResultado.Font = letra;
        }

        private void btnEnvironment_Click(object sender, EventArgs e)
        {
            string meusDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            //Environment.CurrentDirectory = "C:\\";
            //string dirAtual = Environment.CurrentDirectory;
            //Environment.NewLine;
            //string varAmb = Environment.GetEnvironmentVariable("Path");

            //string[] discos = Environment.GetLogicalDrives();

            //foreach (string item in discos)
            //{
            //    lblResultado.Text += "\n" + item;
            //}

            string user = Environment.UserName;
            string dominio = Environment.UserDomainName;
            int cpu = Environment.ProcessorCount;

            lblResultado.Text = meusDocs.ToString();
        }

        private void btnApplication_Click(object sender, EventArgs e)
        {
            //Application.Exit();

            string exec = Application.ExecutablePath;   // caminho completo do executavel, incluindo o nome do executavel

            string pasta = Application.StartupPath;     // pasta onde o executavel esta rodando, sem o nome do executavel

            //Application.Restart();

            lblResultado.Text = exec;
        }
    }
}
