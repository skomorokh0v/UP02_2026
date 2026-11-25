using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ShopApp.Data;
using ShopApp.Models;
using ShopApp.Services;

namespace ShopApp.Views;

public partial class ProductListPage : UserControl
{
    private List<Product> _allProducts = new();
    private bool _initialized;

    public ProductListPage()
    {
        InitializeComponent();

        SortBox.ItemsSource = new List<SortOption>
        {
            new("Без сортировки", "none"),
            new("Количество на складе: по возрастанию", "stock_asc"),
            new("Количество на складе: по убыванию", "stock_desc"),
            new("Цена: по возрастанию", "price_asc"),
            new("Цена: по убыванию", "price_desc"),
            new("Скидка: по возрастанию", "discount_asc"),
            new("Скидка: по убыванию", "discount_desc")
        };
        SortBox.SelectedIndex = 0;

        FilterBox.ItemsSource = new[]
        {
            "Все диапазоны",
            "0–11,99 %",
            "12–18,99 %",
            "19 % и более"
        };
        FilterBox.SelectedIndex = 0;

        ToolbarBorder.Visibility = Session.CanSearch ? Visibility.Visible : Visibility.Collapsed;
        AdminButtonsPanel.Visibility = Session.CanEditProducts ? Visibility.Visible : Visibility.Collapsed;
        HintTextBlock.Text = Session.CanEditProducts
            ? "Двойной щелчок по строке открывает форму редактирования"
            : Session.CanSearch
                ? "Доступен просмотр, поиск, сортировка и фильтрация"
                : "Режим просмотра: поиск, сортировка и фильтрация недоступны";

        _initialized = true;
    }

    public void Reload()
    {
        try
        {
            _allProducts = ProductRepository.GetAll();
            ApplyView();
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось загрузить список товаров.\n\n" +
                "Проверьте подключение к базе данных " + Branding.DatabaseName + ".\n\n" +
                "Техническая информация: " + ex.Message,
                "Ошибка загрузки данных");
        }
    }

    /// <summary>Состояние для демонстрационных скриншотов: поиск + фильтр + сортировка одновременно.</summary>
    public void SetDemoState()
    {
        SearchBox.Text = Branding.DemoSearch;
        FilterBox.SelectedIndex = Branding.DemoFilterIndex;
        SortBox.SelectedIndex = 4;
        ApplyView();
    }

    private void ApplyView()
    {
        IEnumerable<Product> query = _allProducts;

        if (Session.CanSearch)
        {
            var search = SearchBox.Text.Trim();
            if (search.Length > 0)
            {
                query = query.Where(p => Contains(p.Article, search)
                                         || Contains(p.Name, search)
                                         || Contains(p.CategoryName, search)
                                         || Contains(p.Description, search)
                                         || Contains(p.ManufacturerName, search)
                                         || Contains(p.SupplierName, search)
                                         || Contains(p.UnitName, search));
            }

            query = FilterBox.SelectedIndex switch
            {
                1 => query.Where(p => p.Discount >= 0m && p.Discount < 12m),
                2 => query.Where(p => p.Discount >= 12m && p.Discount < 19m),
                3 => query.Where(p => p.Discount >= 19m),
                _ => query
            };

            var sort = SortBox.SelectedItem as SortOption;
            query = sort?.Key switch
            {
                "stock_asc" => query.OrderBy(p => p.Stock),
                "stock_desc" => query.OrderByDescending(p => p.Stock),
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "discount_asc" => query.OrderBy(p => p.Discount),
                "discount_desc" => query.OrderByDescending(p => p.Discount),
                _ => query
            };
        }

        var list = query.ToList();
        ProductGrid.ItemsSource = list;
        CountTextBlock.Text = "Показано: " + list.Count + " из " + _allProducts.Count;
    }

    private static bool Contains(string? value, string search) =>
        !string.IsNullOrEmpty(value) && value.Contains(search, StringComparison.OrdinalIgnoreCase);

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_initialized)
        {
            ApplyView();
        }
    }

    private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initialized)
        {
            ApplyView();
        }
    }

    private void FilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initialized)
        {
            ApplyView();
        }
    }

    private void ProductGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (EditButton is not null && DeleteButton is not null)
        {
            var enabled = ProductGrid.SelectedItem is Product;
            EditButton.IsEnabled = enabled;
            DeleteButton.IsEnabled = enabled;
        }
    }

    private void ProductGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Session.CanEditProducts && ProductGrid.SelectedItem is Product product)
        {
            OpenEditor(product);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e) => OpenEditor(null);

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductGrid.SelectedItem is Product product)
        {
            OpenEditor(product);
        }
        else
        {
            DialogService.ShowWarning("Выберите товар в списке, затем нажмите «Редактировать».",
                "Товар не выбран");
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductGrid.SelectedItem is not Product product)
        {
            DialogService.ShowWarning("Выберите товар в списке, затем нажмите «Удалить».",
                "Товар не выбран");
            return;
        }

        try
        {
            if (ProductRepository.IsUsedInOrders(product.ProductID))
            {
                DialogService.ShowWarning(
                    "Товар «" + product.Name + "» присутствует в заказе, поэтому удалить его нельзя.\n\n" +
                    "Сначала удалите или измените заказы, содержащие этот товар.",
                    "Удаление запрещено");
                return;
            }

            if (!DialogService.Confirm(
                    "Удалить товар «" + product.Name + "»?\n\nДействие нельзя отменить.",
                    "Подтверждение удаления"))
            {
                return;
            }

            ProductRepository.Delete(product.ProductID);
            ImageService.DeleteManagedImage(product.PhotoPath);
            Reload();
            DialogService.ShowInfo("Товар «" + product.Name + "» удалён.", "Товар удалён");
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось удалить товар.\n\n" +
                "Проверьте, что товар не используется в заказах, и повторите попытку.\n\n" +
                "Техническая информация: " + ex.Message,
                "Ошибка удаления");
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e) => Reload();

    private void OpenEditor(Product? product)
    {
        // Защита от одновременного редактирования нескольких товаров.
        if (Application.Current.Windows.OfType<ProductEditWindow>().Any(window => window.IsVisible))
        {
            DialogService.ShowInfo("Окно редактирования товара уже открыто. Закройте его перед открытием следующего.",
                "Редактирование уже выполняется");
            return;
        }

        try
        {
            var window = new ProductEditWindow(product)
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
                "Не удалось открыть форму товара.\n\n" + ex.Message,
                "Ошибка открытия формы");
        }
    }
}
