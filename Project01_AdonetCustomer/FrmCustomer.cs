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
using System.Globalization;



namespace Project01_AdonetCustomer
{
    public partial class FrmCustomer : Form
    {
        public FrmCustomer()
        {
            InitializeComponent();
        }
        SqlConnection sqlConnection = new SqlConnection("Server=ırmak\\SQLEXPRESS;initial catalog=DbCustomer;integrated security=true");


        private void btnList_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Select CustomerId,CustomerName,CustomerSurname,CustomerBalance,CustomerStatus,CityName\r\nFrom TblCustomer Inner Join TblCity On TblCity.CityId=TblCustomer.CustomerCity", sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            sqlConnection.Close();
        }

        private void btnProcedure_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Execute CustomerListWithCity", sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            sqlConnection.Close();
        }
        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Select * From TblCity",sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter( command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            cmbCity.ValueMember= "CityId";
            cmbCity.DisplayMember= "CityName";
            cmbCity.DataSource = dataTable;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (sqlConnection.State != ConnectionState.Open)
                    sqlConnection.Open();

                SqlCommand command = new SqlCommand("INSERT INTO TblCustomer " +
                    "(CustomerName, CustomerSurname, CustomerCity, CustomerBalance, CustomerStatus) VALUES " +
                    "(@customerName, @customerSurname, @customerCity, @customerBalance, @customerStatus)", sqlConnection);

                command.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
                command.Parameters.AddWithValue("@customerSurname", txtCustomerSurname.Text);

                // Şehir
                command.Parameters.AddWithValue("@customerCity", cmbCity.SelectedValue);

                // BAKİYE DÜZELTME
                string rawBalance = txtBalance.Text.Trim();
                rawBalance = rawBalance.Replace(".", ","); // Noktayı virgüle çevir

                decimal balance;
                if (!decimal.TryParse(rawBalance, NumberStyles.Any, new CultureInfo("tr-TR"), out balance))
                {
                    MessageBox.Show("Lütfen geçerli bir bakiye giriniz. Örnek: 150,50");
                    return;
                }
                command.Parameters.AddWithValue("@customerBalance", balance);

                // Durum
                if (rdbActive.Checked)
                {
                    command.Parameters.AddWithValue("@customerStatus", true);
                }
                else if (rdbPassive.Checked)
                {
                    command.Parameters.AddWithValue("@customerStatus", false);
                }
                else
                {
                    MessageBox.Show("Lütfen müşteri durumunu seçin.");
                    return;
                }

                command.ExecuteNonQuery();
                MessageBox.Show("Müşteri başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                    sqlConnection.Close();
            }
        }
        private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Delete From TblCustomer Where CustomerId=@customerId", sqlConnection);
            command.Parameters.AddWithValue("@customerId", txtCustomerId.Text);
            command.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Müşteri başarılı bir şekilde silindi", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Update TblCustomer Set" +
                " CustomerName=@customerName,CustomerSurname=@customerSurname,CustomerCity=@customerCity,CustomerBalance=@customerBalance" +
                "CustomerStatus=@customerStatus where CustomerId=@customerId", sqlConnection);
            command.Parameters.AddWithValue("@customerName",txtCustomerName.Text);
            command.Parameters.AddWithValue("@customerSurname",txtCustomerSurname.Text);
            command.Parameters.AddWithValue("@customerCity",cmbCity.SelectedValue);
            command.Parameters.AddWithValue("@customerBalance",txtBalance.Text);
            command.Parameters.AddWithValue("@customerId",txtCustomerId.Text);
            if (rdbActive.Checked)
            {
                command.Parameters.AddWithValue("@customerStatus", true);
            }
            if (rdbPassive.Checked)
            {
                command.Parameters.AddWithValue("@customerStatus", false);
            }
            command.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Müşteri Başarıyla Güncellendi");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand command = new SqlCommand("Select CustomerId,CustomerName,CustomerSurname,CustomerBalance,CustomerStatus,CityName\r\nFrom TblCustomer Inner Join TblCity On TblCity.CityId=TblCustomer.CustomerCity Where CustomerName=@customerName", sqlConnection);
            command.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            sqlConnection.Close();
        }
        // ekleme,güncelleme ve arama işleminde hata var tekrar dön!
    }
}
