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
using System.Collections.ObjectModel;
using System.Windows;
using DataGuid_WPF.Models;

namespace DataGuid_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private ObservableCollection<UserVM> users = new();
        public MainWindow()
        {
            InitializeComponent();
            dgUsers.ItemsSource = users;
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            UserVM newUser = new UserVM();
            newUser.Id = users.Count + 1;
            newUser.Name = "Name User " + newUser.Id;
            newUser.Image = "https://i.pinimg.com/originals/43/06/3c/43063c8162fbbae1cf37df742d2afa1c.jpg";
            newUser.Phone = "+38(050) 111 22 33";

            users.Add(newUser);
        }

        private void btnEditUser_Click(object sender, RoutedEventArgs e)
        {
            users[0]
     .Image = "https://assets.dots.live/misteram-public/01978356-8ff2-7017-bbaa-b3367d576463-826x0.png";
            users[0].Phone = "+38(067) 999 88 77";
        }
    }
}