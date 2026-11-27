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

namespace WpfControlCreate
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.MouseDown += MainWindow_MouseDown;
        }

        private void MainWindow_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                Label label = new();
                label.SetValue(Canvas.LeftProperty, e.GetPosition(this).X);
                label.SetValue(Canvas.TopProperty, e.GetPosition(this).Y);
                label.Content = $"{label.GetValue(Canvas.LeftProperty):0}:{label.GetValue(Canvas.TopProperty)}";
                label.Background = Brushes.LightCoral;
                main.Children.Add(label);
            }
            if (e.ChangedButton == MouseButton.Right)
            {
                Random rnd = new();
                for (int i = 0; i < 10; i++)
                {
                    double left = rnd.Next((int)this.Width);
                    double top = rnd.Next((int)this.Height);

                    Label label = new();
                    label.SetValue(Canvas.LeftProperty, e.GetPosition(this).X);
                    label.SetValue(Canvas.TopProperty, e.GetPosition(this).Y);
                    label.Content = $"{label.GetValue(Canvas.LeftProperty):0}:{label.GetValue(Canvas.TopProperty)}";
                    label.Background = new SolidColorBrush(Color.FromRgb(
                        (byte)rnd.Next(256), (byte)rnd.Next(256), (byte)rnd.Next(256)));
                    main.Children.Add(label);
                }

            }
        }
    }
}