using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Red_Doorz
{
    public partial class Booking : Form
    {
        public Booking()
        {
            InitializeComponent();
        }

        private void Booking_Load(object sender, EventArgs e)
        {   
            AlamatHotel.Items.Add("Jl. Masjid no.11, Purwokerto");
            AlamatHotel.Items.Add("Jl. Mawar no.67, Purwokerto");
            AlamatHotel.Items.Add("Jl. Kemuning no.02, Surabaya");
            JenisKamar.Items.Add("Single Room");
            JenisKamar.Items.Add("Double Room");
            JenisKamar.Items.Add("Twin Room");
            LamaMenginap.Items.Add("1 hari");
            LamaMenginap.Items.Add("2 hari");
            LamaMenginap.Items.Add("3 hari");
        
        }

        void Bersih()
        {
            NamaPemesan.Clear();
            NoTelephone.Clear();
            Kamar.Clear();
            TotalHarga.Clear();
            AlamatHotel.Text = "";
            JenisKamar.Text = "";
            LamaMenginap.Text = "";
        }

        private void TombolBooking_Click(object sender, EventArgs e)
        { 
            if ((NamaPemesan.Text != "") && (NoTelephone.Text != "") && (AlamatHotel.Text != "") && (Kamar.Text != "") && (JenisKamar.Text != "") && (LamaMenginap.Text != "") && (TotalHarga.Text != ""))
            {
                MessageBox.Show("Booking Kamar Berhasil! Terimakasih Telah Menggunakan Layanan Ini");
                string[] baris = new string[8];
                ListViewItem item;

                baris[0] = NamaPemesan.Text;
                baris[1] = NoTelephone.Text;
                baris[2] = AlamatHotel.Text;
                baris[3] = Kamar.Text;
                baris[4] = JenisKamar.Text;
                baris[5] = TanggalBooking.Value + "";
                baris[6] = LamaMenginap.Text;
                baris[7] = TotalHarga.Text;

                item = new ListViewItem(baris);
                listView1.Items.Add(item);
                Bersih();
            }
            else
            {
                MessageBox.Show("Mohon Untuk Melengkapi Data Terlebih Dahulu!");
            }
        }

        private void TombolProcess_Click(object sender, EventArgs e)
        {
            if ((NamaPemesan.Text != "") && (NoTelephone.Text != "") && (AlamatHotel.Text != "") && (Kamar.Text != "") && (JenisKamar.Text != "") && (LamaMenginap.Text != ""))
            {
                double harga = 0;
                string room = JenisKamar.SelectedItem.ToString();
                if (room == "Single Room")
                {
                    harga = 100000;
                }
                else if (room == "Double Room")
                {
                    harga = 200000;
                }
                else if (room == "Twin Room")
                {
                    harga = 300000;
                }

                double waktu = 0;
                string time = LamaMenginap.SelectedItem.ToString();
                if (time == "1 hari")
                {
                    waktu = 1;
                }
                else if (time == "2 hari")
                {
                    waktu = 2;
                }
                else if (time == "3 hari")
                {
                    waktu = 3;
                }

                double jumlah = double.Parse(Kamar.Text);
                var total = harga * waktu * jumlah;
                TotalHarga.Text = total.ToString();
            }
            else
            {
                MessageBox.Show("Mohon Untuk Melengkapi Data Terlebih Dahulu!");
            }
        }

        private void batalkanBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Apakah Anda Ingin Membatalkan Booking?");
            MessageBox.Show("Booking Kamar Berhasil Dibatalkan");
            listView1.Items.Clear();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login Form = new Login();
            Form.ShowDialog();
        }
    }
}
