using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo20266
{
    public partial class Avtclient : Form
    {
        NpgsqlConnection Con = new NpgsqlConnection("Host=127.0.0.1;Port=5433;Database=demo20266;Username=postgres;Password=123;");

        int IdRoleGlav {  get; set; }
        int IdUserGlav { get; set; }


        
        public Avtclient(int IdRole, int IdUser)
        {
            InitializeComponent();
            IdRoleGlav = IdRole;
            IdUserGlav = IdUser;

            if (IdRole > 0)
            {
                
                Con.Open();
                NpgsqlCommand Cmd = new NpgsqlCommand($"Select \"Familia\",\"Name\",\"Otchestvo\" From \"User\" Where \"Id_user\" =" + IdUser.ToString(), Con);


                DataTable DtFio = new DataTable();
                DtFio.Load(Cmd.ExecuteReader());

                FIO.Text = DtFio.Rows[0].ItemArray[0].ToString() + " " + DtFio.Rows[0].ItemArray[1].ToString() + " " + DtFio.Rows[0].ItemArray[2].ToString();
                Con.Close();
            }
            else
            {
                FIO.Visible = false;
            }
                //
                Con.Open();
                NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\";", Con);

                DataTable DtTovar = new DataTable();
                DtTovar.Load(CmdTovar.ExecuteReader());
                foreach (DataRow Dr in DtTovar.Rows)
                {
                    UserControl1 Element = new UserControl1();
                    Element.label1.Text += Dr.ItemArray[7].ToString();
                    Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                    Element.label3.Text += Dr.ItemArray[10].ToString();
                    Element.label4.Text += Dr.ItemArray[6].ToString();
                    Element.label5.Text += Dr.ItemArray[5].ToString();


                    Element.label6.Text += Dr.ItemArray[4].ToString();
                    Element.label7.Text += Dr.ItemArray[3].ToString();
                    Element.label8.Text += Dr.ItemArray[9].ToString();
                    if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                    {
                        Element.pictureBox1.Load("picture.png");
                    }
                    else
                    {
                        Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                    }
                    Element.label2.Text += Dr.ItemArray[8].ToString();
                    Compact.Controls.Add(Element);

                }
            Con.Close(); 
            //
        }


        private void Exit_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 F1 = new Form1();
            F1.ShowDialog();
            this.Close();
        }

        //Поисковик
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ClearCompact();
            AllPoiskSort();
      
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearCompact();
            AllPoiskSort();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearCompact();
            AllPoiskSort();
        }
        
        void ClearCompact()
        {
            Compact.Controls.Clear();
        }

        void AllPoiskSort()
        {
            Con.Open();
            if (comboBox2.SelectedIndex == 0 || comboBox2.SelectedIndex == -1)
            {
                if (comboBox1.SelectedIndex == 0) {
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\" ORDER BY \"Kol_sklad\" ASC;", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());

                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }


                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();
                }
                else if(comboBox1.SelectedIndex == 1) {

                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\" ORDER BY \"Kol_sklad\" DESC;", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());

                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }


                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();
                }
                else
                {
                    if (Con.State == ConnectionState.Open) Con.Close();
                    Con.Open();
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                        $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                        $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                        $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                        $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                        $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                        $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\";", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());
                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }

                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null" )
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();
                }
            }




            else if (comboBox2.SelectedIndex == 1) {
                if (comboBox1.SelectedIndex == 0) {
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\" ORDER BY \"Kol_sklad\" ASC;", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());

                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[5].ToString() != "Kari") { continue; }
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }


                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();

                }
                else if (comboBox1.SelectedIndex == 1) {
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\" ORDER BY \"Kol_sklad\" DESC;", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());

                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[5].ToString() != "Kari") { continue; }
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }


                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();

                }
                else
                {
                    Con.Open();
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                        $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                        $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                        $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                        $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                        $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                        $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\";", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());
                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();
                }
            }



            else if (comboBox2.SelectedIndex == 2) {
                if (comboBox1.SelectedIndex == 0) {
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\" ORDER BY \"Kol_sklad\" ASC;", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());

                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[5].ToString() != "Обувь для вас") { continue; }
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }


                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();

                }
                else if (comboBox1.SelectedIndex == 1) {
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                    $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                    $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                    $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                    $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                    $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                    $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\" ORDER BY \"Kol_sklad\" DESC;", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());

                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        if (Dr.ItemArray[5].ToString() != "Обувь для вас") { continue; }
                        if (Dr.ItemArray[7].ToString().Contains(textBox1.Text)) { }
                        else if (Dr.ItemArray[2].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[10].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[6].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[5].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[4].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[3].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else if (Dr.ItemArray[9].ToString().ToLower().Contains(textBox1.Text.ToLower())) { }
                        else { continue; }


                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();

                }
                else
                {
                    Con.Open();
                    NpgsqlCommand CmdTovar = new NpgsqlCommand($"SELECT \"Id_tovara\", \"Artikul\", " +
                        $"(SELECT \"Name_Tovar\" FROM \"Name_tovara\" WHERE \"Id_name_tovar\" = \"Id_Name_Tovar\"), " +
                        $"(SELECT \"ED_izmer\" FROM \"ED_izmerenia\" WHERE \"Id_ED\" = \"ID_ED\"), \"Price\", " +
                        $"(SELECT \"Name_postavhik\" FROM \"Postavhiki\" WHERE \"Id_postavhik\" = \"Id_Postavhik\"), " +
                        $"(SELECT \"Name_proizvod\" FROM \"Proizvoditeli\" WHERE \"Id_proizvod\" = \"Id_Proizvod\"), " +
                        $"(SELECT \"Categori\" FROM \"Categori_tovara\" WHERE \"Id_categori\" = \"Id_Categori\"), " +
                        $"\"Skidka_deistv\", \"Kol_sklad\", \"Opisanie_tovara\", \"Foto\" FROM public.\"Tovar\";", Con);

                    DataTable DtTovar = new DataTable();
                    DtTovar.Load(CmdTovar.ExecuteReader());
                    foreach (DataRow Dr in DtTovar.Rows)
                    {
                        UserControl1 Element = new UserControl1();
                        Element.label1.Text += Dr.ItemArray[7].ToString();
                        Element.label1.Text = Element.label1.Text + " | " + Dr.ItemArray[2];
                        Element.label3.Text += Dr.ItemArray[10].ToString();
                        Element.label4.Text += Dr.ItemArray[6].ToString();
                        Element.label5.Text += Dr.ItemArray[5].ToString();


                        Element.label6.Text += Dr.ItemArray[4].ToString();
                        Element.label7.Text += Dr.ItemArray[3].ToString();
                        Element.label8.Text += Dr.ItemArray[9].ToString();
                        if (Dr.ItemArray[11].ToString() == "NULL" || Dr.ItemArray[11].ToString() == "Null")
                        {
                            Element.pictureBox1.Load("picture.png");
                        }
                        else
                        {
                            Element.pictureBox1.Load(Dr.ItemArray[11].ToString());
                        }
                        Element.label2.Text += Dr.ItemArray[8].ToString();
                        Compact.Controls.Add(Element);

                    }
                    Con.Close();
                }
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            this.Hide();
            DobIzm DobIzm = new DobIzm();
            DobIzm.ShowDialog();
            this.Close();
        }
    }
}
