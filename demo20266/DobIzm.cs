using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace demo20266
{
    public partial class DobIzm : Form
    {
        NpgsqlConnection Con = new NpgsqlConnection("Host=127.0.0.1;Port=5433;Database=demo20266;Username=postgres;Password=123;");
        public DobIzm()
        {
            InitializeComponent();
        }

        string PutiFoto { get; set;  }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (PutiFoto == null) PutiFoto = "Null";
                if (Con.State == ConnectionState.Open) Con.Close();
                Con.Open();
                NpgsqlCommand Proverka = new NpgsqlCommand($"SELECT \"ID_ED\" FROM public.\"ED_izmerenia\" WHERE \"ED_izmer\" = '{textBox5.Text.ToString()}';", Con);
                DataTable DtProverka = new DataTable();
                DtProverka.Load(Proverka.ExecuteReader());
                DataTable DtEdIzm = new DataTable();
                if (DtProverka.Rows.Count > 0)
                {

                    DtEdIzm.Load(Proverka.ExecuteReader());
                    Con.Close();
                }
                else
                {
                    Con.Close();
                    Con.Open();
                    NpgsqlCommand InsertEdIzm = new NpgsqlCommand($"INSERT INTO public.\"ED_izmerenia\"(\"ED_izmer\") VALUES ('{textBox5.Text.ToString()}');", Con);

                    InsertEdIzm.ExecuteNonQuery();
                    Con.Close();

                    Con.Open();
                    NpgsqlCommand Proverka2 = new NpgsqlCommand($"SELECT \"ID_ED\" FROM public.\"ED_izmerenia\" WHERE \"ED_izmer\" = '{textBox5.Text.ToString()}';", Con);

                    DtEdIzm.Load(Proverka2.ExecuteReader());
                    Con.Close();
                }

                Con.Open();

                NpgsqlCommand ProverkaPost = new NpgsqlCommand($"SELECT \"Id_Postavhik\" FROM public.\"Postavhiki\" WHERE \"Name_postavhik\" = '{textBox3.Text.ToString()}';", Con);
                DataTable DtProverkaPost = new DataTable();

                DtProverkaPost.Load(ProverkaPost.ExecuteReader());
                DataTable DtPost = new DataTable();
                if (DtProverkaPost.Rows.Count > 0)
                {

                    DtPost.Load(ProverkaPost.ExecuteReader());
                    Con.Close();
                }
                else
                {
                    Con.Close();
                    Con.Open();
                    NpgsqlCommand InsertEdIzm = new NpgsqlCommand($"INSERT INTO public.\"Postavhiki\"(\"Name_postavhik\") VALUES ('{textBox3.Text.ToString()}');", Con);

                    InsertEdIzm.ExecuteNonQuery();
                    Con.Close();

                    Con.Open();
                    NpgsqlCommand Proverka2 = new NpgsqlCommand($"SELECT \"Id_Postavhik\" FROM public.\"Postavhiki\" WHERE \"Name_postavhik\" = '{textBox3.Text.ToString()}';", Con);

                    DtPost.Load(Proverka2.ExecuteReader());
                    Con.Close();
                }

                Con.Open();

                NpgsqlCommand ProverkaName = new NpgsqlCommand($"SELECT \"Id_Name_Tovar\" FROM public.\"Name_tovara\" WHERE \"Name_Tovar\" = '{textBox1.Text.ToString()}';", Con);
                DataTable DtProverkaName = new DataTable();

                DtProverkaName.Load(ProverkaName.ExecuteReader());
                DataTable DtName = new DataTable();
                if (DtProverkaName.Rows.Count > 0)
                {

                    DtName.Load(ProverkaName.ExecuteReader());
                    Con.Close();
                }
                else
                {
                    Con.Close();
                    Con.Open();
                    NpgsqlCommand InsertEdIzm = new NpgsqlCommand($"INSERT INTO public.\"Name_tovara\"(\"Name_Tovar\") VALUES ('{textBox1.Text.ToString()}');", Con);

                    InsertEdIzm.ExecuteNonQuery();
                    Con.Close();

                    Con.Open();
                    NpgsqlCommand Proverka2 = new NpgsqlCommand($"SELECT \"Id_Name_Tovar\" FROM public.\"Name_tovara\" WHERE \"Name_Tovar\" =  '{textBox1.Text.ToString()}';", Con);

                    DtName.Load(Proverka2.ExecuteReader());
                    Con.Close();
                }

                int Categoria = comboBox1.SelectedIndex + 1;
                int Proizvod = comboBox2.SelectedIndex + 1;

                Con.Open();
                NpgsqlCommand InsertAll = new NpgsqlCommand("INSERT INTO public.\"Tovar\"(\"Id_name_tovar\", \"Id_ED\", " +
                    "\"Price\", \"Id_postavhik\", \"Id_proizvod\", \"Id_categori\", " +
                    "\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\") " +
                    $"VALUES ({DtName.Rows[0].ItemArray[0].ToString()}, " +
                    $"{DtEdIzm.Rows[0].ItemArray[0].ToString()}, {textBox4.Text.ToString()}, {DtPost.Rows[0].ItemArray[0].ToString()}, {Proizvod}, " +
                    $"{Categoria}, {textBox7.Text.ToString()}, {textBox6.Text.ToString()}, '{textBox2.Text.ToString()}', '{PutiFoto.ToString()}')", Con);

                InsertAll.ExecuteNonQuery();

                Con.Close();

                this.Hide();
                Avtclient F2 = new Avtclient(0, 0);
                F2.ShowDialog();
                this.Close();
            }
            catch
            {

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK) {
                pictureBox1.ImageLocation = openFileDialog.FileName;
                PutiFoto = openFileDialog.FileName;
            }
        }
    }
}
