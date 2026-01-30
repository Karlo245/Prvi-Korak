using System.IO;

namespace ZadatakPadatak
{
    public partial class Form1 : Form
    {
        public List<Stol> Stolovi = new List<Stol>();
        public List<Stol> StoloviFiltr = new List<Stol>();

        public Form1()
        {
            InitializeComponent();
            Lista.DataSource = null;
            using (StreamReader reader = new StreamReader("Stolovi.txt"))
            {
                string sadrzaj = reader.ReadToEnd();

                Stolovi = sadrzaj
                .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(red =>
                {
                    var dijelovi = red.Split(new[] { '-', '–' }, StringSplitOptions.RemoveEmptyEntries);

                    return new Stol
                    {
                        Vrsta = dijelovi[0].Trim(),
                        Visina = int.Parse(dijelovi[1]),
                        Sirina = int.Parse(dijelovi[2])
                    };
                })
            .ToList();

            }
            Lista.DataSource = Stolovi;
        }

        private void Lista_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Tekst_TextChanged(object sender, EventArgs e)
        {
            var stringif = Tekst.Text.ToLower();
            StoloviFiltr.Clear();
            foreach (Stol s in Stolovi)
                if (s.Vrsta.ToLower().Contains(stringif))
                    StoloviFiltr.Add(s);

            Lista.DataSource = null;

            Lista.DataSource = StoloviFiltr;

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
