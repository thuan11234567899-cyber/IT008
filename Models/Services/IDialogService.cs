using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Services
{
	public interface IDialogService
	{
		void ShowInfo(string message, string title = "Thông báo");
		void ShowWarning(string message, string title = "Cảnh báo");
		void ShowError(string message, string title = "Lỗi");
		bool Confirm(string message, string title = "Xác nhận");
	}
} 
