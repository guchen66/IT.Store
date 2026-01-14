using IT.Store.Shell.ViewModels;
using IT.Tangdao.Core;
using IT.Tangdao.Core.Abstractions.Contracts;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace IT.Store.ViewModels
{
    public class MainViewModel : DaoViewModelBase, IViewReady
    {
        private string _title = "Hello Store";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private HeaderViewModel _headerViewModel;

        public HeaderViewModel HeaderViewModel
        {
            get => _headerViewModel ?? (_headerViewModel = TangdaoApplication.Provider.GetService<HeaderViewModel>());
            set => SetProperty(ref _headerViewModel, value);
        }

        private SideViewModel _sideViewModel;

        public SideViewModel SideViewModel
        {
            get => _sideViewModel ?? (_sideViewModel = TangdaoApplication.Provider.GetService<SideViewModel>());
            set => SetProperty(ref _sideViewModel, value);
        }

        private ContentViewModel _contentViewModel;

        public ContentViewModel ContentViewModel
        {
            get => _contentViewModel ?? (_contentViewModel = TangdaoApplication.Provider.GetService<ContentViewModel>());
            set => SetProperty(ref _contentViewModel, value);
        }

        private ITangdaoRouter _tangdaoRouter;

        public MainViewModel(ITangdaoRouter tangdaoRouter)
        {
        }

        public void OnViewLoaded()
        {
        }
    }
}