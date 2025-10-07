using Microsoft.Data.SqlClient;
using System.Data;

namespace DB_Connection_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection("Data Source=DESKTOP-PL7RLHR\\SQLEXPRESS;Initial Catalog=Company_SD;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand command = new SqlCommand("select Fname, SSN, Salary from Employee", connection);

            //Disconnected Mode
            Console.WriteLine("Disconnected Mode:\n-------------------");
            DataTable table = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"ID: {row["SSN"]} -- Name: {row["Fname"]} -- Salary: {row["Salary"]}");
            }
            Console.WriteLine("=====================================");

            //SqlCommandBuilder Example:
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.InsertCommand = builder.GetInsertCommand();
            adapter.UpdateCommand = builder.GetUpdateCommand();
            adapter.DeleteCommand = builder.GetDeleteCommand();

            //insert new row
            DataRow row1 = table.NewRow();
            row1["SSN"] = 707026;
            row1["Fname"] = "Ramy";
            row1["Salary"] = 8000;
            table.Rows.Add(row1);
            //Update an existing row
            table.Rows[1]["Salary"] = 6775;
            table.Rows[1]["Fname"] = "mody";
            //Delete a row
            //table.Rows[8].Delete();
            //Update the DB with new modificaitons
            adapter.Update(table);
            Console.WriteLine("Table after modifications:...\n-------------------");
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"ID: {row["SSN"]} -- Name: {row["Fname"]} -- Salary: {row["Salary"]}");
            }

            //===============================================================================

            Console.WriteLine("=====================================");
            //Connected Mode
            Console.WriteLine("Connected Mode:\n-------------------");
            connection.Open();
            command.CommandText = "select Pname, Pnumber, City from Project";
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"ProjectID: {reader["Pnumber"]} -- ProjectName: {reader["Pname"]} -- City: {reader["City"]}");
            }
            connection.Close();
            Console.WriteLine("=====================================");
        }
    }
}
