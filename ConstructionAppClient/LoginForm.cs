using ConstructionApp.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConstructionAppClient
{
    public partial class LoginForm : Form
    {
        private readonly UserService userService;

        public LoginForm() : this(new UserService())
        {
        }

        public LoginForm(UserService client)
        {
            InitializeComponent();
            userService = client ?? throw new ArgumentNullException(nameof(client));
            
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            CreateAccount newAccount = new CreateAccount();
            newAccount.ShowDialog();
            
        }

        private async void btnSignIn_Click(object sender, EventArgs e)
        {

            try
            {
                User user = new User
                {
                    username = txtUsername.Text,
                    password = txtPass.Text,
                    
                };
                MessageBox.Show("Starting authentication...");

                bool success = await ApiSession.SignInAsync(user);

                MessageBox.Show("Authentication completed: " + success);

                if (success)
                {
                    int role = (int)user.role;
                    if (role == 0)
                    {
                        Contractor contractor = new UserService().GetContractor(user);
                        if (contractor == null)
                        {
                            MessageBox.Show("No contractor record is linked to this account.");
                            return;
                        }
                        ContractorDashboard contractordb = new ContractorDashboard(contractor, userService, user);
                        contractordb.Show();
                        this.Hide();
                        
                    }
                    else if (role == 1)
                    {
                        WorkerDashboard workerdb = new WorkerDashboard(user);
                        workerdb.Show();
                        this.Hide();
                    }
                    else
                    {
                        OwnerDashboard ownerdb = new OwnerDashboard(user);
                        ownerdb.Show();
                        this.Hide();


                    }

                    
                }
                else
                {
                    MessageBox.Show("Incorrect Username or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}


