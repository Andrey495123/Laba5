using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    public class FilmDto : INotifyPropertyChanged
    {
        private int _id;
        private string _title;
        private string _description;
        private double _duration;
        private double _grade;

        public int Id { get => _id; set => SetProperty(ref _id, value); }
        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        public double Duration { get => _duration; set => SetProperty(ref _duration, value); }
        public double Grade { get => _grade; set => SetProperty(ref _grade, value); }

        public event PropertyChangedEventHandler PropertyChanged;

        private bool SetProperty<T>(ref T field, T value,
            [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}