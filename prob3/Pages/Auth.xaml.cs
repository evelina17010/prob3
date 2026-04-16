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
    /// Логика взаимодействия для Auth.xaml
    /// </summary>
    public partial class Auth : Page
    {
        public Auth()
        {
            InitializeComponent();
            App.mainWindow.txbMainName.Text = "АВТОРИЗАЦИЯ";
        }

        private void btnCome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(!string.IsNullOrEmpty(txtLogin.Text) && !string.IsNullOrEmpty(txtPassword.Password))
                {
                    App.user= DB.ProdEntities.User.FirstOrDefault(z=>z.Login==txtLogin.Text && z.Password== txtPassword.Password);
                    if(App.user != null )
                    {
                        NavigationService.Navigate(new ToDoPage());
                    }
                    else MessageBox.Show("Пользователь не найден","Уведомление",MessageBoxButton.OK,MessageBoxImage.Error);
                }
                else MessageBox.Show("Заполните все поля", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch(Exception ex) {MessageBox.Show(ex.Message); }
        }

        private void btnReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
