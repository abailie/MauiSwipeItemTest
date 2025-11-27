using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiSwipeItemTest.models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiSwipeItemTest.PageModels
{
    public partial class MainPageModel : ObservableObject
    {
        [ObservableProperty]
        public partial ObservableCollection<ItemModel> Items { get; set; } = new ObservableCollection<ItemModel>
        {
            new(0, "Item 1", "Description 1"),
            new(1, "Item 2", "Description 2"),
            new(2, "Item 3", "Description 3"),
            new(3, "Item 4", "Description 4"),
            new(4, "Item 5", "Description 5")            
        };

        [RelayCommand]
        public void DeleteItem(ItemModel item)
        {
            if (item == null)
                return;
            Items.Remove(item);
            // Notify that the Items property has changed
            OnPropertyChanged(nameof(Items));
            return;
        }
    }
}
