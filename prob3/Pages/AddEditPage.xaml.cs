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
using System.Xml.Linq;
using prob3.Conn;

namespace prob3.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        Service service;
        public AddEditPage(Service _service)
        {
            InitializeComponent();
            App.mainWindow.txbMainName.Text = "ДОБАВЛЕНИЕ/РЕДАКТИРОВАНИЕ";
            service = _service;
            this.DataContext = service;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dan = DB.ProdEntities.Service.FirstOrDefault(z => z.Title == txtName.Text && z.ID!=service.ID);
                if (dan != null)
                { MessageBox.Show("Измените название. Данное название уже есть в бд.", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                if(service.DurationInSeconds<0 ||  service.DurationInSeconds >100)
                {  MessageBox.Show("продолжительность не должна превышать 4 часов ", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error); return ; }

                if (service.ID == 0)
                {

                    DB.ProdEntities.Service.Add(service);
                }
                    DB.ProdEntities.SaveChanges();
                    MessageBox.Show("Сохранено", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new ToDoPage());
                
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ToDoPage());
        }
    }
}
