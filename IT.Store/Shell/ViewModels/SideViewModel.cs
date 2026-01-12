using IT.Tangdao.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IT.Store.Shell.ViewModels
{
    public class SideViewModel : DaoViewModelBase
    {
        private string _name = "SideViewModel";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public ICommand NavicateCommand { get; set; }
    }
}