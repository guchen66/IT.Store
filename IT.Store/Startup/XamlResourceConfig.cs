using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;

namespace IT.Store.Startup
{
    public class XamlResourceConfig
    {
        public static void Load()
        {
            var uri = new Uri("pack://application:,,,/IT.Store;component/Assets/DataTemplates/FontTemplate.xaml");
            var info = Application.GetResourceStream(uri);
            ResourceDictionary dict = (ResourceDictionary)XamlReader.Load(info.Stream);
            // Application.Current.Resources.MergedDictionaries.Add(dict);
        }
    }
}