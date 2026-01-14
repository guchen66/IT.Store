using IT.Store.Behaviors;
using IT.Tangdao.Core.Abstractions;
using IT.Tangdao.Core.Abstractions.Contracts;
using IT.Tangdao.Core.Abstractions.Loggers;
using IT.Tangdao.Core.Abstractions.Navigation;
using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Helpers;
using IT.Tangdao.Core.Mvvm;
using IT.Tangdao.Core.Paths;
using Shared.Models.Content;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace IT.Store.Home.ViewModels
{
    public sealed class ImageContentViewModel : DaoViewModelBase, ITangdaoPage
    {
        private readonly CircularBuffer<SelectedImageEntry> _buffer;
        private BitmapImage _bitmapImage = null!;

        public BitmapImage BitmapImage
        {
            get => _bitmapImage;
            private set => SetProperty(ref _bitmapImage, value);
        }

        private int _currentIndex = 0;

        private ObservableCollection<SelectedImageEntry> _currentImage;

        public ObservableCollection<SelectedImageEntry> CurrentImage
        {
            get => _currentImage ?? (_currentImage = new ObservableCollection<SelectedImageEntry>());
            set => SetProperty(ref _currentImage, value);
        }

        private ITangdaoLogger Logger = TangdaoLogger.Get(typeof(ImageContentViewModel));
        private ITangdaoRouter Router { get; set; }

        public ImageContentViewModel(ITangdaoRouter router)
        {
            Router = router;
            // 一次性扫描
            var folder = TangdaoPath.Instance.Solution()
                                    .Combine("Assets", "Images", "Numbers")
                                    .Build();
            var files = folder.EnumerateFiles("*.png");
            CurrentImage = files.Select((path, idx) => new SelectedImageEntry() { Index = idx, IsSelected = false, ImagePath = path }).ToObservableCollection();

            _buffer = new CircularBuffer<SelectedImageEntry>(CurrentImage);

            // 显示第一张
            //  var first = _buffer.GetNext();
            //  UpdateSelection(first);
            // LoadImage(first);

            LoadImage(CurrentImage[0]);
            UpdateSelection(CurrentImage[0]);
        }

        /* ========== 命令 ========== */

        public ICommand PrevCommand => this.Cmd(() =>
        {
            //var prev = _buffer.GetPrevious();
            _currentIndex = (_currentIndex - 1 + CurrentImage.Count) % CurrentImage.Count;
            var prev = CurrentImage[_currentIndex];
            LoadImage(prev);
            UpdateSelection(prev);
        });

        public ICommand NextCommand => this.Cmd(() =>
        {
            //var next = _buffer.GetNext();
            _currentIndex = (_currentIndex + 1) % CurrentImage.Count;
            var next = CurrentImage[_currentIndex];
            LoadImage(next);
            UpdateSelection(next);
        });

        public ICommand SelectedCommand => this.Cmd<SelectedImageEntry>(entry =>
        {
            _currentIndex = entry.Index;
            LoadImage(entry);
            UpdateSelection(entry);
        });

        // 更新所有项的选中状态
        private void UpdateSelection(SelectedImageEntry selectedEntry)
        {
            if (selectedEntry == null) return;

            foreach (var item in CurrentImage)
            {
                // 使用属性设置器触发通知
                if (item.IsSelected != (item == selectedEntry))
                {
                    item.IsSelected = (item == selectedEntry);
                }
            }
        }

        //加载当前图片
        private void LoadImage(SelectedImageEntry entry)
        {
            // 每次都 new 一个 BitmapImage，避免 URI 缓存导致不刷新
            var src = new BitmapImage();
            src.BeginInit();
            src.UriSource = new Uri(entry.ImagePath.Value, UriKind.Absolute);
            src.CacheOption = BitmapCacheOption.OnLoad;   // 立刻解码，文件句柄可释放
            src.EndInit();
            BitmapImage = src;
        }

        public void OnNavigatedTo(ITangdaoParameter parameter = null)
        {
        }

        public void OnNavigatedFrom()
        {
        }

        public bool CanNavigateAway() => true;

        public ICommand LoadedCommand => this.Cmd<object>(obj =>
        {
            if (obj is Border ImageWrapper)
            {
                var adornerLayer = AdornerLayer.GetAdornerLayer(ImageWrapper);
                if (adornerLayer != null)
                {
                    // 检查是否已存在装饰器
                    var existingAdorners = adornerLayer.GetAdorners(ImageWrapper);
                    if (existingAdorners == null || existingAdorners.Length == 0)
                    {
                        // 创建并添加装饰器
                        var adorner = new ImageAdorner(ImageWrapper);
                        adornerLayer.Add(adorner);
                    }
                }
            }
        });

        public ICommand ClickCommand => this.Cmd(() =>
        {
            Router.NavigateTo("AgentBusinessViewModel");
        });

        public string PageTitle => throw new NotImplementedException();
    }
}