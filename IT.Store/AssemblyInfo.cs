using IT.Store.Modbus;
using IT.Tangdao.Core.Attributes;
using System.Reflection;
using System.Windows;

[assembly: TangdaoModule(typeof(UIModule))]
[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,            //where theme specific resource dictionaries are located
                                                //(used if a resource is not found in the page,
                                                // or application resource dictionaries)
    ResourceDictionaryLocation.SourceAssembly   //where the generic resource dictionary is located
                                                //(used if a resource is not found in the page,
                                                // app, or any theme specific resource dictionaries)
)]