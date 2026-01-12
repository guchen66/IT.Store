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
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace IT.Store.Home.ViewModels
{
    public sealed class ImageContentViewModel : DaoViewModelBase
    {
        private readonly CircularBuffer<AbsolutePath> _buffer;   // 1. 提升为字段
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

        public ImageContentViewModel()
        {
            // 一次性扫描
            var folder = TangdaoPath.Instance.Solution()
                                    .Combine("Assets", "Images")
                                    .Build();
            var files = folder.EnumerateFiles("*.png");
            var Newfiles = files.Where(f => f.FileNameWithoutExtension.Length == 2);
            CurrentImage = Newfiles.Select(x => new SelectedImageEntry()).ToObservableCollection();
            _buffer = new CircularBuffer<AbsolutePath>(Newfiles);

            // 显示第一张
            LoadImage(_buffer.Next);
        }

        /* ========== 命令 ========== */
        public ICommand PrevCommand => this.Cmd(() => LoadImage(_buffer.Previous));
        public ICommand NextCommand => this.Cmd(() => LoadImage(_buffer.Next));

        /* ========== 私有辅助 ========== */

        private void LoadImage(AbsolutePath path)
        {
            // 每次都 new 一个 BitmapImage，避免 URI 缓存导致不刷新
            var src = new BitmapImage();
            src.BeginInit();
            src.UriSource = new Uri(path.Value, UriKind.Absolute);
            src.CacheOption = BitmapCacheOption.OnLoad;   // 立刻解码，文件句柄可释放
            src.EndInit();
            Image = src;
        }
    }
}