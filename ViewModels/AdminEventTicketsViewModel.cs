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
		public ObservableCollection<EventTicketType> TicketTypes { get; } = new();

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

		private string _ticketTypeName = string.Empty;
        public string TicketTypeName // sửa đổi tên biến
        {
			get => _ticketTypeName;
			set
			{
				SetProperty(ref _ticketTypeName, value); ClearError(); }
		}


        private string _priceText = string.Empty;// sửa đổi tên biến
        public string PriceText
        { 
			get => _priceText; 
			set { SetProperty(ref _priceText, value); ClearError(); }
		}
       

		private string _totalQuantityText = string.Empty; // sửa đổi tên biến
        public string TotalQuantityText
        {
			get => _totalQuantityText;
			set { SetProperty(ref _totalQuantityText, value); ClearError(); }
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
			LoadData();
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

		public void LoadData()
		{
			TicketTypes.Clear();
			foreach (var item in EventService.GetTicketTypesByEvent(Event.EventId))
				TicketTypes.Add(item);

			RefreshKpis();
		}

		private void LoadToFormForEdit(EventTicketType ticket)
		{
			_editingTicket = ticket;
			TicketTypeName = ticket.TicketTypeName;
			PriceText = ticket.Price.ToString("0");
			TotalQuantityText = ticket.TotalQuantity.ToString();
			ErrorMessage = string.Empty;

			OnPropertyChanged(nameof(FormTitle));
			OnPropertyChanged(nameof(SaveButtonText));
		}

		private void ResetForm()
		{
			_editingTicket = null;
			TicketTypeName = string.Empty;
			PriceText = string.Empty;
			TotalQuantityText = string.Empty;
			ErrorMessage = string.Empty;

			OnPropertyChanged(nameof(FormTitle));
			OnPropertyChanged(nameof(SaveButtonText));
		}

		private void SaveTicketType()
		{
			if (string.IsNullOrWhiteSpace(TicketTypeName))
			{
				ErrorMessage = "Vui lòng nhập tên hạng vé.";
				return;
			}
			if (!decimal.TryParse(PriceText, out decimal giaVe) || giaVe < 0)
			{
				ErrorMessage = "Giá vé phải là số hợp lệ lớn hơn hoặc bằng 0.";
				return;
			}
			if (!int.TryParse(TotalQuantityText, out int tongSoLuong) || tongSoLuong <= 0)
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
					EventService.AddTicketType(new EventTicketType
					{
						EventId = Event.EventId,
						TicketTypeName = TicketTypeName.Trim(),
						Price = giaVe,
						TotalQuantity = tongSoLuong,
						SoldQuantity =0
					});
				}
				else
				{
					var updated = new EventTicketType
					{
						TicketId = _editingTicket.TicketId,
						EventId = _editingTicket.EventId,
						TicketTypeName = TicketTypeName.Trim(),
						Price = giaVe,
						TotalQuantity = tongSoLuong,
						SoldQuantity = _editingTicket.SoldQuantity
					};

					if (!EventService.UpdateTicketType(updated, out string error))
					{
						ErrorMessage = error;
						return;
					}
				}
				LoadData();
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
				if(!EventService.DeleteTicketType(ticket, out string error))
				{
					_dialogService.ShowWarning(error, "Không thể xóa");
				}

				if (_editingTicket == ticket)
					ResetForm();
				
				LoadData();
				
			}
			catch (Exception ex)
			{
				_dialogService.ShowError($"Không thể xóa hạng vé: {ex.Message}");
			}
		}
	}
}