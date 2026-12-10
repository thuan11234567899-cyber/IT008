using System.Windows;
using System.Windows.Controls;

namespace DoAn_IT008.Views
{
    public partial class UserManagementView : UserControl
    {
        public UserManagementView()
        {
            InitializeComponent();
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
        }

        private void BtnClearSearchUser_Click(object sender, RoutedEventArgs e)
        {
            TxtSearchUser.Clear();
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}