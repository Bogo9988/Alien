using System;
using System.Collections.ObjectModel;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Film> Films { get; } = new ObservableCollection<Film>();

    private Film? _selectedFilm;
    public Film? SelectedFilm
    {
        get => _selectedFilm;
        set
        {
            _selectedFilm = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand AddFilmCommand { get; }
    public RelayCommand RemoveFilmCommand { get; }
    public RelayCommand OpenDetailCommand { get; }

    public MainWindowViewModel()
    {
        // przykładowy film — później zrobimy SampleData
        Films.Add(new Film
        {
            OriginalTitle = "Alien",
            PolishTitle = "Obcy – ósmy pasażer Nostromo",
            Year = 1979,
            Director = "Ridley Scott",
            Rating = 8.5
        });

        AddFilmCommand = new RelayCommand(_ => AddFilm());
        RemoveFilmCommand = new RelayCommand(_ => RemoveFilm(), _ => SelectedFilm != null);
        OpenDetailCommand = new RelayCommand(_ => OpenDetail(), _ => SelectedFilm != null);
    }

    private void AddFilm()
    {
        var newFilm = new Film { PolishTitle = "Nowy film", Year = 2025 };
        Films.Add(newFilm);
        SelectedFilm = newFilm;
    }

    private void RemoveFilm()
    {
        if (SelectedFilm != null)
            Films.Remove(SelectedFilm);
    }

    private void OpenDetail()
    {
        // tymczasowo tylko wypiszemy tytuł w konsoli — dodamy okno później
        Console.WriteLine($"Otwieram szczegóły dla: {SelectedFilm?.PolishTitle}");
    }
}