using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.PerformanceData;

namespace project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=empdemo;Integrated Security=True");
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Text = "select department";
            LoadData();
            FindCount();

        }

        private void FindCount()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select count(*) from emp", con);
            label2.Text = "No of Employee : " + cmd.ExecuteScalar();
            con.Close();
          
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            int age = int.Parse(textBox2.Text);

            string gender = "";
            if (Male.Checked) gender = "Male";
            else if (Female.Checked) gender = "Female";

            string department = comboBox1.Text;
            double salary = double.Parse(textBox3.Text);

            con.Open();
            SqlCommand cmd = new SqlCommand("insert into emp(name,age,gender,department,salary) values(@n,@a,@g,@d,@s)", con);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@a", age);
            cmd.Parameters.AddWithValue("@g", gender);
            cmd.Parameters.AddWithValue("@d", department);
            cmd.Parameters.AddWithValue("@s", salary);

            int r = cmd.ExecuteNonQuery();

            MessageBox.Show(r != 0 ? "saved" : "failed");
            con.Close();

            LoadData();
            FindCount();

        }

        private void LoadData()
        {
            
            SqlDataAdapter sda = new SqlDataAdapter("select *from emp", con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
            
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            comboBox1.Text = "select department";
            Male.Checked = false;
            Female.Checked = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {
         
        }
       
            

        private void btn5_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox4.Text);
            con.Open();
            SqlCommand cmd = new SqlCommand("select *from emp where id=@i", con);
            cmd.Parameters.AddWithValue("@i", id);
            SqlDataReader sdr = cmd.ExecuteReader();
            int k = 0;
            while (sdr.Read())
            {
                textBox1.Text = sdr["name"].ToString();
                textBox2.Text = sdr["age"].ToString();
                string g = sdr["gender"].ToString();

                if (g == "Male") Male.Checked = true;
                else if (g == "Female") Female.Checked = true;


                comboBox1.Text = sdr["department"].ToString();
                textBox3.Text = sdr["salary"].ToString();
                k++;
            }
            textBox1.ReadOnly = true;
            btn1.Enabled = false;
            Male.Enabled = false;
            Female.Enabled = false;
            if (k == 0) MessageBox.Show("ID Not Found");
            con.Close();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox4.Text);
            int age = int.Parse(textBox2.Text);
            string department = comboBox1.Text;
            double salary = double.Parse(textBox3.Text);

            con.Open();
            SqlCommand cmd = new SqlCommand("update emp set age=@a,department=@d,salary=@s where id=@i", con);
            cmd.Parameters.AddWithValue("@i", id);
            cmd.Parameters.AddWithValue("@a", age);
            cmd.Parameters.AddWithValue("@d", department);
            cmd.Parameters.AddWithValue("@s", salary);

            int r = cmd.ExecuteNonQuery();

            MessageBox.Show(r != 0 ? "modified" : "failed");
            LoadData();
            con.Close();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox4.Text);
            con.Open();
            SqlCommand cmd = new SqlCommand("delete from emp where id=@i", con);
            cmd.Parameters.AddWithValue("@i", id);

            int r = cmd.ExecuteNonQuery();

            MessageBox.Show(r != 0 ? "deleted" : "failed");

            con.Close();

            LoadData();
            FindCount();
        }
    }
}
