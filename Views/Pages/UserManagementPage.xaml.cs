using System;
using System.Collections.Generic;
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

namespace DoAn_IT008.Views.Pages
{
	/// <summary>
	/// Interaction logic for UserManagementPage.xaml
	/// </summary>
	public partial class UserManagementPage : Page
	{
		public UserManagementPage()
		{
			InitializeComponent();
			LoadSampleUsers();
		}

		private void LoadSampleUsers()
		{
			DgUsers.ItemsSource = new List<UserRowMock>
			{
				new UserRowMock("NA", "Nguyễn Văn An", "@nguyenvana", "an.nguyen@gmail.com", "0901 234 567", "Quản trị viên", "#EFF6FF", "#2563EB", "0 vé", "Hoạt động", "#DCFCE7", "#15803D", "10/10/2026"),
				new UserRowMock("TB", "Trần Thị Bình", "@tranthibinh", "binh.tran@gmail.com", "0912 345 678", "Khách hàng", "#ECFDF5", "#006347", "12 vé", "Hoạt động", "#DCFCE7", "#15803D", "15/10/2026"),
				new UserRowMock("LC", "Lê Hoàng Cường", "@lehoangcuong", "cuong.le@outlook.com", "0987 654 321", "Khách hàng", "#ECFDF5", "#006347", "5 vé", "Hoạt động", "#DCFCE7", "#15803D", "02/11/2026"),
				new UserRowMock("PD", "Phạm Minh Dung", "@phamminhdung", "dung.pham@gmail.com", "0933 111 222", "Khách hàng", "#ECFDF5", "#006347", "2 vé", "Ngoại tuyến", "#FEF2F2", "#DC2626", "18/11/2026"),
				new UserRowMock("HE", "Hoàng Gia Em", "@hoanggiaem", "em.hoang@gmail.com", "0944 888 999", "Khách hàng", "#ECFDF5", "#006347", "8 vé", "Hoạt động", "#DCFCE7", "#15803D", "01/12/2026")
			};
		}

		private void BtnClearSearchUser_Click(object sender, RoutedEventArgs e) => TxtSearchUser.Text = string.Empty;
		private void BtnAddUser_Click(object sender, RoutedEventArgs e) { /* Mở Dialog thêm user */ }
		private void BtnEditUser_Click(object sender, RoutedEventArgs e) { /* Mở Dialog sửa user */ }
		private void BtnDeleteUser_Click(object sender, RoutedEventArgs e) { /* Xác nhận xóa user */ }
	}

	public record UserRowMock(
		string Initials, string FullName, string Username,
		string Email, string Phone,
		string Role, string RoleBg, string RoleFg,
		string TicketCount,
		string Status, string StatusBg, string StatusFg,
		string CreatedAt);
}
