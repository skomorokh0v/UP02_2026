using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using ShopApp.Data;
using ShopApp.Models;
using ShopApp.Services;

namespace ShopApp.Views;

public partial class OrderEditWindow : Window
{
    private readonly Order? _order;
    private readonly ObservableCollection<OrderItem> _items = new();
    private List<Product> _products = new();
    private List<User> _users = new();

    public OrderEditWindow(Order? order)
    {
        InitializeComponent();
        _order = order;
        ItemsGrid.ItemsSource = _items;

        try
        {
            LoadLookups();
            if (order is null)
            {
                ConfigureForAdd();
            }
            else
            {
                ConfigureForEdit(order);
            }
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось загрузить данные для формы заказа.\n\n" + ex.Message,
                "Ошибка загрузки формы");
            Close();
        }
    }

    private void LoadLookups()
    {
        StatusBox.ItemsSource = LookupRepository.GetStatuses();
        PickupBox.ItemsSource = LookupRepository.GetPickupPoints();
        _users = UserRepository.GetAll();
        CustomerBox.ItemsSource = _users;
        _products = ProductRepository.GetAll();
        ProductBox.ItemsSource = _products;
    }

    private void ConfigureForAdd()
    {
        Title = "Добавление заказа — " + Branding.ShortName;
        FormTitleText.Text = "Добавление заказа";
        NumberBox.Text = OrderRepository.GetNextNumber().ToString();
        StatusBox.SelectedIndex = 0;
        PickupBox.SelectedIndex = 0;
        CustomerBox.SelectedIndex = Math.Max(0, _users.FindIndex(u => u.RoleName == "Авторизированный клиент"));
        OrderDatePicker.SelectedDate = DateTime.Today;
        DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(5);
        ReceiveCodeBox.Text = Random.Shared.Next(100, 1000).ToString();
        ProductBox.SelectedIndex = 0;
    }

    private void ConfigureForEdit(Order order)
    {
        Title = "Редактирование заказа — " + Branding.ShortName;
        FormTitleText.Text = "Редактирование заказа №" + order.OrderNumber;
        NumberBox.Text = order.OrderNumber.ToString();
        StatusBox.SelectedValue = order.StatusID;
        PickupBox.SelectedValue = order.PickupPointID;
        CustomerBox.SelectedValue = order.UserID;
        OrderDatePicker.SelectedDate = order.OrderDate;
        DeliveryDatePicker.SelectedDate = order.DeliveryDate;
        ReceiveCodeBox.Text = order.ReceiveCode;

        foreach (var item in OrderRepository.GetItems(order.OrderID))
        {
            _items.Add(item);
        }

        if (_items.Count > 0)
        {
            ProductBox.SelectedIndex = 0;
        }
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductBox.SelectedItem is not Product product)
        {
            DialogService.ShowWarning("Выберите товар из выпадающего списка «Артикул (товар)».",
                "Товар не выбран");
            return;
        }

        if (!int.TryParse(QuantityBox.Text.Trim(), out var quantity) || quantity <= 0)
        {
            DialogService.ShowWarning("Количество должно быть целым положительным числом.",
                "Некорректное количество");
            QuantityBox.Focus();
            return;
        }

        var existing = _items.FirstOrDefault(i => i.ProductID == product.ProductID);
        if (existing is not null)
        {
            existing.Quantity += quantity;
            ItemsGrid.Items.Refresh();
        }
        else
        {
            _items.Add(new OrderItem
            {
                ProductID = product.ProductID,
                Article = product.Article,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity
            });
        }

        ErrorTextBlock.Text = string.Empty;
        QuantityBox.Text = "1";
    }

    private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is OrderItem item)
        {
            _items.Remove(item);
        }
        else
        {
            DialogService.ShowWarning("Выберите позицию заказа в таблице, затем нажмите «Удалить выбранную позицию».",
                "Позиция не выбрана");
        }
    }

    private void ItemsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (RemoveItemButton is not null)
        {
            RemoveItemButton.IsEnabled = ItemsGrid.SelectedItem is OrderItem;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorTextBlock.Text = string.Empty;

        if (StatusBox.SelectedValue is not int statusId)
        {
            ShowError("Выберите статус заказа из выпадающего списка.", StatusBox);
            return;
        }

        if (PickupBox.SelectedValue is not int pickupPointId)
        {
            ShowError("Выберите адрес пункта выдачи из выпадающего списка.", PickupBox);
            return;
        }

        if (CustomerBox.SelectedValue is not int userId)
        {
            ShowError("Выберите авторизированного клиента из выпадающего списка.", CustomerBox);
            return;
        }

        if (OrderDatePicker.SelectedDate is not DateTime orderDate)
        {
            ShowError("Укажите дату заказа.", OrderDatePicker);
            return;
        }

        if (DeliveryDatePicker.SelectedDate is not DateTime deliveryDate)
        {
            ShowError("Укажите дату выдачи.", DeliveryDatePicker);
            return;
        }

        if (deliveryDate.Date < orderDate.Date)
        {
            ShowError("Дата выдачи не может быть раньше даты заказа.", DeliveryDatePicker);
            return;
        }

        var receiveCode = ReceiveCodeBox.Text.Trim();
        if (receiveCode.Length == 0)
        {
            ShowError("Укажите код для получения заказа.", ReceiveCodeBox);
            return;
        }

        if (_items.Count == 0)
        {
            ShowError("Добавьте хотя бы одну позицию в заказ.", ProductBox);
            return;
        }

        var order = new Order
        {
            OrderID = _order?.OrderID ?? 0,
            OrderNumber = _order?.OrderNumber ?? 0,
            StatusID = statusId,
            PickupPointID = pickupPointId,
            UserID = userId,
            OrderDate = orderDate,
            DeliveryDate = deliveryDate,
            ReceiveCode = receiveCode
        };

        try
        {
            OrderRepository.Save(order, _items);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось сохранить заказ.\n\n" +
                "Проверьте заполнение полей, даты и состав позиций.\n\n" +
                "Техническая информация: " + ex.Message,
                "Ошибка сохранения заказа");
        }
    }

    private void ShowError(string message, Control control)
    {
        ErrorTextBlock.Text = message;
        DialogService.ShowWarning(message, "Проверьте данные");
        control.Focus();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
