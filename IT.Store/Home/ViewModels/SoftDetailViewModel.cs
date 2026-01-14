using IT.Tangdao.Core.Abstractions;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Mvvm;
using Shared.Models.Content;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT.Store.Home.ViewModels
{
    public class SoftDetailViewModel : DaoViewModelBase, ITangdaoPage
    {
        public SoftDetailViewModel()
        {
        }

        public string PageTitle => "1";

        public bool CanNavigateAway() => true;

        public void OnNavigatedFrom()
        {
        }

        public void OnNavigatedTo(ITangdaoParameter parameter = null)
        {
        }
    }
}