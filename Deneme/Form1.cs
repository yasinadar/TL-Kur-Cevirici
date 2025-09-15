using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace TL_Kur_Programı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void miktar_kontrol()
        {
            if (comboBox1.Text == "" && comboBox2.Text == "")
            {
                miktar.ReadOnly = true;
            }
            else
            {
                miktar.ReadOnly = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            bool tema = Settings.Default.Tema;
            if (Settings.Default.Tema)
            {
                checkBox1.Checked = false;
                checkBox2.Checked = true;
                
            }
            else
            {
                checkBox2.Checked = false;
                checkBox1.Checked = true;
                
            }

            string bugun = "https://www.tcmb.gov.tr/kurlar/today.xml";
            var xmldoc = new XmlDocument();
            xmldoc.Load(bugun);
            DateTime tarih = Convert.ToDateTime(xmldoc.SelectSingleNode("//Tarih_Date").Attributes["Tarih"].Value);

            string dolar_alis = xmldoc.SelectSingleNode("Tarih_Date/Currency [@Kod='USD']/BanknoteBuying").InnerXml;
            label1.Text = string.Format(dolar_alis);
            label1.Text = label1.Text.Replace(".", ",");

            string euro_alis = xmldoc.SelectSingleNode("Tarih_Date/Currency [@Kod='EUR']/BanknoteBuying").InnerXml;
            label3.Text = string.Format(euro_alis);
            label3.Text = label3.Text.Replace(".", ",");

            string dolar_satis = xmldoc.SelectSingleNode("Tarih_Date/Currency [@Kod='USD']/BanknoteSelling").InnerXml;
            label2.Text = string.Format(dolar_satis);
            label2.Text = label2.Text.Replace(".", ",");

            string euro_satis = xmldoc.SelectSingleNode("Tarih_Date/Currency [@Kod='EUR']/BanknoteSelling").InnerXml;
            label4.Text = string.Format(euro_satis);
            label4.Text = label4.Text.Replace(".", ",");

            comboBox1.Items.Add("Dolar");
            comboBox1.Items.Add("Euro");
            comboBox1.Items.Add("Türk Lirası");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Dolar")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Türk Lirası");
            }
            else if (comboBox1.Text == "Euro")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Türk Lirası");
            }
            else if (comboBox1.Text == "Türk Lirası")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Euro");
                comboBox2.Items.Add("Dolar");
            }

            miktar.Text = "0";
            textBox1.Text = "0";
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            miktar.Text = "0";
            textBox1.Text = "0";
        }

        bool move;
        int mouse_x;
        int mouse_y;

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void panel3_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void panel3_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button_minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void miktar_Enter(object sender, EventArgs e)
        {
            miktar_kontrol();
            if (miktar.Text == "0")
            {
                miktar.Text = "";
                textBox1.Text = "0";
            }

        }

        private void miktar_Leave(object sender, EventArgs e)
        {
            if (miktar.Text == "")
            {
                miktar.Text = "0";
            }
        }

        private double ceviri_sonucu;

        private void miktar_TextChanged(object sender, EventArgs e)
        {
            if (miktar.Text != "")
            {
                if (comboBox1.Text == "Dolar" && comboBox2.Text == "Türk Lirası")
                {
                    ceviri_sonucu = Convert.ToDouble(label2.Text) * Convert.ToDouble(miktar.Text);
                }
                else if (comboBox1.Text == "Euro" && comboBox2.Text == "Türk Lirası")
                {
                    ceviri_sonucu = Convert.ToDouble(label4.Text) * Convert.ToDouble(miktar.Text);
                }
                if (comboBox1.Text == "Türk Lirası" && comboBox2.Text == "Dolar")
                {
                    ceviri_sonucu = Convert.ToDouble(miktar.Text) / Convert.ToDouble(label2.Text);
                }
                else if (comboBox1.Text == "Türk Lirası" && comboBox2.Text == "Euro")
                {
                    ceviri_sonucu = Convert.ToDouble(miktar.Text) / Convert.ToDouble(label4.Text);
                }
            }

            textBox1.Text = ceviri_sonucu.ToString();

            if (miktar.Text == "")
            {
                textBox1.Text = "0";
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://allmylinks.com/squdesign");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (panel5.Visible == false)
            {
                panel5.Visible = true;
            }
            else
            {
                panel5.Visible = false;
            }

            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (panel6.Visible == false)
            {
                panel6.Visible = true;
            }
            else
            {
                panel6.Visible = false;
            }
        }

        
        private void checkBox1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                checkBox1.Checked = true;
            }
            else
            {
                checkBox1.Checked = true;
            }



        }

        private void checkBox2_Click(object sender, EventArgs e)
        {
            if (checkBox2.Checked == false)
            {
                checkBox2.Checked = true;
            }
            else
            {
                checkBox2.Checked = true;
            }


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                checkBox2.Checked = false;
            }
            this.BackgroundImage = Properties.Resources.Background_Blue;
            comboBox1.BackColor = Color.FromArgb(34, 33, 73);
            comboBox2.BackColor = Color.FromArgb(34, 33, 73);
            miktar.BackColor = Color.FromArgb(34, 33, 73);
            textBox1.BackColor = Color.FromArgb(34, 33, 73);
            panel4.BackColor = Color.FromArgb(24, 22, 59);
            panel5.BackColor = Color.FromArgb(43, 41, 90);
            panel6.BackColor = Color.FromArgb(43, 41, 90);
            checkBox1.BackColor = Color.FromArgb(43, 41, 90);
            checkBox2.BackColor = Color.FromArgb(43, 41, 90);

            linkLabel1.BackColor = Color.FromArgb(43, 41, 90);
            Settings.Default.Tema = false;
            Settings.Default.Save();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                checkBox1.Checked = false;
            }
            this.BackgroundImage = Properties.Resources.Background_Red;
            comboBox1.BackColor = Color.FromArgb(24, 24, 36);
            comboBox2.BackColor = Color.FromArgb(24, 24, 36);
            miktar.BackColor = Color.FromArgb(24, 24, 36);
            textBox1.BackColor = Color.FromArgb(24, 24, 36);
            panel4.BackColor = Color.FromArgb(8, 5, 12);
            panel5.BackColor = Color.FromArgb(44, 44, 65);
            panel6.BackColor = Color.FromArgb(44, 44, 65);
            checkBox1.BackColor = Color.FromArgb(44, 44, 65);
            checkBox2.BackColor = Color.FromArgb(44, 44, 65);

            linkLabel1.BackColor = Color.FromArgb(44, 44, 65);
            Settings.Default.Tema = true;
            Settings.Default.Save();
        }


    }
}
