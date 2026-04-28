using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace TestPr.Models
{
    public partial class CalendarDay : ObservableObject
    {
        public DateTime Date { get; init; }
        public int DayNumber => Date.Day;
        public bool IsEnabled { get; init; }
        public bool IsCurrentMonth { get; init; }

        [ObservableProperty]
        private string? _smiley;

        [ObservableProperty]
        private string? _note;

        [ObservableProperty]
        private bool _isSelected;

        public Brush Background => Smiley switch
        {
            "happy" => Brushes.LightGreen,
            "sad" => Brushes.LightBlue,
            "angry" => Brushes.LightCoral,
            "neutral" => Brushes.LightGray,
            _ => Brushes.Transparent
        };

        partial void OnSmileyChanged(string? value)
        {
            OnPropertyChanged(nameof(Background));
        }
    }
}

