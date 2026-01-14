using IT.Store.Home.ViewModels;
using IT.Tangdao.Core;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IT.Store.Shell.ViewModels
{
    public class ContentViewModel : DaoViewModelBase
    {
        public ImageContentViewModel ImageContentViewModel { get; set; }
        // public SoftDetailViewModel SoftDetailViewModel { get; set; }

        public ITangdaoRouter Router { get; set; }

        public ContentViewModel(ITangdaoRouter router)
        {
            Router = router;

            //  ImageContentViewModel = imageContentViewModel;
            // SoftDetailViewModel = softDetailViewModel;
            Router.RegisterPage<ImageContentViewModel>();
            Router.RegisterPage<AgentBusinessViewModel>();
            Router.RegisterPage<SoftDetailViewModel>();

            Router.LoadFirstPage();
        }

        public ICommand LoadedCommand => this.Cmd(() =>
        {
            // Router.LoadFirstPage();
        });
    }
}