using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using ShopApp.Data;
using ShopApp.Models;
using ShopApp.Services;

namespace ShopApp.Views;

public partial class ProductEditWindow : Window
{
    private readonly Product? _product;
    private string? _currentPhotoPath;
    private string? _newImageSourcePath;
    private bool _removeImage;

    public ProductEditWindow(Product? product)
    {
        InitializeComponent();
        _product = product;

        try
        {
            LoadLookups();
            if (product is null)
            {
                ConfigureForAdd();
            }
            else
            {
                ConfigureForEdit(product);
            }
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось загрузить справочники для формы товара.\n\n" + ex.Message,
                "Ошибка загрузки справочников");
            Close();
        }
    }

    private void LoadLookups()
    {
        CategoryBox.ItemsSource = LookupRepository.GetCategories();
        SupplierBox.ItemsSource = LookupRepository.GetSuppliers();
        ManufacturerBox.ItemsSource = LookupRepository.GetManufacturers();
        UnitBox.ItemsSource = LookupRepository.GetUnits();
    }

    private void ConfigureForAdd()
    {
        Title = "Добавление товара — " + Branding.ShortName;
        FormTitleText.Text = "Добавление товара";
        IdPanel.Visibility = Visibility.Collapsed;
        PriceBox.Text = "0.00";
        StockBox.Text = "0";
        DiscountBox.Text = "0";
        CategoryBox.SelectedIndex = 0;
        SupplierBox.SelectedIndex = 0;
        ManufacturerBox.SelectedIndex = 0;
        UnitBox.SelectedIndex = 0;
        PhotoImage.Source = ImageService.LoadBitmap(ImageService.PlaceholderPath);
        RemovePhotoButton.Visibility = Visibility.Collapsed;
        Loaded += (_, _) => ArticleBox.Focus();
    }

    private void ConfigureForEdit(Product product)
    {
        Title = "Редактирование товара — " + Branding.ShortName;
        FormTitleText.Text = "Редактирование товара";
        IdPanel.Visibility = Visibility.Visible;
        IdTextBox.Text = product.ProductID.ToString();
        ArticleBox.Text = product.Article;
        NameBox.Text = product.Name;
        CategoryBox.SelectedValue = product.CategoryID;
        SupplierBox.SelectedValue = product.SupplierID;
        ManufacturerBox.SelectedValue = product.ManufacturerID;
        UnitBox.SelectedValue = product.UnitID;
        PriceBox.Text = product.Price.ToString("0.00", CultureInfo.InvariantCulture);
        StockBox.Text = product.Stock.ToString();
        DiscountBox.Text = product.Discount.ToString("0.##", CultureInfo.InvariantCulture);
        DescriptionBox.Text = product.Description;
        _currentPhotoPath = product.PhotoPath;
        PhotoImage.Source = ImageService.LoadBitmap(ImageService.GetProductImagePath(_currentPhotoPath));
        RemovePhotoButton.Visibility = string.IsNullOrWhiteSpace(_currentPhotoPath)
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите изображение товара",
            Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            _newImageSourcePath = dialog.FileName;
            _removeImage = false;
            PhotoImage.Source = ImageService.LoadBitmap(dialog.FileName);
            RemovePhotoButton.Visibility = Visibility.Visible;
            ErrorTextBlock.Text = string.Empty;
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось открыть выбранный файл изображения.\n\n" +
                "Выберите файл формата JPG, PNG или BMP.\n\n" + ex.Message,
                "Ошибка изображения");
        }
    }

    private void RemovePhotoButton_Click(object sender, RoutedEventArgs e)
    {
        _newImageSourcePath = null;
        _removeImage = true;
        PhotoImage.Source = ImageService.LoadBitmap(ImageService.PlaceholderPath);
        RemovePhotoButton.Visibility = Visibility.Collapsed;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorTextBlock.Text = string.Empty;
        if (!TryBuildProduct(out var product))
        {
            return;
        }

        try
        {
            var oldPhotoPath = _currentPhotoPath;
            if (_newImageSourcePath is not null)
            {
                product.PhotoPath = ImageService.SaveProductImage(_newImageSourcePath);
            }
            else if (_removeImage)
            {
                product.PhotoPath = null;
            }
            else
            {
                product.PhotoPath = _currentPhotoPath;
            }

            if (_product is null)
            {
                ProductRepository.Insert(product);
            }
            else
            {
                ProductRepository.Update(product);
            }

            if ((_newImageSourcePath is not null || _removeImage) && oldPhotoPath is not null)
            {
                ImageService.DeleteManagedImage(oldPhotoPath);
            }

            DialogResult = true;
            Close();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            ShowError("Товар с таким артикулом уже существует. Укажите другой артикул.", ArticleBox);
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось сохранить товар.\n\n" +
                "Проверьте заполнение полей и подключение к базе данных.\n\n" +
                "Техническая информация: " + ex.Message,
                "Ошибка сохранения");
        }
    }

    private bool TryBuildProduct(out Product product)
    {
        product = new Product();

        var article = ArticleBox.Text.Trim();
        var name = NameBox.Text.Trim();
        if (article.Length == 0)
        {
            ShowError("Укажите артикул товара — уникальный код, например A112T4.", ArticleBox);
            return false;
        }

        if (name.Length == 0)
        {
            ShowError("Укажите наименование товара.", NameBox);
            return false;
        }

        if (CategoryBox.SelectedValue is not int categoryId)
        {
            ShowError("Выберите категорию товара из выпадающего списка.", CategoryBox);
            return false;
        }

        if (SupplierBox.SelectedValue is not int supplierId)
        {
            ShowError("Выберите поставщика из выпадающего списка.", SupplierBox);
            return false;
        }

        if (ManufacturerBox.SelectedValue is not int manufacturerId)
        {
            ShowError("Выберите производителя из выпадающего списка.", ManufacturerBox);
            return false;
        }

        if (UnitBox.SelectedValue is not int unitId)
        {
            ShowError("Выберите единицу измерения из выпадающего списка.", UnitBox);
            return false;
        }

        if (!TryParseDecimal(PriceBox.Text, out var price) || price < 0m)
        {
            ShowError("Цена должна быть неотрицательным числом. Допустимы сотые доли, например 19775.50.", PriceBox);
            return false;
        }

        if (!int.TryParse(StockBox.Text.Trim(), out var stock) || stock < 0)
        {
            ShowError("Количество на складе должно быть целым неотрицательным числом.", StockBox);
            return false;
        }

        if (!TryParseDecimal(DiscountBox.Text, out var discount) || discount < 0m || discount > 100m)
        {
            ShowError("Действующая скидка должна быть числом от 0 до 100 %.", DiscountBox);
            return false;
        }

        if (ProductRepository.ArticleExists(article, _product?.ProductID))
        {
            ShowError("Товар с таким артикулом уже существует. Укажите другой артикул.", ArticleBox);
            return false;
        }

        product = new Product
        {
            ProductID = _product?.ProductID ?? 0,
            Article = article,
            Name = name,
            CategoryID = categoryId,
            SupplierID = supplierId,
            ManufacturerID = manufacturerId,
            UnitID = unitId,
            Price = Math.Round(price, 2),
            Stock = stock,
            Discount = Math.Round(discount, 2),
            Description = DescriptionBox.Text.Trim()
        };
        return true;
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        var normalized = text.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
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
