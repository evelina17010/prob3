using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using prob3.Conn;

namespace prob3.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
            cmbGender.ItemsSource = DB.ProdEntities.Gender.ToList();
            cmbGender.DisplayMemberPath = "Name";
            cmbGender.SelectedValuePath = "ID";
            cmbGender.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtPassword.Password != txtConfirm.Password)
                {
                    MessageBox.Show("Пароли не совпадают!");
                    return;
                }

                if (DB.ProdEntities.User.Any(u => u.Login == txtLogin.Text))
                {
                    MessageBox.Show("Логин занят!");
                    return;
                }

                User user = new User
                {
                    Login = txtLogin.Text,
                    Password = txtPassword.Password,
                    RoleID = 2
                };
                DB.ProdEntities.User.Add(user);
                DB.ProdEntities.SaveChanges();

                Client client = new Client
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Phone = txtPhone.Text,
                    RegistrationDate = DateTime.Now,
                    GenderID = (int)cmbGender.SelectedValue,
                    UserID = user.ID
                };
                DB.ProdEntities.Client.Add(client);
                DB.ProdEntities.SaveChanges();

                MessageBox.Show("Регистрация успешна!");
                NavigationService.Navigate(new Auth());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Auth());
        }
    }
}
