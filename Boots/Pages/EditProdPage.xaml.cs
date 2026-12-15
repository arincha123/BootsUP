using Microsoft.Win32;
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
    /// Логика взаимодействия для EditProdPage.xaml
    /// </summary>
    public partial class EditProdPage : Page
    {
        public Product CurProd {  get; set; }
        private bool isNew;
        private List<String> productCategories;
        private List<String> productSuppliers;
        private List<String> productManufs;
        private string _selectedImagePath = null;

        public EditProdPage(Product prod)
        {
            if (prod == null)
            {
                isNew = true;
                CurProd = new Product();
            }
            else
            {
                isNew = false;
                CurProd = prod;
            }
            InitializeComponent();
            DataContext = this;
            Loaded += (s, e) => Page_Loaded(s, e);

            LoadFormData();
        }


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (isNew)
            {
                Path.Text = null;
                ProdName.Text = null;
                ProdCat = null;
                ProdDesc.Text = null;
                ProdManuf = null;
                ProdSup = null;
                ProdPrice.Text = null;
                ProdUnit.Text = null;
                ProdQuant.Text = null;
                ProdDis.Text = null;
                SaveBtn.Content = "Добавить товар";
                IDTEXT.Visibility = Visibility.Collapsed;


            }
            else
            {
                ProdID.Text = CurProd.Id.ToString();
                ProdID.Visibility = Visibility.Visible;
                ProdID.IsEnabled = true;
                Path.Text = CurProd.PhotoPath;
                ProdName.Text = CurProd.Name;
                ProdCat.SelectedItem = ProdCat.Items.Cast<String>().FirstOrDefault(pc => CurProd.ProductCategory.Name == pc);
                ProdDesc.Text = CurProd.Description;
                ProdManuf.SelectedItem = ProdManuf.Items.Cast<String>().FirstOrDefault(pm => pm == CurProd.Manufactures.Name);


                ProdSup.SelectedItem = ProdSup.Items.Cast<String>().FirstOrDefault(pc => pc == CurProd.Suppliers.Name);
                ProdPrice.Text = CurProd.Price.ToString();
                ProdUnit.Text = CurProd.UnitMeasurement.ToString();
                ProdQuant.Text = CurProd.QuantityStocke.ToString();
                ProdDis.Text = CurProd.Discount.ToString();
                SaveBtn.Content = "Сохранить";
            }
        }

        private void LoadFormData()
        {
            productCategories = Core.context.ProductCategory.Select(x => x.Name).ToList();
            ProdCat.ItemsSource = productCategories;

            productManufs = Core.context.Manufactures.Select(x => x.Name).ToList();
            ProdManuf.ItemsSource = productManufs;

            productSuppliers = Core.context.Suppliers.Select(x => x.Name).ToList();
            ProdSup.ItemsSource = productSuppliers;
        }

        private void AddPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Картинки (*.png;*.jpg)|*.png;*.jpg";

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                Path.Text = System.IO.Path.GetFileName(_selectedImagePath);
            }
        }


        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            bool isInOrder = Core.context.OrderProduct.Any(p => p.ProductId == CurProd.Id);

            if (isInOrder)
            {
                MessageHelper.ShowError("Этот товар присутствует в заказе, удалить его нельзя.");
                return;
            }

            var res = MessageBox.Show("Вы уверены, что хотите удалить товар", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                CurProd.isFrozen = true;
                Core.context.SaveChanges();
                NavigationService.Navigate(new CatalogPage());
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(ProdName.Text))
            {
                MessageHelper.ShowWarning("Введите наименование товара.");
                ProdName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(ProdDesc.Text))
            {
                MessageHelper.ShowWarning("Введите описание товара.");
                ProdDesc.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(ProdUnit.Text))
            {
                MessageHelper.ShowWarning("Введите единицу измерения.");
                ProdUnit.Focus();
                return false;
            }

            if (ProdCat.SelectedItem == null)
            {
                MessageHelper.ShowWarning("Выберите категорию товара.");
                return false;
            }

            if (ProdManuf.SelectedItem == null)
            {
                MessageHelper.ShowWarning("Выберите производителя.");
                return false;
            }

            if (ProdSup.SelectedItem == null)
            {
                MessageHelper.ShowWarning("Выберите поставщика.");
                return false;
            }

            if (!decimal.TryParse(ProdPrice.Text, out decimal price) || price < 0)
            {
                MessageHelper.ShowWarning("Введите корректную цену (не может быть отрицательной).");
                ProdPrice.Focus();
                return false;
            }

            if (!int.TryParse(ProdQuant.Text, out int quantity) || quantity < 0)
            {
                MessageHelper.ShowWarning("Введите корректное количество на складе (не может быть отрицательным).");
                ProdQuant.Focus();
                return false;
            }

            if (!int.TryParse(ProdDis.Text, out int discount) || discount < 0)
            {
                MessageHelper.ShowWarning("Введите корректную скидку (не может быть отрицательной).");
                ProdDis.Focus();
                return false;
            }

            return true;
        }
        private void SaveImg()
        {
            string targetDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            if (!System.IO.Directory.Exists(targetDir))
                System.IO.Directory.CreateDirectory(targetDir);

            if (!string.IsNullOrWhiteSpace(CurProd.PhotoPath) && CurProd.PhotoPath != "picture.png")
            {
                string oldPath = System.IO.Path.Combine(targetDir, CurProd.PhotoPath);
                if (System.IO.File.Exists(oldPath))
                {
                    try
                    {
                        System.IO.File.Delete(oldPath);
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            string fileName = System.IO.Path.GetFileName(_selectedImagePath);
            string destPath = System.IO.Path.Combine(targetDir, fileName);

            System.IO.File.Copy(_selectedImagePath, destPath, true);

            CurProd.PhotoPath = fileName;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateFields())
                {
                    return;
                }
                if (_selectedImagePath != null)
                {
                    var bmp = new System.Windows.Media.Imaging.BitmapImage(new Uri(_selectedImagePath));
                    if (bmp.PixelWidth > 300 || bmp.PixelHeight > 200)
                    {
                        MessageHelper.ShowWarning("Размер фото не должен превышать 300x200 пикселей!");
                        return;
                    }

                    SaveImg();
                }



                CurProd.Name = ProdName.Text;
                CurProd.ProductCategory.Id = Core.context.ProductCategory.FirstOrDefault(pc => pc.Name == ProdCat.SelectedItem.ToString()).Id;
                CurProd.Description = ProdDesc.Text;
                CurProd.ManufactureId = Core.context.Manufactures.FirstOrDefault(pm => pm.Name == ProdManuf.SelectedItem.ToString()).Id;
                CurProd.SuplierId = Core.context.Suppliers.FirstOrDefault(pc => pc.Name == ProdSup.SelectedItem.ToString()).Id;
                CurProd.Price = Decimal.Parse(ProdPrice.Text);
                CurProd.UnitMeasurement = ProdUnit.Text;
                CurProd.QuantityStocke = int.Parse(ProdQuant.Text);
                CurProd.Discount = int.Parse(ProdDis.Text);

                if (isNew)
                {
                    Core.context.Product.Add(CurProd);
                }

                Core.context.SaveChanges();
                MessageHelper.ShowInfo("Все изменения сохранены");
                NavigationService.Navigate(new CatalogPage());

            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }


        }

        private void VolBtn_Click(object sender, RoutedEventArgs e)
        {
            int x = CountLibrary.CalculationClass.VolumeCalculation(
                CurProd.CategoryId,
                CurProd.SuplierId,
                CurProd.QuantityStocke,
                (float)CurProd.Price,
                CurProd.Discount
            );
            
            MessageHelper.ShowInfo($"Ваш рассчитанный объём продукта: {x}");
        }
    }
}
