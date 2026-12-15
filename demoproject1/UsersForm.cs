using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace demoproject1
{
    public partial class UsersForm : Form
    {
        string cs = Db.ConnectionString;

        DataGridView grid = new DataGridView();
        TextBox txtUser = new TextBox();
        TextBox txtPass = new TextBox();
        Button btnAdd = new Button();
        Button btnDelete = new Button();

        public UsersForm()
        {
            InitializeComponent();

            Text = "Users";
            ClientSize = new System.Drawing.Size(600, 400);
            StartPosition = FormStartPosition.CenterScreen;

            Label l1 = new Label();
            l1.Text = "Username";
            l1.Location = new System.Drawing.Point(15, 20);
            l1.AutoSize = true;

            txtUser.Location = new System.Drawing.Point(85, 17);
            txtUser.Width = 120;

            Label l2 = new Label();
            l2.Text = "Password";
            l2.Location = new System.Drawing.Point(220, 20);
            l2.AutoSize = true;

            txtPass.Location = new System.Drawing.Point(290, 17);
            txtPass.Width = 120;

            btnAdd.Text = "Add User";
            btnAdd.Location = new System.Drawing.Point(430, 15);
            btnAdd.Size = new System.Drawing.Size(100, 30);
            btnAdd.Click += btnAdd_Click;

            grid.Location = new System.Drawing.Point(15, 60);
            grid.Size = new System.Drawing.Size(570, 280);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnDelete.Text = "Delete Selected User";
            btnDelete.Location = new System.Drawing.Point(15, 355);
            btnDelete.Size = new System.Drawing.Size(160, 30);
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Click += btnDelete_Click;

            Controls.Add(l1);
            Controls.Add(txtUser);
            Controls.Add(l2);
            Controls.Add(txtPass);
            Controls.Add(btnAdd);
            Controls.Add(grid);
            Controls.Add(btnDelete);

            LoadUsers();
        }

        
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT id, username, password FROM users", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "" || txtPass.Text == "")
            {
                MessageBox.Show("Enter username and password");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO users (username, password) VALUES (@u, @p)", con);
                    cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPass.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                txtUser.Clear();
                txtPass.Clear();
                LoadUsers();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("This username already exists");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Select a user first");
                return;
            }

            int id = Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
            string name = grid.CurrentRow.Cells["username"].Value.ToString();

            if (name == "admin")
            {
                MessageBox.Show("You can't delete the admin user");
                return;
            }

            DialogResult result = MessageBox.Show("Delete user '" + name + "'?", "Confirm", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM users WHERE id=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}