using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IT.Store.Dialogs.ViewModels
{
    public class EmptyViewModel : DaoViewModelBase
    {
        private string _name;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public EmptyViewModel()
        {
            Name = "Empty";
        }

        public ICommand InitializedCommand => this.Cmd(() =>
        {
            Name = "InitializedCommand";
        });
    }
}