using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace DB_Connection_WinForms
{
    public partial class Form1 : Form
    {
        SqlConnection connection;
        SqlCommand command;
        SqlCommandBuilder builder;
        SqlDataAdapter adapter;
        public Form1()
        {
            InitializeComponent();
            connection = new SqlConnection("Data Source=DESKTOP-PL7RLHR\\SQLEXPRESS;Initial Catalog=Company_SD;Integrated Security=True;Trust Server Certificate=True");
            command = new SqlCommand("select SSN, Fname, Salary from Employee", connection);
            adapter = new SqlDataAdapter(command);
            builder = new SqlCommandBuilder(adapter);
            adapter.InsertCommand = builder.GetInsertCommand();
            adapter.UpdateCommand = builder.GetUpdateCommand();
            adapter.DeleteCommand = builder.GetDeleteCommand();
        }

        List<Employee> emps = new List<Employee>();

        private void button1_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            emps.Clear();
            while (reader.Read())
            {
                emps.Add(new Employee { ID = Convert.ToInt32(reader["SSN"]), Name = reader["Fname"].ToString(), Salary = Convert.ToInt32(reader["SSN"]) });
            }
            connection.Close();


            comboBox1.DataSource = null;
            comboBox1.DataSource = emps;
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "ID";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Employee? emp = comboBox1.SelectedItem as Employee;
            if (emp != null)
            {
                label2.Text = $"ID: {emp.ID}\nName: {emp.Name}\nSalary: {emp.Salary}";
            }
        }

        private void button2_Click(object sender, EventArgs e) //increase salary
        {
            Employee? emp = comboBox1.SelectedItem as Employee;
            if (emp != null)
            {
                emp.Salary -= 500;
                if (emp.Salary < 0) emp.Salary = 0;

                label2.Text = $"ID: {emp.ID}\nName: {emp.Name}\nSalary: {emp.Salary}";
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    if ((int)row["SSN"] == emp.ID)
                    {
                        row["Salary"] = emp.Salary;
                        adapter.Update(dt);
                        break;
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e) //decrease salary
        {
            Employee? emp = comboBox1.SelectedItem as Employee;
            if (emp != null)
            {
                emp.Salary += 500;

                label2.Text = $"ID: {emp.ID}\nName: {emp.Name}\nSalary: {emp.Salary}";
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    if ((int)row["SSN"] == emp.ID)
                    {
                        row["Salary"] = emp.Salary;
                        adapter.Update(dt);
                        break;
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int empID = 0;
            bool checkID = int.TryParse(ID_txtbox.Text.Trim(), out empID);
            if (checkID)
            {
                string? _name = Fname.Text;
                int _salary = Convert.ToInt32(Salary.Text);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                bool existedEmpFlag = false;
                foreach (DataRow row in dt.Rows)
                {
                    if (empID == (int)row["SSN"])
                    {
                        existedEmpFlag = true;
                        break;
                    }
                }
                if (existedEmpFlag == false)
                {
                    DataRow row = dt.NewRow();
                    row["SSN"] = empID;
                    row["Fname"] = _name;
                    row["Salary"] = _salary;
                    dt.Rows.Add(row);
                    adapter.Update(dt);
                    MessageBox.Show("Employee Added Successfully");
                }
                else
                    MessageBox.Show("Existed employee ID!!");

            }
            else
                MessageBox.Show("Invalid ID Entry....");
            ID_txtbox.Text = null;
            Fname.Text = null;
            Salary.Text = null;

        }
    }

    internal class Employee
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public int? Salary { get; set; }
    }
}
