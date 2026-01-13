using IT.Tangdao.Core.Abstractions.Loggers;
using IT.Tangdao.Core.Extensions;
using IT.Tangdao.Core.Helpers;
using IT.Tangdao.Core.Mvvm;
using IT.Tangdao.Core.Paths;
using Shared.Models.Content;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace IT.Store.Home.ViewModels
{
    public sealed class ImageContentViewModel : DaoViewModelBase
    {
        private readonly CircularBuffer<SelectedImageEntry> _buffer;
        private BitmapImage _image = null!;

        public BitmapImage Image
        {
            get => _image;
            private set => SetProperty(ref _image, value);
        }

        private ObservableCollection<SelectedImageEntry> _currentImage;

        public ObservableCollection<SelectedImageEntry> CurrentImage
        {
            get => _currentImage ?? (_currentImage = new ObservableCollection<SelectedImageEntry>());
            set => SetProperty(ref _currentImage, value);
        }

        private ITangdaoLogger Logger = TangdaoLogger.Get(typeof(ImageContentViewModel));

        public ImageContentViewModel()
        {
            // 一次性扫描
            var folder = TangdaoPath.Instance.Solution()
                                    .Combine("Assets", "Images", "Numbers")
                                    .Build();
            var files = folder.EnumerateFiles("*.png");
            CurrentImage = files.Select(path => new SelectedImageEntry() { IsSelected = false, ImagePath = path }).ToObservableCollection();

            _buffer = new CircularBuffer<SelectedImageEntry>(CurrentImage);

            // 显示第一张
            var first = _buffer.GetPrevious();
            Console.WriteLine(CurrentImage.IndexOf(first));
            UpdateSelection(first);
            LoadImage(first);
        }

        /* ========== 命令 ========== */

        public ICommand PrevCommand => this.Cmd(() =>
        {
            var prev = _buffer.GetPrevious();
            Console.WriteLine(CurrentImage.IndexOf(prev));
            LoadImage(prev);
            UpdateSelection(prev);
        });

        public ICommand NextCommand => this.Cmd(() =>
        {
            var next = _buffer.GetNext();
            LoadImage(next);
            UpdateSelection(next);
        });

        public ICommand SelectedCommand => this.Cmd<SelectedImageEntry>(entry =>
        {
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
            Image = src;
        }
    }
}