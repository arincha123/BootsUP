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

namespace Boots.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private Order curOrder { get; set; }
        private bool isNew;
        private List<String> ordStats;
        private List<String> ordPoints;
        public EditOrderPage(Order order)
        {
            if (order == null)
            {
                isNew = true;
                curOrder = new Order();
            }
            else
            {
                isNew = false;
                curOrder = order;
            }

            InitializeComponent();
            DataContext = this;

            LoadOrder();
        }

        private void LoadOrder()
        {
            ordStats = Core.context.OrderStatus.Select(os => os.StatusName).ToList();
            OrdStat.ItemsSource = ordStats;

            ordPoints = Core.context.PickupPoint.Select(op => op.Name).ToList();
            OrdAdres.ItemsSource = ordPoints;


            if (isNew)
            {
                OrdName.Text = null;
                OrdAdres.SelectedItem = null;
                OrdStat.SelectedIndex = 0;
                OrderDate.SelectedDate = DateTime.Now;
                DeliveryDate.SelectedDate = null;

                SaveBtn.Content = "Добавить заказ";
            }
            else
            {


                OrdName.Text = curOrder.NewArticle;
                OrdStat.SelectedItem = OrdStat.Items.Cast<String>().FirstOrDefault(os => os == curOrder.OrderStatus.StatusName);
                OrdAdres.SelectedItem = OrdAdres.Items.Cast<String>().FirstOrDefault(oa => oa == curOrder.PickupPoint.Name);
                OrderDate.SelectedDate = curOrder.DateOrder;
                DeliveryDate.SelectedDate = curOrder.DateDelivery;

                SaveBtn.Content = "Сохранить";
            }
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var res = MessageBox.Show("Вы уверены, что хотите удалить заказ", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                curOrder.isFrozen = true;
                Core.context.SaveChanges();
                NavigationService.Navigate(new OrderPage());

            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OrderDate.SelectedDate == null)
            {
                MessageHelper.ShowWarning("Пожалуйста, выберите дату заказа");
                return;
            }

            if (DeliveryDate.SelectedDate == null)
            {
                MessageHelper.ShowWarning("Пожалуйста, выберите дату выдачи");
                return;
            }

            if (DeliveryDate.SelectedDate < OrderDate.SelectedDate)
            {
                MessageHelper.ShowWarning("Дата выдачи не может быть раньше даты заказа");
                return;
            }
            try
            {
                curOrder.Article = OrdName.Text;
                curOrder.DateOrder = OrderDate.SelectedDate.Value;
                curOrder.DateDelivery = DeliveryDate.SelectedDate.Value;

                string selectedStatus = OrdStat.SelectedItem?.ToString();
                string selectedAddress = OrdAdres.SelectedItem?.ToString();

                if (selectedStatus != null)
                {
                    curOrder.OrderStatusId = Core.context.OrderStatus.FirstOrDefault(x => x.StatusName == selectedStatus)?.Id ?? 0;
                }

                if (selectedAddress != null)
                {
                    curOrder.PickupPointId = Core.context.PickupPoint.FirstOrDefault(x => x.Name == selectedAddress)?.Id ?? 0;
                }

                if (isNew)
                {
                    Core.context.Order.Add(curOrder);
                }

                Core.context.SaveChanges();

                MessageHelper.ShowInfo("Все изменения сохранены");
                NavigationService.Navigate(new OrderPage());
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Window w = Window.GetWindow(this);
            if (isNew)
            {
                w.Title = "Добавление товараж";
            }
        }
    }
}
