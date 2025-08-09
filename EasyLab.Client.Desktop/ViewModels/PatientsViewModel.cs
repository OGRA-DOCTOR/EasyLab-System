using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EasyLab.Client.Desktop.Services;
using EasyLab.Client.Desktop.Services.Api;
using EasyLab.Core.DTOs;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace EasyLab.Client.Desktop.ViewModels
{
    public partial class PatientsViewModel : ObservableObject
    {
        private readonly IPatientsApi _api;

        public PatientsViewModel()
        {
            var baseUrl = ClientConfiguration.GetApiBaseUrl();
            _api = ApiFactory.Create<IPatientsApi>(baseUrl);
        }

        public ObservableCollection<PatientDto> Patients { get; } = new();

        [ObservableProperty]
        private string? query;

        [ObservableProperty]
        private PatientDto? selectedPatient;

        [ObservableProperty]
        private bool isBusy;

        [RelayCommand]
        private async Task LoadAsync()
        {
            if (IsBusy) return; IsBusy = true;
            try
            {
                Patients.Clear();
                var result = await _api.SearchAsync(Query);
                foreach (var p in result.OrderByDescending(x => x.Id))
                    Patients.Add(p);
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task CreateAsync()
        {
            var dto = new PatientDto { FirstName = "New", LastName = "Patient" };
            var created = await _api.CreateAsync(dto);
            Patients.Insert(0, created);
            SelectedPatient = created;
        }

        [RelayCommand]
        private async Task UpdateAsync()
        {
            if (SelectedPatient?.Id == null) return;
            await _api.UpdateAsync(SelectedPatient.Id.Value, SelectedPatient);
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedPatient?.Id == null) return;
            var id = SelectedPatient.Id.Value;
            await _api.DeleteAsync(id);
            var existing = Patients.FirstOrDefault(x => x.Id == id);
            if (existing != null) Patients.Remove(existing);
        }
    }
}


