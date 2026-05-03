using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TestPr.Models;
using TestPr.Services;
using TestPr.Views;

namespace TestPr.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly NotesService _notesService;
        private Dictionary<string, DayNote> _notesData;

        public ObservableCollection<CalendarDay> Days { get; } = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousMonthCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextMonthCommand))]
        private DateTime _currentMonth;

        [ObservableProperty]
        private CalendarDay? _selectedDay;

        [ObservableProperty]
        private bool _isPanelOpen;

        private const int daysInWeek = 7;
        private const int calendarWeeks = 6;
        private const int totalCalendarCells = daysInWeek * calendarWeeks;

        public MainViewModel(int userId, string username = null)
        {
            _notesService = new NotesService(userId);
            _notesData = _notesService.Load();
            CurrentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }

        partial void OnCurrentMonthChanged(DateTime value) => BuildDays();

        partial void OnSelectedDayChanged(CalendarDay? oldValue, CalendarDay? newValue)
        {
            if (oldValue != null)
                oldValue.PropertyChanged -= OnSelectedDayPropertyChanged;

            if (newValue != null)
                newValue.PropertyChanged += OnSelectedDayPropertyChanged;

            IsPanelOpen = newValue != null && newValue.IsEnabled;
        }

        private void OnSelectedDayPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (SelectedDay == null) return;

            string key = SelectedDay.Date.ToString("yyyy-MM-dd");
            if (!_notesData.ContainsKey(key))
                _notesData[key] = new DayNote();

            _notesData[key].Smiley = SelectedDay.Smiley;
            _notesData[key].Note = SelectedDay.Note;

            _notesService.SaveAll(_notesData);
        }

        [RelayCommand(CanExecute = nameof(CanGoPrevious))]
        private void PreviousMonth() => CurrentMonth = CurrentMonth.AddMonths(-1);
        private bool CanGoPrevious() => CurrentMonth > new DateTime(2007, 1, 1);

        [RelayCommand(CanExecute = nameof(CanGoNext))]
        private void NextMonth() => CurrentMonth = CurrentMonth.AddMonths(1);
        private bool CanGoNext() => CurrentMonth < new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        [RelayCommand]
        private void SelectDay(CalendarDay? day)
        {
            if (day == null || !day.IsEnabled) return;

            if (SelectedDay != null)
                SelectedDay.IsSelected = false;

            SelectedDay = day;
            day.IsSelected = true;
        }

        [RelayCommand]
        private void ClosePanel()
        {
            if (SelectedDay != null)
                SelectedDay.IsSelected = false;
            SelectedDay = null;
        }

        [RelayCommand]
        private void SetSmiley(string? smiley)
        {
            if (SelectedDay == null || !SelectedDay.IsEnabled || smiley == null) return;
            SelectedDay.Smiley = smiley;
        }

        [RelayCommand]
        private void ShowStats()
        {
            try
            {
                var stats = CalculateStats();
                var window = new StatsWindow
                {
                    DataContext = stats
                };
                window.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть статистику: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private MonthStats CalculateStats()
        {
            int happy = 0, sad = 0, angry = 0, neutral = 0;
            int daysInMonth = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);

            for (int d = 1; d <= daysInMonth; d++)
            {
                string key = new DateTime(CurrentMonth.Year, CurrentMonth.Month, d).ToString("yyyy-MM-dd");
                if (_notesData.TryGetValue(key, out var note))
                {
                    switch (note.Smiley)
                    {
                        case "happy": happy++; break;
                        case "sad": sad++; break;
                        case "angry": angry++; break;
                        case "neutral": neutral++; break;
                    }
                }
            }

            return new MonthStats
            {
                Month = CurrentMonth,
                Happy = happy,
                Sad = sad,
                Angry = angry,
                Neutral = neutral
            };
        }

        private void BuildDays()
        {
            Days.Clear();
            DateTime firstDay = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
            int offset = ((int)firstDay.DayOfWeek - (int)DayOfWeek.Monday + daysInWeek) % daysInWeek;
            DateTime startDate = firstDay.AddDays(-offset);

            for (int i = 0; i < totalCalendarCells; i++)
            {
                DateTime date = startDate.AddDays(i);
                bool isCurrentMonth = date.Year == CurrentMonth.Year && date.Month == CurrentMonth.Month;
                bool isEnabled = date <= DateTime.Today;

                string key = date.ToString("yyyy-MM-dd");
                _notesData.TryGetValue(key, out DayNote? note);

                Days.Add(new CalendarDay
                {
                    Date = date,
                    IsEnabled = isEnabled,
                    IsCurrentMonth = isCurrentMonth,
                    Smiley = note?.Smiley,
                    Note = note?.Note,
                    IsSelected = false
                });
            }
        }
    }
}
