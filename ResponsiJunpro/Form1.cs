using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ResponsiJunpro
{
    // =====================
    // OOP Payroll System
    // =====================

    // ABSTRACT CLASS
    public abstract class DeveloperPayroll
    {
        public decimal Fitur { get; set; }
        public decimal Bug { get; set; }

        public abstract decimal HitungGaji();
    }

    // FREELANCER = CHILD CLASS
    public class FreelancerPayroll : DeveloperPayroll
    {
        public override decimal HitungGaji()
        {
            decimal skor = 100 * (1 - ((2 * Bug) / (3 * Fitur)));
            if (Fitur == 0) skor = 0;

            if (skor >= 80)
                return Fitur * 500000;
            else if (skor >= 50)
                return Fitur * 400000;
            else
                return Fitur * 250000;
        }
    }

    // FULLTIME = CHILD CLASS
    public class FulltimePayroll : DeveloperPayroll
    {
        public override decimal HitungGaji()
        {
            decimal pokok = 5000000;
            decimal skor = (10 * Fitur) - (5 * Bug);
            decimal bonus = skor * 20000;
            decimal total = pokok + bonus;

            return total < 0 ? 0 : total;
        }
    }

    //inheritance
    public partial class Form1 : Form
    {
        //encapsulation
        private NpgsqlConnection conn;
        private string connString = "Host=127.0.0.1;Port=5432;Username=postgres;Password=informatika;Database=responsi";
        private string sql = "";
        private NpgsqlCommand cmd;
        private DataTable dt;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

        }

        private void EstablishConn(string connstring)
        {
            try
            {
                this.connString = connstring;
                conn = new NpgsqlConnection(connString);
                conn.Open();
                MessageBox.Show("Connection to PostgreSQL is successful!", "Connection Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to PostgreSQL! Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EstablishConn()
        {
            MessageBox.Show("Connection to PostgreSQL is success", "Initializing Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            EstablishConn();
            EstablishConn(connString);
            LoadProyek();
            LoadStatus();
            LoadData();
        }

        // Load Proyek
        private void LoadProyek()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT id_proyek, nama_proyek FROM proyek";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cbproyek.DisplayMember = "nama_proyek";
                        cbproyek.ValueMember = "id_proyek";
                        cbproyek.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Load Status
        private void LoadStatus()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT id_status, nama_status FROM status";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cbstatus.DisplayMember = "nama_status";
                        cbstatus.ValueMember = "id_status";
                        cbstatus.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // LOAD DATA + HITUNG GAJI
        private void LoadData()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    sql = @"
                SELECT 
                    dev.id_dev,
                    dev.nama,
                    
                    p.nama_proyek AS proyek,
                    s.nama_status AS status,

                    dev.fitur_selesai,
                    dev.jumlah_bug,
                    dev.gaji
                FROM developer dev
                JOIN proyek p ON dev.id_proyek = p.id_proyek
                JOIN status s ON dev.id_status = s.id_status
                ORDER BY dev.id_dev;
            ";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        dt = new DataTable();
                        adapter.Fill(dt);
                        dgv.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private bool CheckBudget(string idProyek, decimal gajiBaru, string? idDevLama = null)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Hitung total gaji existing untuk proyek tersebut
                    string sql = @"
                SELECT COALESCE(SUM(gaji),0)
                FROM developer
                WHERE id_proyek = @id_proyek
                AND (@id_dev IS NULL OR id_dev != @id_dev)
            ";

                    decimal totalGaji = 0;

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_proyek", idProyek);
                        cmd.Parameters.AddWithValue("@id_dev", (object?)idDevLama ?? DBNull.Value);

                        totalGaji = (decimal)cmd.ExecuteScalar();
                    }

                    // Ambil budget proyek
                    sql = "SELECT budget FROM proyek WHERE id_proyek = @id_proyek";

                    decimal budget = 0;

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_proyek", idProyek);
                        budget = (decimal)cmd.ExecuteScalar();
                    }

                    // Cek apakah melebihi budget
                    return (totalGaji + gajiBaru) <= budget;
                }
            }
            catch
            {
                return false;
            }
        }



        // ====== HITUNG GAJI ======
        private decimal HitungGaji(string status, decimal fitur, decimal bug)
        {
            DeveloperPayroll payroll;

            if (status == "freelancer")
                payroll = new FreelancerPayroll();
            else
                payroll = new FulltimePayroll();

            payroll.Fitur = fitur;
            payroll.Bug = bug;

            return payroll.HitungGaji(); // polymorphism di sini!
        }


        // INSERT Developer
        private void btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {
                decimal fitur = 0;
                decimal bug = 0;

                decimal.TryParse(tbfitur.Text, out fitur);
                decimal.TryParse(tbbug.Text, out bug);

                string status = cbstatus.Text.ToLower();

                decimal gaji = HitungGaji(status, fitur, bug);

                if (string.IsNullOrEmpty(tbnamadev.Text))
                {
                    MessageBox.Show("Nama harus diisi!");
                    return;
                }
                // ===== CEK BUDGET =====
                string idProyek = cbproyek.SelectedValue.ToString();
                if (!CheckBudget(idProyek, gaji))
                {
                    MessageBox.Show("Gagal! Gaji total melebihi budget proyek.", "Budget Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_insert(@id_dev, @nama, @id_proyek, @id_status, @fitur_selesai, @jumlah_bug)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", Guid.NewGuid().ToString());
                        cmd.Parameters.AddWithValue("@nama", tbnamadev.Text);
                        cmd.Parameters.AddWithValue("@id_proyek", cbproyek.SelectedValue);
                        cmd.Parameters.AddWithValue("@id_status", cbstatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@fitur_selesai", fitur);
                        cmd.Parameters.AddWithValue("@jumlah_bug", bug);

                        cmd.ExecuteScalar();
                    }

                    // UPDATE field gaji setelah insert
                    string lastIdSql = "UPDATE developer SET gaji=@gaji WHERE id_dev=(SELECT id_dev FROM developer ORDER BY id_dev DESC LIMIT 1)";
                    using (var updateCmd = new NpgsqlCommand(lastIdSql, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@gaji", gaji);
                        updateCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data berhasil ditambahkan!");
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Insert: " + ex.Message);
            }
        }

        // UPDATE Developer
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                decimal fitur = decimal.Parse(tbfitur.Text);
                decimal bug = decimal.Parse(tbbug.Text);
                string status = cbstatus.Text.ToLower();

                decimal gaji = HitungGaji(status, fitur, bug);
                // ===== CEK BUDGET =====
                string idProyek = cbproyek.SelectedValue.ToString();
                string idDevLama = lbl_KaryawanTerpilih.Text;

                if (!CheckBudget(idProyek, gaji, idDevLama))
                {
                    MessageBox.Show("Gagal! Gaji total melebihi budget proyek.", "Budget Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (lbl_KaryawanTerpilih.Text == "")
                {
                    MessageBox.Show("Pilih data dulu!");
                    return;
                }

                

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_update(@id_dev, @nama, @id_proyek, @id_status, @fitur_selesai, @jumlah_bug, @gaji)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", lbl_KaryawanTerpilih.Text);
                        cmd.Parameters.AddWithValue("@nama", tbnamadev.Text);
                        cmd.Parameters.AddWithValue("@id_proyek", cbproyek.SelectedValue);
                        cmd.Parameters.AddWithValue("@id_status", cbstatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@fitur_selesai", fitur);
                        cmd.Parameters.AddWithValue("@jumlah_bug", bug);
                        cmd.Parameters.AddWithValue("@gaji", gaji);

                        cmd.ExecuteScalar();
                    }

                    MessageBox.Show("Data berhasil diubah!");
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update: " + ex.Message);
            }
        }

        // DELETE Developer
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_delete(@id_dev)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", lbl_KaryawanTerpilih.Text);
                        cmd.ExecuteScalar();
                    }
                }

                MessageBox.Show("Data berhasil dihapus!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete: " + ex.Message);
            }
        }

        // DATA GRID CLICK
        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv.Rows[e.RowIndex];

                lbl_KaryawanTerpilih.Text = row.Cells["id_dev"].Value.ToString();
                tbnamadev.Text = row.Cells["nama"].Value.ToString();

                // Cari id proyek berdasarkan nama proyek yang tampil
                cbproyek.Text = row.Cells["proyek"].Value.ToString();

                // Cari id status berdasarkan nama status yang tampil
                cbstatus.Text = row.Cells["status"].Value.ToString();

                tbfitur.Text = row.Cells["fitur_selesai"].Value.ToString();
                tbbug.Text = row.Cells["jumlah_bug"].Value.ToString();
            }
        }

    }
}
