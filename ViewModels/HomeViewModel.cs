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

		public HomeEventCardItem(Event ev, string category, int remainingTickets, decimal minPrice)
		{
			Event = ev;
			Category = category;
			RemainingBadge = $"🔥 Còn {remainingTickets} vé";
			PriceDisplay = minPrice <= 0 ? "Miễn phí" : $"{minPrice:N0} đ";
		}
	}

	public class HomeViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly List<HomeEventCardItem> _allCards;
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

			_allCards = new List<HomeEventCardItem>
			{
				new(new Event
				{
					EventId = 201,
					EventName = "Đêm nhạc mùa đông",
					Location = "Nhà hát Hòa Bình",
					StartTime = new DateTime(2026, 12, 20, 19, 30, 0),
					EndTime = new DateTime(2026, 12, 20, 22, 30, 0),
					Description = "Đêm nhạc Acoustic ấm áp cuối năm với nhiều nghệ sĩ khách mời."
				}, "Âm nhạc", 200, 500000),

				new(new Event
				{
					EventId = 202,
					EventName = "Triển lãm công nghệ",
					Location = "Trung tâm Triển lãm",
					StartTime = new DateTime(2026, 12, 28, 9, 0, 0),
					EndTime = new DateTime(2026, 12, 28, 17, 0, 0),
					Description = "Trải nghiệm các sản phẩm AI, Robotics và phần mềm mới nhất."
				}, "Triển lãm", 500, 150000),

				new(new Event
				{
					EventId = 203,
					EventName = "Hội thảo khởi nghiệp",
					Location = "Đại học Quốc gia",
					StartTime = new DateTime(2027, 1, 5, 14, 0, 0),
					EndTime = new DateTime(2027, 1, 5, 17, 30, 0),
					Description = "Chia sẻ kinh nghiệm gọi vốn và xây dựng sản phẩm công nghệ cho sinh viên."
				}, "Hội thảo", 120, 0)
			};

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

			ApplyFilter();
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