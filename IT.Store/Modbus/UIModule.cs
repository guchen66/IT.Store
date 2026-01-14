using IT.Store.Home.ViewModels;
using IT.Store.Home.Views;
using IT.Store.Shell.ViewModels;
using IT.Store.Shell.Views;
using IT.Store.ViewModels;
using IT.Store.Views;
using IT.Tangdao.Core;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT.Store.Modbus
{
    internal class UIModule : ITangdaoModule
    {
        public void OnInitialized(ITangdaoProvider provider)
        {
        }

        public void RegisterServices(ITangdaoContainer container)
        {
            container.AddTangdaoSingleton<MainView>();
            container.AddTangdaoSingleton<MainViewModel>();
            container.AddTangdaoSingleton<HeaderView>();
            container.AddTangdaoSingleton<HeaderViewModel>();
            container.AddTangdaoSingleton<SideView>();
            container.AddTangdaoSingleton<SideViewModel>();
            container.AddTangdaoSingleton<ContentView>();
            container.AddTangdaoSingleton<ContentViewModel>();

            container.AddTangdaoSingleton<ImageContentView>();
            container.AddTangdaoSingleton<SoftDetailView>();
            container.AddTangdaoTransientFactory<ITangdaoRouterResolver>(provider =>
            {
                return new TangdaoRouterResolver(entry => provider.GetService(entry.RegisterType) as ITangdaoPage);
            });

            container.AddKeyedSingleton<ITangdaoPage, AgentBusinessViewModel>("AgentBusinessViewModel");
            container.AddKeyedSingleton<ITangdaoPage, SoftDetailViewModel>("SoftDetailViewModel");
            container.AddKeyedSingleton<ITangdaoPage, ImageContentViewModel>("ImageContentViewModel");
        }
    }
}