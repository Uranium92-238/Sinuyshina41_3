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
using System.Data.Entity;//

namespace Sinuyshina41_3
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private User _currentUser;//
        public List<OrderProduct> selectedOrderProducts = new List<OrderProduct>();
        public List<Product> selectedProducts = new List<Product>();
        private int? UserId = null;
        public ProductPage(User user)
        {
            InitializeComponent();

            _currentUser = user;
            if(_currentUser!=null)
            {
                FIOTB.Text = user.UserSurname + " " + user.UserName + " " + user.UserPatronymic;
                switch (user.IDRole)
                {
                    case 1:
                        RoleTB.Text = "Клиент"; break;
                    case 2:
                        RoleTB.Text = "Менеджер"; break;
                    case 3:
                        RoleTB.Text = "Администратор"; break;
                }
            }
            else
            {
                //X.Visibility = Visibility.Collapsed;
                FIOTB.Text = "Гость";
                //Y.Visibility = Visibility.Collapsed;
                RoleTB.Text = "Гость";
            }




                var currentProduct = Sinuyshina41Entities.GetContext().Product.ToList();//Include(s => s.Manufacturer)

            ProductListView.ItemsSource = currentProduct;

            ComboType.SelectedIndex = 0;
            TBAllRecords.Text = $" из {currentProduct.Count}";

            UpdateProduct();
        }

        private void UpdateProduct()
        {
            var currentProduct = Sinuyshina41Entities.GetContext().Product.ToList();

            if(ComboType.SelectedIndex==0)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount==null||p.ProductDiscountAmount >= 0 && p.ProductDiscountAmount <= 100)).ToList();

            }
            if(ComboType.SelectedIndex==1)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount == null || p.ProductDiscountAmount >= 0 && p.ProductDiscountAmount < 10)).ToList();
            }
            if (ComboType.SelectedIndex == 2)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount >= 10 && p.ProductDiscountAmount < 15)).ToList();
            }
            if (ComboType.SelectedIndex == 3)
            {
                currentProduct = currentProduct.Where(p => (p.ProductDiscountAmount >= 15 && p.ProductDiscountAmount <= 100)).ToList();
            }

            currentProduct = currentProduct.Where(p => p.ProductName.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();
            
            if(RButtonDown.IsChecked.Value)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.ProductCost).ToList();

            }
            if(RButtonUp.IsChecked.Value)
            {
                currentProduct = currentProduct.OrderBy(p => p.ProductCost).ToList();
            }
            ProductListView.ItemsSource = currentProduct;
            
        }

        

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProduct();
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProduct();
        }

        

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProduct();
        }

        private void RbuttonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProduct();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListView.SelectedIndex >= 0)
            {
                var prod = ProductListView.SelectedItem as Product;
                selectedProducts.Add(prod);
                int maxId = 0;
                var allOrders = Sinuyshina41Entities.GetContext().Order.ToList();
                if (allOrders.Count > 0)
                {
                    maxId = allOrders.Max(o => o.OrderId);
                }
                int newOrderID = maxId + 1;
                var newOrderProd = new OrderProduct();
                newOrderProd.OrderID = newOrderID;
                newOrderProd.ProductArticleNumber = prod.ProductArticleNumber;
                newOrderProd.quantity = 1;
                newOrderProd.Product = prod;
                var selOp = selectedOrderProducts.Where(p => p.ProductArticleNumber == prod.ProductArticleNumber).ToList();
                if (selOp.Count() == 0)
                {
                    selectedOrderProducts.Add(newOrderProd);
                }
                else
                {
                    foreach (OrderProduct p in selectedOrderProducts)
                    {
                        if (p.ProductArticleNumber == prod.ProductArticleNumber)
                            p.quantity++;
                    }
                }
                OrderBtn.Visibility = Visibility.Visible;
                ProductListView.SelectedIndex = -1;
            }
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {

            // Проверка на пустую корзину
            if (selectedOrderProducts == null || selectedOrderProducts.Count == 0)
            {
                OrderBtn.Visibility = Visibility.Collapsed;
                return;
            }

            selectedProducts = selectedProducts.Distinct().ToList();
            string clientFIO = FIOTB.Text;

            // Берем ID пользователя. Если это гость (null), то передастся null
            int? userId = _currentUser?.UserID;

            // Создаем окно и ПЕРЕДАЕМ ПРАВИЛЬНЫЙ userId
            OrderWindow orderWindow = new OrderWindow(selectedOrderProducts, selectedProducts, clientFIO, userId);

            // Открываем окно
            bool? result = orderWindow.ShowDialog();

            // Если заказ успешно сохранен
            if (result == true)
            {
                selectedOrderProducts.Clear();
                selectedProducts.Clear();
                OrderBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                // Если корзина пуста после закрытия, скрываем кнопку
                if (selectedOrderProducts.Count == 0)
                {
                    OrderBtn.Visibility = Visibility.Collapsed;
                }
            }

            //if (selectedOrderProducts == null || selectedOrderProducts.Count == 0)
            //{
            //    OrderBtn.Visibility = Visibility.Collapsed;
            //    return;
            //}

            //selectedProducts = selectedProducts.Distinct().ToList();
            //string clientFIO = FIOTB.Text;
            //int userId = _currentUser != null ? _currentUser.UserID : 0;
            //OrderWindow orderWindow = new OrderWindow(selectedOrderProducts, selectedProducts, clientFIO, UserId);




            //bool? result = orderWindow.ShowDialog();


            //if (result == true)
            //{

            //    selectedOrderProducts.Clear();
            //    selectedProducts.Clear();


            //    OrderBtn.Visibility = Visibility.Collapsed;
            //}
            //else
            //{

            //    if (selectedOrderProducts.Count == 0)
            //    {
            //        OrderBtn.Visibility = Visibility.Collapsed;
            //    }
            //}

        }
    }

}
