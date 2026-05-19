namespace Mod12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Method untuk menghitung nilai pangkat dengan aturan khusus
        /// </summary>
        /// <param name="a">Bilangan basis</param>
        /// <param name="b">Bilangan eksponen</param>
        /// <returns>Hasil pangkat sesuai aturan</returns>
        public int CariNilaiPangkat(int a, int b)
        {
            // Aturan 1: Jika b = 0, maka return 1 (meskipun a = 0)
            if (b == 0)
            {
                return 1;
            }

            // Aturan 2: Jika b adalah bilangan negatif, maka return -1
            if (b < 0)
            {
                return -1;
            }

            // Aturan 3: Jika b > 10 atau a > 100, maka return -2
            if (b > 10 || a > 100)
            {
                return -2;
            }

            // Menghitung pangkat dengan iterasi
            int hasil = 1;

            try
            {
                checked
                {
                    for (int i = 0; i < b; i++)
                    {
                        hasil *= a;
                    }
                }
            }
            // Aturan 4: Jika hasil pangkat melebihi batas maksimal bilangan positif integer, return -3
            catch (OverflowException)
            {
                return -3;
            }

            return hasil;
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            try
            {
                // Mengambil nilai dari textbox dan konversi ke integer
                int a = int.Parse(txtBilangan.Text);
                int b = int.Parse(txtPangkat.Text);

                // Memanggil function CariNilaiPangkat dan tampilkan hasilnya
                int hasil = CariNilaiPangkat(a, b);
                lblHasil.Text = "Hasil: " + hasil.ToString();
            }
            catch (FormatException)
            {
                lblHasil.Text = "Error: Input harus berupa bilangan bulat";
            }
            catch (Exception ex)
            {
                lblHasil.Text = "Error: " + ex.Message;
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
