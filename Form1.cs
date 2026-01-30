using System.Net.Http.Json;

namespace crudy
{
    public record User(int id, string name, string email, string plan);
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public List<User> users = new List<User>();

        private void UpdateData()
        {
            dataGridView1.DataSource = null;
            listBox1.Items.Clear();


            using var http = new HttpClient();
            users = http.GetFromJsonAsync<List<User>>("https://retoolapi.dev/4R8CqY/users").Result;

            dataGridView1.DataSource = users;

            listBox1.Items.AddRange(users.Select(u => u.name).ToArray());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateData();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var SelectedUser = users.Where(u => u.name == listBox1.SelectedItem?.ToString()).FirstOrDefault();

            if (SelectedUser != null)
            {
                textBox1.Text = SelectedUser.id.ToString();
                textBox2.Text = SelectedUser.name;
                textBox3.Text = SelectedUser.email;
                textBox4.Text = SelectedUser.plan;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var NewUser = new User(
                id: int.Parse(textBox1.Text),
                name: textBox2.Text,
                email: textBox3.Text,
                plan: textBox4.Text
            );

            users.Add(NewUser);

            // upload to api, later

            using var http = new HttpClient();
            var response = http.PostAsJsonAsync("https://retoolapi.dev/4R8CqY/users", NewUser).Result;

            UpdateData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var UserToDelete = users.Where(u => u.name == listBox1.SelectedItem?.ToString()).FirstOrDefault();
            if (UserToDelete != null)
            {
                users.Remove(UserToDelete);
                // delete from api, later

                using var http = new HttpClient();
                var response = http.DeleteAsync($"https://retoolapi.dev/4R8CqY/users/{UserToDelete.id}").Result;

                UpdateData();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var UserToUpdate = users.Where(u => u.name == listBox1.SelectedItem?.ToString()).FirstOrDefault();
            if (UserToUpdate != null)
            {
                users.Remove(UserToUpdate);
                var UpdatedUser = new User(
                    id: int.Parse(textBox1.Text),
                    name: textBox2.Text,
                    email: textBox3.Text,
                    plan: textBox4.Text
                );
                users.Add(UpdatedUser);
                // update to api, later

                using var http = new HttpClient();
                var response = http.PutAsJsonAsync($"https://retoolapi.dev/4R8CqY/users/{UpdatedUser.id}", UpdatedUser).Result;
                UpdateData();
            }
        }
    }
}
