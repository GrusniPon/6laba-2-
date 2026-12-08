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

namespace _6laba_2_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OutBtn_Click(object sender, RoutedEventArgs e)
        {
            Garaz garaz = new Garaz();
            garaz.AddCar();
            richTextBox.Document.Blocks.Clear();
            foreach (var car in garaz.cars)
            {
                richTextBox.Document.Blocks.Add(new Paragraph(new Run($"{car.model} - {car.price}")));
            }
        }

        private void RichUserBtn_Click(object sender, RoutedEventArgs e)
        {
            Garaz garaz = new Garaz();
            garaz.AddCar();
            int expensiveCarPrice = garaz.ExpensiveCar();
            richTextBox.Document.Blocks.Clear();
            richTextBox.Document.Blocks.Add(new Paragraph(new Run($"Самое дорогое авто: {expensiveCarPrice}")));
        }


        private void OutCarBtn_Click(object sender, RoutedEventArgs e)
        {
            Garaz garaz = new Garaz();
            garaz.AddCar();
            string manyCars = garaz.ManyCar();
            richTextBox.Document.Blocks.Clear();
            richTextBox.Document.Blocks.Add(new Paragraph(new Run($"Владелец Большего Колличества Автомобилей в качестве 2го имеет: {manyCars}")));
        }
    }
}