using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для ToDoPage.xaml
    /// </summary>
    public partial class ToDoPage : Page
    {
        public Service select;
        public ToDoPage()
        {
            InitializeComponent();
            App.mainWindow.txbMainName.Text = "СПИСОК";
            LstData.ItemsSource= DB.ProdEntities.Service.ToList();
            CmbVozr.SelectedIndex= 0;
            CmbDis.SelectedIndex = 0;
            if (App.user.RoleID == 1)
            {
                btnAdd.Visibility = Visibility.Visible;
                btnEdit.Visibility = Visibility.Visible;
                btnDel.Visibility = Visibility.Visible;
            }
            else if(App.user.RoleID == 2)
            {
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDel.Visibility = Visibility.Collapsed;
            }
            }

        private void txtSerch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filters();
        }

        private void CmbDis_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filters();
        }

        private void CmbVozr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filters();
        }
        public void Refresh()
        {
            LstData.ItemsSource = DB.ProdEntities.Service.ToList();
        }
        
        public void Filters()
        {
            try
            {
                var datas = DB.ProdEntities.Service.ToList();
                if (CmbVozr.SelectedIndex==1) datas=datas.OrderBy(z=>z.FullCostNumeric).ToList();
                else if (CmbVozr.SelectedIndex == 2) datas = datas.OrderByDescending(z => z.FullCostNumeric).ToList();


                if (CmbDis.SelectedIndex==1) datas = datas.Where(z=>z.Discount>=0 && z.Discount<=0.05).ToList();
                else if (CmbDis.SelectedIndex == 2) datas = datas.Where(z => z.Discount > 0.05 && z.Discount <= 0.15).ToList();
                else if (CmbDis.SelectedIndex == 3) datas = datas.Where(z => z.Discount > 0.15 && z.Discount <= 0.3).ToList();
                else if (CmbDis.SelectedIndex == 4) datas = datas.Where(z => z.Discount > 0.3 && z.Discount <= 0.7).ToList();
                else if (CmbDis.SelectedIndex == 5) datas = datas.Where(z => z.Discount > 0.7 && z.Discount <= 1).ToList();

                if(txtSerch.Text!="")
                {
                    string search = txtSerch.Text.ToLower();
                    datas=datas.Where(z=>z.Title.ToLower().Contains(search) || z.Description.ToLower().Contains(search)).ToList();
                }
                LstData.ItemsSource = datas;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var inf = LstData.SelectedItem as Service;
                if (inf != null)
                {
                    NavigationService.Navigate(new AddEditPage(inf));   
                }
                else MessageBox.Show("Выберите карточку для редактирования", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch(Exception ex) 
            { MessageBox.Show(ex.Message); }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPage(new Service()));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LstData.ItemsSource = DB.ProdEntities.Service.ToList();
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (select == null)
                {
                    MessageBox.Show("Выберите", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                        }
                    MessageBoxResult result=MessageBox.Show("Вы хотите удвлить эту запись?", "Уведомление", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (result == MessageBoxResult.Yes)
                {
                    DB.ProdEntities.Service.Remove(select);
                    DB.ProdEntities.SaveChanges();
                    MessageBox.Show("Запись удалена", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    Refresh();
                    select = null;
                }
            }
            catch(Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        private void LstData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
             select = LstData.SelectedItem as Service;
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Auth());
        }
    }
}
