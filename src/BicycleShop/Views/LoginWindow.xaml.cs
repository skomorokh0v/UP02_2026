using System.Windows;
using System.Windows.Media.Imaging;
using ShopApp.Data;
using ShopApp.Models;
using ShopApp.Services;

namespace ShopApp.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        Title = "Авторизация — " + Branding.ShortName;
        CompanyText.Text = Branding.Company;
        DomainText.Text = Branding.Domain;
        LogoImage.Source = new BitmapImage(new Uri("pack://application:,,,/images/icon.png"));
        Loaded += (_, _) => LoginTextBox.Focus();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorTextBlock.Text = string.Empty;
        var login = LoginTextBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ErrorTextBlock.Text = "Введите логин и пароль. Оба поля обязательны для заполнения.";
            return;
        }

        try
        {
            var user = UserRepository.Authenticate(login, password);
            if (user is null)
            {
                ErrorTextBlock.Text = "Неверный логин или пароль. Проверьте раскладку клавиатуры, регистр букв и Caps Lock.";
                PasswordBox.Clear();
                PasswordBox.Focus();
                return;
            }

            OpenMainWindow(user);
        }
        catch (Exception ex)
        {
            DialogService.ShowError(
                "Не удалось подключиться к базе данных.\n\n" +
                "Проверьте, что сервер SQL Server запущен, база данных " + Branding.DatabaseName +
                " создана, а строка подключения в файле Branding.cs корректна.\n\n" +
                "Техническая информация: " + ex.Message,
                "Ошибка подключения");
        }
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        OpenMainWindow(null);
    }

    private void OpenMainWindow(User? user)
    {
        Session.CurrentUser = user;
        var mainWindow = new MainWindow();
        mainWindow.Show();
        Close();
    }
}
