using IT.Tangdao.Core.Mvvm;
using Shared.Models.Content;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT.Store.Home.ViewModels
{
    public class SoftDetailViewModel : DaoViewModelBase
    {
        private ObservableCollection<SelectedImageEntry> _currentImage;

        public ObservableCollection<SelectedImageEntry> CurrentImage
        {
            get => _currentImage ?? (_currentImage = new ObservableCollection<SelectedImageEntry>());
            set => SetProperty(ref _currentImage, value);
        }

        public SoftDetailViewModel()
        {
            CurrentImage.Add(new SelectedImageEntry() { Content = "。" });
            CurrentImage.Add(new SelectedImageEntry() { Content = "。" });
            CurrentImage.Add(new SelectedImageEntry() { Content = "。" });
            CurrentImage.Add(new SelectedImageEntry() { Content = "。" });
        }
    }
}