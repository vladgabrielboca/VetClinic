using Newtonsoft.Json;
using System.Text;
using VetClinicMobile.Models;

namespace VetClinicMobile.Services
{
    public class RestService
    {
        HttpClient _client;

        string BaseUrl = "http://10.0.2.2:5027/api/Appointments";

        public List<AppointmentDto> Appointments { get; private set; }

        public RestService()
        {
            _client = new HttpClient();
        }

        public async Task<List<AppointmentDto>> RefreshDataAsync()
        {
            Appointments = new List<AppointmentDto>();
            var uri = new Uri(BaseUrl);

            try
            {
                var response = await _client.GetAsync(uri);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Appointments = JsonConvert.DeserializeObject<List<AppointmentDto>>(content);
                }
                else
                {
                    Console.WriteLine(@"\tERROR: Server returned status: {0}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }

            return Appointments;
        }

        public async Task SaveAppointmentAsync(AppointmentDto item, bool isNewItem = true)
        {
            var uri = new Uri(string.Format(BaseUrl, string.Empty));

            try
            {
                var json = JsonConvert.SerializeObject(item);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                if (isNewItem)
                {
                    await _client.PostAsync(uri, content);
                }
                else
                {
                    var editUri = new Uri(BaseUrl + "/" + item.ID);
                    await _client.PutAsync(editUri, content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            var uri = new Uri(BaseUrl + "/" + id);

            try
            {
                await _client.DeleteAsync(uri);
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task<List<PetDto>> GetPetsAsync()
        {
            var petsUrl = BaseUrl.Replace("Appointments", "Pets");
            var uri = new Uri(petsUrl);

            try
            {
                var response = await _client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<PetDto>>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
            return new List<PetDto>();
        }
    }
}