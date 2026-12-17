using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lpk5aWpf;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnSapa_Click(object sender, RoutedEventArgs e)
    {
        string nama = TxtNama.Text.Trim();

        if (string.IsNullOrEmpty(nama))
        {
            LblHasil.Text = "Nama tidak boleh kosong!";
        }
        else
        {
            LblHasil.Text = $"Halo, {nama}! Selamat datang di C# WPF.";
        }
    }
}
