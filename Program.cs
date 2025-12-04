using System;
using System.Data.SqlClient;

namespace StudentCRUD
{
    class Program
    {
        // SQL Server Connection String
        static string conString = "Server=LAPTOP-7K5MS1L7\\SQLEXPRESS;Database=SchoolDB;Integrated Security=True;";



        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== STUDENT CRUD APPLICATION ===");
                Console.WriteLine("1. Insert Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. View All Students");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        InsertStudent();
                        break;
                    case 2:
                        UpdateStudent();
                        break;
                    case 3:
                        ViewStudents();
                        break;
                    case 4:
                        DeleteStudent();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        // ================= INSERT ===================
        static void InsertStudent()
        {
            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string query = "INSERT INTO Students (FirstName, LastName, Age) VALUES (@FirstName, @LastName, @Age)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@Age", age);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine("Student Inserted Successfully! Rows: " + rows);
            }
        }

        // ================= UPDATE ===================
        static void UpdateStudent()
        {
            Console.Write("Enter Student ID to Update: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter New Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Enter New Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string query = "UPDATE Students SET FirstName=@FirstName, LastName=@LastName, Age=@Age WHERE StudentID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@ID", id);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine("Student Updated Successfully! Rows: " + rows);
            }
        }

        // ================= VIEW ALL ===================
        static void ViewStudents()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string query = "SELECT StudentID, FirstName, LastName, Age FROM Students";
                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("=== STUDENTS LIST ===");

                while (reader.Read())
                {
                    Console.WriteLine(
                        reader["StudentID"] + " | " +
                        reader["FirstName"] + " " +
                        reader["LastName"] + " | Age: " +
                        reader["Age"]
                    );
                }

                reader.Close();
            }
        }

        // ================= DELETE ===================
        static void DeleteStudent()
        {
            Console.Write("Enter Student ID to Delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string query = "DELETE FROM Students WHERE StudentID=@ID";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine("Student Deleted Successfully! Rows: " + rows);
            }
        }
    }
}
