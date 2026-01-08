using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project01_AdonetCustomer
{
    public partial class FrmCity : Form
    {
        public FrmCity()
        {
            InitializeComponent();
        }

        SqlConnection sqlConnection = new SqlConnection("Server=ırmak\\SQLEXPRESS;initial catalog=DbCustomer;integrated security=true");
        private void btnListClick(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Select * From TblCity", sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            sqlConnection.Close();
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();

            // 1. CityId'nin en son değerini çek
            int newCityId = 1;
            SqlCommand getMaxIdCommand = new SqlCommand("SELECT ISNULL(MAX(CityId), 0) FROM TblCity", sqlConnection);
            object result = getMaxIdCommand.ExecuteScalar();
            if (result != DBNull.Value)
            {
                newCityId = Convert.ToInt32(result) + 1;
            }

            // 2. Tek bir insert komutu ile tüm veriyi ekle
            SqlCommand command = new SqlCommand("INSERT INTO TblCity (CityId, CityName, CityCountry) VALUES (@cityId, @cityName, @cityCountry)", sqlConnection);
            command.Parameters.AddWithValue("@cityId", newCityId);
            command.Parameters.AddWithValue("@cityName", txtCityName.Text);
            command.Parameters.AddWithValue("@cityCountry", txtCityCountry.Text);

            command.ExecuteNonQuery();
            sqlConnection.Close();

            MessageBox.Show("Şehir başarılı bir şekilde eklendi");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Delete From TblCity Where CityId=@cityId", sqlConnection);
            command.Parameters.AddWithValue("@cityId", txtCityId.Text);
            command.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Şehir balarılı bir şekilde silindi", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Update TblCity Set CityName=@cityName,CityCountry=@cityCountry where CityId=@cityId", sqlConnection);
            command.Parameters.AddWithValue("@cityName", txtCityName.Text);
            command.Parameters.AddWithValue("@cityCountry", txtCityCountry.Text);
            command.Parameters.AddWithValue("cityId", txtCityId.Text);
            command.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Şehir başarılı bir şekilde güncellendi", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Select * From TblCity Where CityName=@cityName", sqlConnection);
            command.Parameters.AddWithValue("@cityName", txtCityName.Text);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            sqlConnection.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Şimdilik boş bırakabilirsin veya ne yapmasını istiyorsan yaz
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Şimdilik boş bırakabilirsin
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Örneğin form yüklenirken veritabanı bağlantısı yapılabilir
        }


    }
}