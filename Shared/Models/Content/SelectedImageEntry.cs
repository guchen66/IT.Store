using IT.Tangdao.Core.Mvvm;
using IT.Tangdao.Core.Paths;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Models.Content
{
    public class SelectedImageEntry : DaoViewModelBase
    {
        public int Index { get; set; }
        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public AbsolutePath ImagePath { get; set; }
    }
}