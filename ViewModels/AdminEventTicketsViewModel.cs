using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class AdminEventTicketsViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		public Event Event { get; set; }
		public ObservableCollection<EventTicketType> TicketTypes { get; set; }

		private EventTicketType? _editingTicket;

		public string FormTitle => _editingTicket == null
			? "Thêm hạng vé mới"
			: $"Chỉnh sửa hạng vé #{_editingTicket.TicketId}";

		public string SaveButtonText => _editingTicket == null
			? "Thêm hạng vé"
			: "Lưu thay đổi";

		public int TotalTickets => TicketTypes.Sum(t => t.TotalQuantity);
		public int TotalSold => TicketTypes.Sum(t => t.SoldQuantity);
		public decimal EstimatedRevenue => TicketTypes.Sum(t => t.SoldQuantity * t.Price);

		private string _tenHangVe = string.Empty;
		public string TenHangVe
		{
			get => _tenHangVe;
			set { SetProperty(ref _tenHangVe, value); ClearError(); }
		}

		private string _giaVeText = string.Empty;
		public string GiaVeText
		{
			get => _giaVeText;
			set { SetProperty(ref _giaVeText, value); ClearError(); }
		}

		private string _tongSoLuongText = string.Empty;
		public string TongSoLuongText
		{
			get => _tongSoLuongText;
			set { SetProperty(ref _tongSoLuongText, value); ClearError(); }
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage
		{
			get => _errorMessage;
			set
			{
				if (SetProperty(ref _errorMessage, value))
					OnPropertyChanged(nameof(HasError));
			}
		}

		public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

		public ICommand GoBackCommand { get; }
		public ICommand StartEditCommand { get; }
		public ICommand DeleteTicketTypeCommand { get; }
		public ICommand SaveTicketTypeCommand { get; }
		public ICommand ResetFormCommand { get; }

		public AdminEventTicketsViewModel(
			Event? suKien,
			INavigationService navService,
			IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;

			Event = suKien ?? new Event
			{
				EventId = 202,
				EventName = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026"
			};

			TicketTypes = new ObservableCollection<EventTicketType>
			{
				new EventTicketType { TicketId = 1, EventId = Event.EventId, TicketTypeName = "Vé Standard", Price = 150000, TotalQuantity = 200, SoldQuantity = 145 },
				new EventTicketType { TicketId = 2, EventId = Event.EventId, TicketTypeName = "Vé VIP (Hàng đầu)", Price = 350000, TotalQuantity = 50, SoldQuantity = 38 },
				new EventTicketType { TicketId = 3, EventId = Event.EventId, TicketTypeName = "Vé Early Bird", Price = 100000, TotalQuantity = 100, SoldQuantity = 100 },
				new EventTicketType { TicketId = 4, EventId = Event.EventId, TicketTypeName = "Vé Sinh Viên (Mới)", Price = 80000, TotalQuantity = 60, SoldQuantity = 0 }
			};

			GoBackCommand = new RelayCommand(_ => _navService.GoBack());

			StartEditCommand = new RelayCommand(param =>
			{
				if (param is EventTicketType ticket)
					LoadToFormForEdit(ticket);
			});

			DeleteTicketTypeCommand = new RelayCommand(param =>
			{
				if (param is EventTicketType ticket)
					DeleteTicketType(ticket);
			});

			SaveTicketTypeCommand = new RelayCommand(_ => SaveTicketType());
			ResetFormCommand = new RelayCommand(_ => ResetForm());
		}

		private void ClearError()
		{
			if (HasError) ErrorMessage = string.Empty;
		}

		private void RefreshKpis()
		{
			OnPropertyChanged(nameof(TotalTickets));
			OnPropertyChanged(nameof(TotalSold));
			OnPropertyChanged(nameof(EstimatedRevenue));
		}

		private void LoadToFormForEdit(EventTicketType ticket)
		{
			_editingTicket = ticket;
			TenHangVe = ticket.TicketTypeName;
			GiaVeText = ticket.Price.ToString("0");
			TongSoLuongText = ticket.TotalQuantity.ToString();
			ErrorMessage = string.Empty;

			OnPropertyChanged(nameof(FormTitle));
			OnPropertyChanged(nameof(SaveButtonText));
		}

		private void ResetForm()
		{
			_editingTicket = null;
			TenHangVe = string.Empty;
			GiaVeText = string.Empty;
			TongSoLuongText = string.Empty;
			ErrorMessage = string.Empty;

			OnPropertyChanged(nameof(FormTitle));
			OnPropertyChanged(nameof(SaveButtonText));
		}

		private void SaveTicketType()
		{
			if (string.IsNullOrWhiteSpace(TenHangVe))
			{
				ErrorMessage = "Vui lòng nhập tên hạng vé.";
				return;
			}
			if (!decimal.TryParse(GiaVeText, out decimal giaVe) || giaVe < 0)
			{
				ErrorMessage = "Giá vé phải là số hợp lệ lớn hơn hoặc bằng 0.";
				return;
			}
			if (!int.TryParse(TongSoLuongText, out int tongSoLuong) || tongSoLuong <= 0)
			{
				ErrorMessage = "Tổng số lượng vé phải là số nguyên lớn hơn 0.";
				return;
			}
			if (_editingTicket != null && tongSoLuong < _editingTicket.SoldQuantity)
			{
				ErrorMessage = $"Tổng số lượng không được nhỏ hơn số vé đã bán ({_editingTicket.SoldQuantity} vé).";
				return;
			}

			try
			{
				if (_editingTicket == null)
				{
					long nextId = TicketTypes.Any() ? TicketTypes.Max(t => t.TicketId) + 1 : 1;
					TicketTypes.Add(new EventTicketType
					{
						TicketId = nextId,
						EventId = Event.EventId,
						TicketTypeName = TenHangVe.Trim(),
						Price = giaVe,
						TotalQuantity = tongSoLuong,
						SoldQuantity = 0
					});
				}
				else
				{
					int index = TicketTypes.IndexOf(_editingTicket);
					if (index >= 0)
					{
						TicketTypes[index] = new EventTicketType
						{
							TicketId = _editingTicket.TicketId,
							EventId = _editingTicket.EventId,
							TicketTypeName = TenHangVe.Trim(),
							Price = giaVe,
							TotalQuantity = tongSoLuong,
							SoldQuantity = _editingTicket.SoldQuantity
						};
					}
				}

				RefreshKpis();
				ResetForm();
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Lỗi khi lưu hạng vé: {ex.Message}";
			}
		}

		private void DeleteTicketType(EventTicketType ticket)
		{
			if (ticket.SoldQuantity > 0)
			{
				_dialogService.ShowWarning(
					$"Không thể xóa \"{ticket.TicketTypeName}\" vì đã có {ticket.SoldQuantity} vé được bán.",
					"Không thể xóa");
				return;
			}

			bool confirmed = _dialogService.Confirm(
				$"Bạn có chắc muốn xóa hạng vé \"{ticket.TicketTypeName}\"?",
				"Xác nhận xóa");

			if (!confirmed)
				return;

			try
			{
				TicketTypes.Remove(ticket);
				if (_editingTicket == ticket)
					ResetForm();

				RefreshKpis();
			}
			catch (Exception ex)
			{
				_dialogService.ShowError($"Không thể xóa hạng vé: {ex.Message}");
			}
		}
	}
}