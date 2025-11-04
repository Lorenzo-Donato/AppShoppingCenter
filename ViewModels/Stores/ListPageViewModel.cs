using System.Collections.Generic;
using System.Linq;
using AppShoppingCenter.Models;
using AppShoppingCenter.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppShoppingCenter.ViewModels.Stores
{
    public partial class ListPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string textSearch;

        private List<Establishment> establishmentsFull;

        [ObservableProperty]
        private List<Establishment> establishmentsFiltered;

        public ListPageViewModel()
        {
            var service = App.Current.Handler.MauiContext.Services.GetService<StoreService>(); 
            establishmentsFull = service.GetStores();
            EstablishmentsFiltered = establishmentsFull.ToList();
        }

        [RelayCommand]
        private void FilterList()
        {
            if (string.IsNullOrWhiteSpace(TextSearch))
            {
                EstablishmentsFiltered = establishmentsFull.ToList();
            }
            else
            {
                EstablishmentsFiltered = establishmentsFull
                    .Where(a => a.Name.ToLower().Contains(TextSearch.ToLower()))
                    .ToList();
            }
        }
    }
}
