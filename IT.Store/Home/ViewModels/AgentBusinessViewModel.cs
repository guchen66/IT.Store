using IT.Tangdao.Core.Abstractions;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT.Store.Home.ViewModels
{
    public class AgentBusinessViewModel : DaoViewModelBase, ITangdaoPage
    {
        public string PageTitle => "";

        public bool CanNavigateAway() => true;

        public void OnNavigatedFrom()
        {
        }

        public void OnNavigatedTo(ITangdaoParameter parameter = null)
        {
        }
    }
}