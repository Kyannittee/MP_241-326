using LibPasswordGenerator;
using System.IO.Pipelines;
using System.Security.Cryptography;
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

namespace WpfPasswordCreator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ApplyCharsetConfig(CharsetConfig.Default);

            //edLength.Minimum = PasswordGenerator.MinLength;
            //edLength.Maximum = PasswordGenerator.MaxLength;
            edLength.Text = PasswordGenerator.DefaultLength.ToString();

            //edCount.Minimum = PasswordGenerator.MinCount;
            //edCount.Maximum = PasswordGenerator.MaxCount;
            edCount.Text = PasswordGenerator.DefaultCount.ToString();

            buPasswordGenerator.Click += BuPasswordGenerator_Click;
            buCopyAllToClipboard.Click += BuCopyAllToClipboard_Click;
            buCopyRandomToClipboard.Click += BuCopyRandomToClipboard_Click;
        }

        private void ApplyCharsetConfig(CharsetConfig charsetConfig)
        {
            ckLower.IsChecked = charsetConfig.UseLower;
            ckUpper.IsChecked = charsetConfig.UseUpper;
            ckDigits.IsChecked = charsetConfig.UseDigits;
            ckSpecial.IsChecked = charsetConfig.UseSpecial;
            ckSimilar.IsChecked = charsetConfig.UseSimilar;
        }

        private void BuPasswordGenerator_Click(object sender, RoutedEventArgs e)
        {
            // TODO: валидация данных

            var passwords = PasswordGenerator.GeneratorMany(
                Convert.ToInt32(edCount.Text),
                Convert.ToInt32(edLength.Text),
                BuildCharsetConfig()
                );

            edResult.Text = string.Join(Environment.NewLine, passwords);
        }

        private CharsetConfig BuildCharsetConfig()
        {
            return CharsetConfig.Default with
            {
                UseLower = ckLower.IsChecked == true,
                UseUpper = ckUpper.IsChecked == true,
                UseDigits = ckDigits.IsChecked == true,
                UseSpecial = ckSpecial.IsChecked == true,
                UseSimilar = ckSimilar.IsChecked == true,
            };
        }

        private void BuCopyAllToClipboard_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(edResult.Text))
            {
                Clipboard.SetText(edResult.Text);
            }
        }

        private void BuCopyRandomToClipboard_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(edResult.Text))
                return;

            string[] lines = edResult.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length > 0)
            {
                int randomIndex = RandomNumberGenerator.GetInt32(lines.Length);
                Clipboard.SetText(lines[randomIndex]);
            }
        }
    }
}
