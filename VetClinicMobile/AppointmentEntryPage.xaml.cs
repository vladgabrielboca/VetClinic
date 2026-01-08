using VetClinicMobile.Models;
using VetClinicMobile.Services;

namespace VetClinicMobile;

public partial class AppointmentEntryPage : ContentPage
{
    RestService _service;

    public AppointmentEntryPage()
    {
        InitializeComponent();
        _service = new RestService();

        BindingContext = new AppointmentDto
        {
            Date = DateTime.Now
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var pets = await _service.GetPetsAsync();
        PetPicker.ItemsSource = pets;

        var currentAppointment = (AppointmentDto)BindingContext;
        if (currentAppointment.PetID != 0)
        {
            var selectedPet = pets.FirstOrDefault(p => p.ID == currentAppointment.PetID);
            if (selectedPet != null)
            {
                PetPicker.SelectedItem = selectedPet;
            }
        }
    }

    async void OnSaveClicked(object sender, EventArgs e)
    {
        var appointment = (AppointmentDto)BindingContext;

        var selectedPet = PetPicker.SelectedItem as PetDto;
        if (selectedPet != null)
        {
            appointment.PetID = selectedPet.ID;
        }

        if (string.IsNullOrWhiteSpace(appointment.Diagnosis))
        {
            await DisplayAlert("Eroare", "Te rog introdu un diagnostic.", "OK");
            return;
        }

        bool isNew = (appointment.ID == 0);

        await _service.SaveAppointmentAsync(appointment, isNewItem: isNew);

        await Navigation.PopAsync();
    }

    async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}