using IT.Store.Behaviors;
using IT.Store.Dialogs.Views;
using IT.Store.Shell.Views;
using IT.Tangdao.Core.Abstractions.Loggers;
using IT.Tangdao.Core.Commands;
using IT.Tangdao.Core.DaoTasks;
using IT.Tangdao.Core.Enums;
using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Mvvm;
using Shared.Models.Header;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace IT.Store.Shell.ViewModels
{
    public class HeaderViewModel : DaoViewModelBase
    {
        private readonly ITangdaoLogger Logger = TangdaoLogger.Get(typeof(HeaderViewModel));
        private string _searchContent = "123";

        public string SearchContent
        {
            get => _searchContent;
            set => SetProperty(ref _searchContent, value);
        }

        private bool _isOpen;

        public bool IsOpen
        {
            get => _isOpen;
            set => SetProperty(ref _isOpen, value);
        }

        private ObservableCollection<SearchItem> _searchList;

        public ObservableCollection<SearchItem> SearchList
        {
            get => _searchList ?? (_searchList = new ObservableCollection<SearchItem>());
            set => SetProperty(ref _searchList, value);
        }

        private SearchItem _selectedItem;

        public SearchItem SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }

        public HeaderViewModel()
        {
        }

        public ICommand LoadedCommand => this.Cmd(() =>
        {
            SearchContent = "LoadedCommand";
        });

        public ICommand TestCommand { get; set; }

        /// <summary>
        /// 先让空白处获取焦点，在进行拖动
        /// </summary>
        public ICommand DragMoveCommand => this.Cmd<object>(obj =>
        {
            if (obj is UIElement uiElement)
            {
                // 强制设置焦点(同时设置逻辑焦点和键盘焦点)
                FocusManager.SetFocusedElement(FocusManager.GetFocusScope(uiElement), uiElement);
                Keyboard.Focus(uiElement);

                // var scope = FocusManager.GetFocusScope(uiElement);
                // FocusManager.SetFocusedElement(scope, null);   // 清空逻辑焦点
                // Keyboard.ClearFocus();                         // 强制键盘焦点也清空
            }
            Application.Current.MainWindow.DragMove();
        });

        public ICommand SearchCommand => this.Cmd<string>(content =>
        {
            if (string.IsNullOrEmpty(content))
            {
                return;
            }
            else
            {
                var result = SearchList.Any(x => x.SearchContent == content);
                if (!result)
                {
                    SearchItem searchItem = new SearchItem();
                    searchItem.SearchContent = content;
                    SearchList.Add(searchItem);
                }
            }
        });

        public ICommand GotFocusCommand => this.Cmd<string>(content =>
        {
            if (string.IsNullOrEmpty(content) || SearchList.Count == 0)
            {
                return;
            }
            else
            {
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    IsOpen = true;
                });
            }
        });

        public ICommand LostFocusCommand => this.Cmd<object>(obj =>
        {
            if (obj is UIElement uiElement)
            {
                uiElement.Focus();
                return;
            }
            IsOpen = false;
        });

        public ICommand RemoveSearchCommand => this.Cmd<SearchItem>(item =>
        {
            SearchList.Remove(item);
            if (SearchList.Count == 0)
                IsOpen = false; // 删到 0 立即关
        });
    }
}