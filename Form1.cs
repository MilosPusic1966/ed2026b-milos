using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ed2026b_milos
{
    public partial class Form1 : Form
    {
        int br_red;
        DataTable podaci;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            podaci = new DataTable();
            
            SqlConnection veza = konekcija.povezi();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM ucenik", veza);
            adapter.Fill(podaci);
            br_red = 0;
            prikaz();
        }
        private void prikaz()
        {
            if (podaci.Rows.Count == 0)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
                textBox8.Text = "";
            }
            else
            {
                textBox1.Text = podaci.Rows[br_red]["id"].ToString();
                textBox2.Text = podaci.Rows[br_red]["ime"].ToString();
                textBox3.Text = podaci.Rows[br_red]["prezime"].ToString();
                textBox4.Text = podaci.Rows[br_red]["jmbg"].ToString();
                textBox5.Text = podaci.Rows[br_red]["email"].ToString();
                textBox6.Text = podaci.Rows[br_red]["pass"].ToString();
                textBox7.Text = podaci.Rows[br_red]["adresa"].ToString();
                textBox8.Text = podaci.Rows[br_red]["uloga"].ToString();
            }
            if (br_red == 0)
            {
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
            }
            else
            {
                btnPrev.Enabled = true;
                btnFirst.Enabled = true;
            }
            if (br_red == podaci.Rows.Count - 1)
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
            }
            else
            {
                btnNext.Enabled = true;
                btnLast.Enabled = true;
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            br_red++;
            prikaz();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            br_red--;
            prikaz();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            br_red = 0;
            prikaz();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            br_red=podaci.Rows.Count - 1;
            prikaz();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string naredba = "INSERT INTO ucenik VALUES('"+textBox2.Text+"','"+textBox3.Text+"','"+textBox4.Text+"','"+textBox5.Text+"','"+textBox6.Text+"','"+textBox7.Text+"','"+textBox8.Text+"')";
            SqlConnection veza = konekcija.povezi();
            veza.Open();
            SqlCommand komanda = new SqlCommand(naredba, veza);
            komanda.ExecuteNonQuery();
            veza.Close();
            // pokupi podatke sa servera

            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM ucenik", veza);
            podaci.Clear();
            adapter.Fill(podaci);
            
            br_red = podaci.Rows.Count - 1;
            prikaz();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            // ovde smo stali
            string naredba = "DELETE FROM ucenik WHERE id="+textBox1.Text;
            SqlConnection veza = konekcija.povezi();
            veza.Open();
            SqlCommand komanda = new SqlCommand(naredba, veza);
            komanda.ExecuteNonQuery();
            veza.Close();
            // pokupi podatke sa servera

            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM ucenik", veza);
            podaci.Clear();
            adapter.Fill(podaci);

            if (br_red > podaci.Rows.Count - 1) 
                br_red = podaci.Rows.Count - 1;
            prikaz();
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            string naredba = "UPDATE ucenik SET ime='"+textBox2.Text+"', prezime='"+textBox3.Text+"', jmbg='"+textBox4.Text+"', email='"+textBox5.Text+"', pass='"+textBox6.Text+"', adresa='"+textBox7.Text+"', uloga='"+textBox8.Text+"' WHERE id="+textBox1.Text;
            SqlConnection veza = konekcija.povezi();
            veza.Open();
            SqlCommand komanda = new SqlCommand(naredba, veza);
            komanda.ExecuteNonQuery();
            veza.Close();
            // pokupi podatke sa servera

            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM ucenik", veza);
            podaci.Clear();
            adapter.Fill(podaci);
            prikaz();

        }
    }
}
