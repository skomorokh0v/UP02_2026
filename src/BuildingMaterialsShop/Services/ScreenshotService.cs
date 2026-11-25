using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ShopApp.Data;
using ShopApp.Models;
using ShopApp.Views;

namespace ShopApp.Services;

/// <summary>
/// Служебный режим формирования скриншотов для отчёта.
/// Запускается только с параметром --screenshots и не влияет на обычную работу приложения.
/// </summary>
public class ScreenshotService
{
    private string _directory = string.Empty;

    public void CaptureAll(string directory)
    {
        _directory = directory;
        Directory.CreateDirectory(_directory);

        CaptureWindow(new LoginWindow(), "01_login.png");

        var users = UserRepository.GetAll();
        var client = users.FirstOrDefault(u => u.RoleName == "Авторизированный клиент");
        var manager = users.FirstOrDefault(u => u.RoleName == "Менеджер");
        var admin = users.FirstOrDefault(u => u.RoleName == "Администратор");

        CaptureProducts(null, "02_products_guest.png", false);
        if (client is not null)
        {
            CaptureProducts(client, "03_products_client.png", false);
        }

        if (manager is not null)
        {
            CaptureProducts(manager, "04_products_manager.png", false);
            CaptureProducts(manager, "05_products_manager_filtered.png", true);
            CaptureOrders(manager, "06_orders_manager.png");
        }

        if (admin is not null)
        {
            CaptureProducts(admin, "07_products_admin.png", false);
            CaptureProducts(admin, "08_products_admin_filtered.png", true);
            CaptureOrders(admin, "09_orders_admin.png");
            CaptureProductEdit(admin, "10_product_edit_admin.png", false);
            CaptureProductEdit(admin, "11_product_add_admin.png", true);
            CaptureOrderEdit(admin, "12_order_edit_admin.png");
        }
    }

    private void CaptureProducts(User? user, string fileName, bool demoState)
    {
        RunCapture(fileName, () =>
        {
            Session.CurrentUser = user;
            var window = new MainWindow();
            window.Show();
            window.UpdateLayout();
            if (demoState)
            {
                window.CurrentProductListPage?.SetDemoState();
            }

            Capture(window, fileName);
        });
    }

    private void CaptureOrders(User user, string fileName)
    {
        RunCapture(fileName, () =>
        {
            Session.CurrentUser = user;
            var window = new MainWindow();
            window.Show();
            window.NavigateOrders();
            Capture(window, fileName);
        });
    }

    private void CaptureProductEdit(User user, string fileName, bool isNew)
    {
        RunCapture(fileName, () =>
        {
            Session.CurrentUser = user;
            var product = isNew ? null : ProductRepository.GetAll().FirstOrDefault();
            var window = new ProductEditWindow(product);
            window.Show();
            Capture(window, fileName);
        });
    }

    private void CaptureOrderEdit(User user, string fileName)
    {
        RunCapture(fileName, () =>
        {
            Session.CurrentUser = user;
            var order = OrderRepository.GetAll().FirstOrDefault();
            if (order is null)
            {
                return;
            }

            var window = new OrderEditWindow(order);
            window.Show();
            Capture(window, fileName);
        });
    }

    private void RunCapture(string fileName, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            File.AppendAllText(Path.Combine(_directory, "screenshots_error.txt"),
                fileName + ": " + ex + Environment.NewLine);
        }
    }

    private void CaptureWindow(Window window, string fileName)
    {
        RunCapture(fileName, () =>
        {
            window.Show();
            Capture(window, fileName);
        });
    }

    private void Capture(Window window, string fileName)
    {
        window.UpdateLayout();
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        window.UpdateLayout();

        var width = Math.Max(1, (int)Math.Ceiling(window.ActualWidth));
        var height = Math.Max(1, (int)Math.Ceiling(window.ActualHeight));
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(window);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = File.Create(Path.Combine(_directory, fileName)))
        {
            encoder.Save(stream);
        }

        window.Close();
    }
}
