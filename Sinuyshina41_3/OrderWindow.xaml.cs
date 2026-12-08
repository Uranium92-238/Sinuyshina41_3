using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.Entity;

namespace Sinuyshina41_3
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        List<OrderProduct> selectedOrderProducts = new List<OrderProduct>();
        List<Product> selectedProducts = new List<Product>();
        private int? _userId;
        private Order currentOrder = new Order();
        private OrderProduct currentOrderProduct = new OrderProduct();

        
        

        public OrderWindow(List<OrderProduct> selectedOrderProducts, List<Product> selectedProducts, string FIO, int? userId)
        {
            InitializeComponent();
            
            this.selectedOrderProducts = selectedOrderProducts;
            _userId = userId;

            
            ShoeListView.ItemsSource = this.selectedOrderProducts;

            var currentPickups = Sinuyshina41Entities.GetContext().PickupPoint.ToList();
            PickupCombo.ItemsSource = currentPickups;
            ClientTB.Text = FIO;

            
            if (selectedOrderProducts.Any())
            {
                TBOrderID.Text = selectedOrderProducts.First().OrderID.ToString();
            }
            else
            {
                TBOrderID.Text = "0"; // Или "Новый"
            }

            
            ShoeListView.ItemsSource = selectedOrderProducts;
            _userId = userId;
            //var currentPickups = Sinuyshina41Entities.GetContext().PickupPoint.ToList();
            PickupCombo.ItemsSource = currentPickups;
            ClientTB.Text = FIO;
            TBOrderID.Text = selectedOrderProducts.First().OrderID.ToString();

            ShoeListView.ItemsSource = selectedOrderProducts;
            foreach(Product p in selectedProducts)
            {
                
                foreach (OrderProduct q in selectedOrderProducts)
                {
                    if (p.ProductArticleNumber == q.ProductArticleNumber)
                        p.Count = q.quantity;
                }
            }

            this.selectedOrderProducts = selectedOrderProducts;
            this.selectedProducts = selectedProducts;
            OrderDP.Text = DateTime.Now.ToString();
            SetDeliveryDate();
            UpdateTotals();
        }
        private void SetDeliveryDate()
        {
            int days = 3;
            foreach (var p in selectedProducts)
            {
                if (p.ProductQuantityInStock <= 3)
                {
                    days = 6;
                    break;
                }
            }
            DeliveryDP.SelectedDate = DateTime.Now.AddDays(days);
        }
        private void UpdateTotals()
        {
            decimal totalSum = 0;
            decimal totalDiscount = 0;
            foreach (var op in selectedOrderProducts)
            {
                var product = selectedProducts.FirstOrDefault(p => p.ProductArticleNumber == op.ProductArticleNumber);

                if (product != null)
                {
                    decimal price = Convert.ToDecimal(product.ProductCost);
                    decimal discountPercent = Convert.ToDecimal(product.ProductDiscountAmount);
                    decimal finalPrice = price * (100 - discountPercent) / 100;
                    totalSum += finalPrice * op.quantity;
                    totalDiscount += (price - finalPrice) * op.quantity;
                }
                totalSumTB.Text = $"Итого: {totalSum:0} руб";
                if (totalDiscount > 0)
                {
                    totalDiscountTB.Text = $"Скидка: {totalDiscount:0} руб";
                }
                else
                    totalDiscountTB.Text = "";
            }
        }

        private void ShoeListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)///////////
        {

        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (selectedOrderProducts == null || selectedOrderProducts.Count == 0)
                {
                    MessageBox.Show("В корзине пусто. Нельзя сохранить пустой заказ.", "Ошибка");
                    return; 
                }
                var db = Sinuyshina41Entities.GetContext(); 

                var allOrders = db.Order.ToList();
                int maxCode = 0;
                if (allOrders.Count > 0)
                {
                    maxCode = allOrders.Max(o => o.OrderCodePoluch);
                }

                currentOrder.OrderZakDate = DateTime.Now;
                currentOrder.OrderDeliveryDate = DeliveryDP.SelectedDate ?? DateTime.Now;
                if (PickupCombo.SelectedItem is PickupPoint selectedPoint)
                {
                    currentOrder.IDPickupPoint = selectedPoint.IDPickupPoint;
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите пункт выдачи", "Внимание");
                    
                    return; 
                }
                if(_userId > 0)
                {
                    currentOrder.UserId = _userId;
                }
                else
                {
                    currentOrder.UserId = null;
                }

                    currentOrder.OrderStatus = "Новый";
                currentOrder.OrderCodePoluch = maxCode + 1;
                currentOrder.UserId = _userId;

                db.Order.Add(currentOrder);
                db.SaveChanges(); 

                // добав товары
                foreach (var op in selectedOrderProducts)
                {
                    op.OrderID = currentOrder.OrderId; 

                    
                    db.OrderProduct.Add(op);
                }

                db.SaveChanges(); 
                selectedOrderProducts.Clear();   
                selectedProducts.Clear();        
                ShoeListView.ItemsSource = null; 
                ShoeListView.Items.Refresh();    
                MessageBox.Show("Заказ сохранен");
                this.DialogResult = true;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
           
        }

        

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            var op = (sender as Button).DataContext as OrderProduct;

            if (op != null)
            {
                if (op.quantity > 1)
                {
                    op.quantity--; 
                }
                else
                {
                    
                    selectedOrderProducts.Remove(op);
                }

                UpdateTotals();
                ShoeListView.Items.Refresh();
            }
           
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            var op = (sender as Button).DataContext as OrderProduct;

            if (op != null)
            {
                if (op.quantity >= op.Product.ProductQuantityInStock)
                {
                    MessageBox.Show("На складе больше нет этого товара");
                    return;
                }
                op.quantity++;

                UpdateTotals();
                ShoeListView.Items.Refresh();
            }
           
        }

        private void PickupCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
