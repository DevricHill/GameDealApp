using CommunityToolkit.Mvvm.ComponentModel;
using GameDealApp.Main_Features.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Main_Features.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        string gameName;

        [ObservableProperty]
        int appId;

        [ObservableProperty]
        FavoriteGame favorite = new ();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        bool isBusy;

        public bool IsNotBusy { get { return !IsBusy; } }

        partial void OnAppIdChanged(int value)
        {
            AppIdChange(value);
        }

        protected virtual void AppIdChange(int value) 
        { 
        }

    }
}
