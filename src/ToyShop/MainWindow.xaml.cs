using System.Windows;
using ShopApp.Services;
using ShopApp.Views;

namespace ShopApp;

public partial class MainWindow : Window
{
    private ProductListPage? _productsPage;
    private OrdersPage? _ordersPage;

    public ProductListPage? CurrentProductListPage => _productsPage;
    public OrdersPage? CurrentOrdersPage => _ordersPage;

    public MainWindow()
    {
        InitializeComponent();
        CompanyText.Text = Branding.Company;
        DomainText.Text = Branding.Domain;
        UserNameText.Text = Session.DisplayName;
        UserRoleText.Text = Session.RoleName;
        OrdersButton.Visibility = Session.CanViewOrders ? Visibility.Visible : Visibility.Collapsed;
        StatusText.Text = "База данных: " + Branding.DatabaseName + "   |   Пользователь: " +
                          Session.DisplayName + "   |   Роль: " + Session.RoleName;
        NavigateProducts();
    }

    public void NavigateProducts()
    {
        _productsPage ??= new ProductListPage();
        PageHost.Content = _productsPage;
        _productsPage.Reload();
        ProductsButton.Tag = "Active";
        OrdersButton.Tag = null;
        Title = "Товары — " + Branding.ShortName;
    }

    public void NavigateOrders()
    {
        if (!Session.CanViewOrders)
        {
            return;
        }

        _ordersPage ??= new OrdersPage();
        PageHost.Content = _ordersPage;
        _ordersPage.Reload();
        ProductsButton.Tag = null;
        OrdersButton.Tag = "Active";
        Title = "Заказы — " + Branding.ShortName;
    }

    private void ProductsButton_Click(object sender, RoutedEventArgs e) => NavigateProducts();

    private void OrdersButton_Click(object sender, RoutedEventArgs e) => NavigateOrders();

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        if (!DialogService.Confirm("Выйти из учётной записи и вернуться на экран авторизации?", "Выход"))
        {
            return;
        }

        Session.CurrentUser = null;
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }
}
