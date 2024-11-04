using DemoExam.Models;
using System.Collections.ObjectModel;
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
using Microsoft.EntityFrameworkCore;
using YourNamespace;

namespace DemoExam
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Partner> Partners { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            LoadPartners();
        }

        private void LoadPartners()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite("Data Source=Partners.db") // Укажите путь к вашей базе данных
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                // Загрузка всех партнеров из базы данных и инициализация коллекции
                Partners = new ObservableCollection<Partner>(context.Partners.ToList());
                DataContext = this;
            }
        }
    }
}