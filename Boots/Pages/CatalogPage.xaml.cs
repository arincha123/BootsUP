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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public List<Product> products;
        public List<String> suppliers;
        public List<String> sort;
        public List<Product> SearchedList;
        public CatalogPage()
        {
            InitializeComponent();
            PageLoad();
        }

        private void PageLoad()
        {
            products = Core.context.Product.ToList();
            products = Core.context.Product.Where(p => p.isFrozen == false).ToList();
            ProdList.ItemsSource = products;

            suppliers = Core.context.Suppliers.Select(x => x.Name).ToList();
            suppliers.Insert(0, "Все поставщики");
            FiltrBox.ItemsSource = suppliers;

            sort = new List<String>()
            {
                "Без сортировки",
                "По возрастанию",
                "По убыванию",
                "По количеству на складе"
            };
            SortBox.ItemsSource = sort;

            FiltrBox.SelectedIndex = 0;
            SortBox.SelectedIndex = 0;

            if (UserData.curUser != null && (UserData.curUser.RoleId == 1 || UserData.curUser.RoleId == 2))
            {
                SearchPanel.Visibility = Visibility.Visible;
            }
            if (UserData.curUser != null && UserData.curUser.RoleId == 1)
            {
                AddProd.Visibility = Visibility.Visible;
                OrderBtn.Visibility = Visibility.Visible;
            }

            RefreshList();
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {

            UserData.curUser = null;
            NavigationService.Navigate(new AuthPage());
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            GlobalSearch();
        }

        private void FiltrBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GlobalSearch();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GlobalSearch();
        }

        public void GlobalSearch()
        {
            var SearchedText = SearchBox.Text;
            SearchedList = products;

            if (!string.IsNullOrEmpty(SearchedText))
            {
                SearchedList = SearchedList.Where(l => l.Name.ToLower().Contains(SearchedText.ToLower())
                                                    || l.ProductCategory.Name.ToLower().Contains(SearchedText.ToLower())
                                                    || l.Description.ToLower().Contains(SearchedText.ToLower())
                                                    || l.Manufactures.Name.ToLower().Contains(SearchedText.ToLower())
                                                    || l.Suppliers.Name.ToLower().Contains(SearchedText.ToLower())
                                                    ).ToList();
            }

            if (SortBox.SelectedItem is string SortType && SortType != "Без сортировки")
            {
                switch (SortType)
                {
                    case "По возрастанию":
                        SearchedList = SearchedList.OrderBy(l => l.QuantityStocke).ToList();
                        break;
                    case "По убыванию":
                        SearchedList = SearchedList.OrderByDescending(l => l.QuantityStocke).ToList();
                        break;
                    case "По количеству на складе":
                        SearchedList = SearchedList.OrderBy(l => l.QuantityStocke).ToList();
                        break;

                }
            }

            if (FiltrBox.SelectedItem is string FiltrType && FiltrType != "Все поставщики")
            {
                SearchedList = SearchedList.Where(s => s.Suppliers.Name.ToLower() == FiltrType.ToLower()).ToList();
            }


            ProdList.ItemsSource = SearchedList;

        }

        private void ProdList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (UserData.curUser != null && UserData.curUser.RoleId == 1)
            {
                ListBox listBox = sender as ListBox;
                Product prod = listBox.SelectedItem as Product;

                if (prod != null) 
                {
                    NavigationService.Navigate(new EditProdPage(prod));
                }

            }
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void AddProd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditProdPage(null));
        }

        private void RefreshList()
        {
            ProdList.Items.Refresh();
        }
    }
}