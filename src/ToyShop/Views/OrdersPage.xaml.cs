using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ShopApp.Data;
using ShopApp.Models;
using ShopApp.Services;

namespace ShopApp.Views;

public partial class OrdersPage : UserControl
{
    public OrdersPage()
    {
        InitializeComponent();
        AdminButtonsPanel.Visibility = Session.CanEditOrders ? Visibility.Visible : Visibility.Collapsed;
        AccessText.Text = Session.CanEditOrders
            ? "Администратор: добавление, редактирование и удаление"
            : "Менеджер: просмотр заказов";
        HintTextBlock.Text = Session.CanEditOrders
            ? "Двойной щелчок по строке открывает форму редактирования заказа"
            : "Доступен только просмотр заказов";
    }

    public void Reload()
    {
        try
        {
            var orders = OrderRepository.GetAll();
            OrdersGrid.ItemsSource = orders;
            CountTextBlock.Text = "Всего заказов: " + orders.Count;
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось загрузить список заказов.\n\n" +
                "Проверьте подключение к базе данных " + Branding.DatabaseName + ".\n\n" +
                "Техническая информация: " + ex.Message,
                "Ошибка загрузки заказов");
        }
    }

    private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (EditButton is not null && DeleteButton is not null)
        {
            var enabled = OrdersGrid.SelectedItem is Order;
            EditButton.IsEnabled = enabled;
            DeleteButton.IsEnabled = enabled;
        }
    }

    private void OrdersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Session.CanEditOrders && OrdersGrid.SelectedItem is Order order)
        {
            OpenEditor(order);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e) => OpenEditor(null);

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is Order order)
        {
            OpenEditor(order);
        }
        else
        {
            DialogService.ShowWarning("Выберите заказ в списке, затем нажмите «Редактировать».",
                "Заказ не выбран");
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not Order order)
        {
            DialogService.ShowWarning("Выберите заказ в списке, затем нажмите «Удалить».",
                "Заказ не выбран");
            return;
        }

        if (!DialogService.Confirm(
                "Удалить заказ №" + order.OrderNumber + "?\n\n" +
                "Вместе с заказом будут удалены все его позиции. Действие нельзя отменить.",
                "Подтверждение удаления заказа"))
        {
            return;
        }

        try
        {
            OrderRepository.Delete(order.OrderID);
            Reload();
            DialogService.ShowInfo("Заказ №" + order.OrderNumber + " удалён.", "Заказ удалён");
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось удалить заказ.\n\n" + ex.Message,
                "Ошибка удаления заказа");
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e) => Reload();

    private void OpenEditor(Order? order)
    {
        if (Application.Current.Windows.OfType<OrderEditWindow>().Any(window => window.IsVisible))
        {
            DialogService.ShowInfo("Окно редактирования заказа уже открыто. Закройте его перед открытием следующего.",
                "Редактирование уже выполняется");
            return;
        }

        try
        {
            var window = new OrderEditWindow(order)
            {
                Owner = Window.GetWindow(this)
            };
            if (window.ShowDialog() == true)
            {
                Reload();
            }
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось открыть форму заказа.\n\n" + ex.Message,
                "Ошибка открытия формы заказа");
        }
    }
}
