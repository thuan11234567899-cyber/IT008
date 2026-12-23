using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class HomeEventCardItem
	{
		public Event Event { get; }
		public string Category { get; }
		public string RemainingBadge { get; }
		public string PriceDisplay { get; }

		public string EventName => Event.EventName;
		public string Location => Event.Location;
		public string TimeDisplay => $"{Event.StartTime:dd/MM/yyyy • HH:mm}";

		public HomeEventCardItem(Event ev, string category, int remainingTickets, decimal minPrice, bool hasTickets)
		{
			Event = ev;
			Category = category;
			if (!hasTickets)
				RemainingBadge = "Chưa mở bán";
			else if (remainingTickets <= 0)
				RemainingBadge = "Hết vé";
			else
				RemainingBadge = $"🔥 Còn {remainingTickets} vé";
			PriceDisplay = !hasTickets ? "Liên hệ":
				minPrice <= 0 ? "Miễn phí" : $"{minPrice:N0} đ";
		}
	}

	public class HomeViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly List<HomeEventCardItem> _allCards = new();
		private string _selectedCategory = "Tất cả";

		public ObservableCollection<HomeEventCardItem> FilteredEvents { get; } = new();

		private string _searchKeyword = string.Empty;
		public string SearchKeyword
		{
			get => _searchKeyword;
			set
			{
				if (SetProperty(ref _searchKeyword, value))
					ApplyFilter();
			}
		}

		public string PageInfoText => $"Hiển thị {FilteredEvents.Count} trên tổng số {_allCards.Count} sự kiện";

		public ICommand ClearSearchCommand { get; }
		public ICommand FilterCategoryCommand { get; }
		public ICommand ViewEventDetailCommand { get; }

		public HomeViewModel(INavigationService navService)
		{
			_navService = navService;
			
			ClearSearchCommand = new RelayCommand(_ => SearchKeyword = string.Empty);

			FilterCategoryCommand = new RelayCommand(param =>
			{
				_selectedCategory = param?.ToString() ?? "Tất cả";
				ApplyFilter();
			});

			ViewEventDetailCommand = new RelayCommand(param =>
			{
				if (param is HomeEventCardItem card)
					_navService.NavigateTo("EventDetail", card.Event);
			});

			LoadData();
		}

		public void LoadData()
		{
			_allCards.Clear();

			foreach (var ev in EventService.GetAllEvents().Where(e => !e.IsEnded))
			{
				var tickets = EventService.GetTicketTypesByEvent(ev.EventId);
				bool hasTickets = tickets.Any();
				int remaining = tickets.Sum(t => t.RemainingQuantity);
				decimal minPrice = hasTickets ? tickets.Min(t => t.Price) : 0;
				string category = DetectCategory(ev.EventName);
				_allCards.Add(new HomeEventCardItem(ev,category, remaining, minPrice, hasTickets));
			}
			ApplyFilter();
		}

		private static string DetectCategory(string eventName)
		{
			string lower = (eventName ?? string.Empty).ToLowerInvariant();
			if (lower.Contains("nhạc") || lower.Contains("concert") || lower.Contains("acoustic"))
				return "Âm nhạc";
            if (lower.Contains("triển lãm"))
                return "Triển lãm";
            if (lower.Contains("hội thảo") || lower.Contains("workshop"))
                return "Hội thảo";
            return "Khác";
        }
		private void ApplyFilter()
		{
			string keyword = (SearchKeyword ?? string.Empty).Trim().ToLowerInvariant();

			var result = _allCards.Where(c =>
			{
				bool matchCat = _selectedCategory == "Tất cả" || c.Category == _selectedCategory;
				bool matchKey = string.IsNullOrEmpty(keyword) ||
					c.EventName.ToLowerInvariant().Contains(keyword) ||
					c.Location.ToLowerInvariant().Contains(keyword);
				return matchCat && matchKey;
			});

			FilteredEvents.Clear();
			foreach (var item in result)
				FilteredEvents.Add(item);

			OnPropertyChanged(nameof(PageInfoText));
		}
	}
}