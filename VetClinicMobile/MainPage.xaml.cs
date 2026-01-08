using VetClinicMobile.Models;
using VetClinicMobile.Services;

namespace VetClinicMobile
{
    public partial class MainPage : ContentPage
    {
        RestService _service;

        public MainPage()
        {
            InitializeComponent();
            _service = new RestService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadData();
        }

        async void OnRefreshClicked(object sender, EventArgs e)
        {
            await LoadData();
        }

        async Task LoadData()
        {
            var items = await _service.RefreshDataAsync();

            AppointmentList.ItemsSource = items;
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AppointmentEntryPage());
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var appointmentId = (int)button.CommandParameter;

            bool answer = await DisplayAlert("Confirmare", "Sigur vrei sa stergi programarea?", "Da", "Nu");

            if (answer)
            {
                await _service.DeleteAppointmentAsync(appointmentId);

                await LoadData();
            }
        }

        async void OnItemTapped(object sender, TappedEventArgs e)
        {
            var appointment = e.Parameter as AppointmentDto;

            if (appointment == null)
                return;

            await Navigation.PushAsync(new AppointmentEntryPage
            {
                BindingContext = appointment
            });
        }
    }
}