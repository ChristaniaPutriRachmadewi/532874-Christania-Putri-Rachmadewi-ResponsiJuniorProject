using Npgsql;
using System.ComponentModel.Design;
using System.Data;
namespace responsiJunpro
{
    public partial class Form1 : Form
    {
        private readonly = "Host=localhost; Port=5432; username=postgres; password= Cristania225; Database=responsiJunpro";
        private DataGridViewRow? _selectedRow;
        private void LoadData()
        {

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM developer";
                    using var cmd = new NpgsqlCommand(query, connection);
                    using var rd = cmd.ExecuteReader();
                    var dataTable = new DataTable();
                    dataTable.Load(rd);
                    DataGridView.DataSource = null;
                    DataGridView.DataSource = dataTable;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        
        private void ClearInputFields()
        {
            tbDevName.Clear();
            cbProject.Clear();
            cbContract.Clear();
            tbFeature.Text.Clear();
            tbBug.Text.Clear();
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tbFeature_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvPerformance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbDevName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbProject_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbContract_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tbBug_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
