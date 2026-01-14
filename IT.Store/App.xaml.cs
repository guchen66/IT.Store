using IT.Store.Home.ViewModels;
using IT.Store.Shell.ViewModels;
using IT.Store.Shell.Views;
using IT.Store.Startup;
using IT.Store.ViewModels;
using IT.Store.Views;
using IT.Tangdao.Core;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Configurations;
using IT.Tangdao.Core.Extensions;
using Shared.Globals;
using System.Configuration;
using System.Data;
using System.Windows;

namespace IT.Store
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : TangdaoApplication
    {
        protected override void RegisterServices(ITangdaoContainer container)
        {
        }

        protected override void Configure()
        {
            LogPathConfig.SetRoot($@"{LocalData.Logger}");
            XamlResourceConfig.Load();
        }

        protected override Window CreateWindow()
        {
            return CreateShell<MainView>();
        }
    }
}