using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace App1
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private FitnessDbContext _db = new FitnessDbContext();
        private FitnessActivity? _selectedActivity;

        public MainWindow()
        {
            InitializeComponent();
            // Ensure database is created and load initial data
            _db.Database.EnsureCreated();
            _ = LoadActivitiesAsync();

            // Wire up selection changed
            ActivitiesListView.SelectionChanged += ActivitiesListView_SelectionChanged;
        }

        // Load activities from database, sort by ActivityDate desc, and bind to ListView
        private async System.Threading.Tasks.Task LoadActivitiesAsync()
        {
            var list = await System.Threading.Tasks.Task.Run(() => _db.Activities.OrderByDescending(a => a.ActivityDate).ToList());
            ActivitiesListView.ItemsSource = list;
        }

        // Selection changed handler: populate form with selected item
        private void ActivitiesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedActivity = ActivitiesListView.SelectedItem as FitnessActivity;
            if (_selectedActivity != null)
            {
                TitleTextBox.Text = _selectedActivity.Title;
                DurationTextBox.Text = _selectedActivity.DurationInMinutes.ToString();
                CaloriesTextBox.Text = _selectedActivity.CaloriesBurned.ToString();
                ActivityDatePicker.Date = new DateTimeOffset(_selectedActivity.ActivityDate);
                IsCompletedCheckBox.IsChecked = _selectedActivity.IsCompleted;
            }
            else
            {
                ClearForm();
            }
        }

        private void ClearForm()
        {
            TitleTextBox.Text = string.Empty;
            DurationTextBox.Text = string.Empty;
            CaloriesTextBox.Text = string.Empty;
            ActivityDatePicker.Date = DateTimeOffset.Now;
            IsCompletedCheckBox.IsChecked = false;
            _selectedActivity = null;
        }

        // Create
        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text)) return;

            var activity = new FitnessActivity
            {
                Title = TitleTextBox.Text.Trim(),
                DurationInMinutes = int.TryParse(DurationTextBox.Text, out var d) ? d : 0,
                CaloriesBurned = int.TryParse(CaloriesTextBox.Text, out var c) ? c : 0,
                ActivityDate = ActivityDatePicker.Date.DateTime,
                IsCompleted = IsCompletedCheckBox.IsChecked ?? false
            };

            _db.Activities.Add(activity);
            await _db.SaveChangesAsync();
            await LoadActivitiesAsync();
            ClearForm();
        }

        // Update
        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {

            if (_selectedActivity == null) return;

            // Update fields
            _selectedActivity.Title = TitleTextBox.Text.Trim();
            _selectedActivity.DurationInMinutes = int.TryParse(DurationTextBox.Text, out var d) ? d : 0;
            _selectedActivity.CaloriesBurned = int.TryParse(CaloriesTextBox.Text, out var c) ? c : 0;
            _selectedActivity.ActivityDate = ActivityDatePicker.Date.DateTime;
            _selectedActivity.IsCompleted = IsCompletedCheckBox.IsChecked ?? false;

            _db.Activities.Update(_selectedActivity);
            await _db.SaveChangesAsync();
            await LoadActivitiesAsync();
            ClearForm();
        }

        // Delete
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedActivity == null) return;

            _db.Activities.Remove(_selectedActivity);
            await _db.SaveChangesAsync();
            await LoadActivitiesAsync();
            ClearForm();
        }
    }
}
