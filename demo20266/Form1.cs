using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;


namespace demo20266
{
    public partial class Form1 : Form
    {

        NpgsqlConnection Con = new NpgsqlConnection("Host=127.0.0.1;Port=5433;Database=demo20266;Username=postgres;Password=123;");

        public Form1()
        {
            InitializeComponent();
        }

        int IdRoleGlav { get; set; }
        int IdUserGlav { get; set; }

        private void button1_Click(object sender, EventArgs e)
        {
            Con.Open();
            NpgsqlCommand Cmd = new NpgsqlCommand($"Select \"Id_role\", \"Id_user\" From \"User\" Where \"Login\" = '" + LoginV.Text.ToString() + "' AND \"Password\" ='" + PasswordV.Text.ToString() + "'", Con );
            
            DataTable Dt = new DataTable();

            Dt.Load(Cmd.ExecuteReader());

            int IdRole = int.Parse(Dt.Rows[0].ItemArray[0].ToString());
            int IdUser = int.Parse(Dt.Rows[0].ItemArray[1].ToString());
            IdRoleGlav = IdRole;
            IdUserGlav = IdUser;

            if (Dt.Rows.Count != 0)
            {
                this.Hide();
                Avtclient F2 = new Avtclient(IdRole, IdUser);
                F2.ShowDialog();
                this.Close();
            }

            else
            {
                MessageBox.Show("Логин или пароль введены не корректно");
            }
            
            Con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Avtclient F2 = new Avtclient(0, 0);
            F2.ShowDialog();
            this.Close();
        }
    }
}
