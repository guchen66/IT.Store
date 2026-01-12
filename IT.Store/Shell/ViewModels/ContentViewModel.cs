using IT.Store.Home.ViewModels;
using IT.Tangdao.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT.Store.Shell.ViewModels
{
    public class ContentViewModel : DaoViewModelBase
    {
        public ImageContentViewModel ImageContentViewModel { get; set; }
        public SoftDetailViewModel SoftDetailViewModel { get; set; }

        public ContentViewModel(ImageContentViewModel imageContentViewModel, SoftDetailViewModel softDetailViewModel)
        {
            ImageContentViewModel = imageContentViewModel;
            SoftDetailViewModel = softDetailViewModel;
        }
    }
}