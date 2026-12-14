using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Services
{
	public interface INavigationService
	{
		void NavigateTo(string routeTag, object? parameter = null);
		void GoBack();
	}
}
