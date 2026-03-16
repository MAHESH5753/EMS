using EMS.ViewModels;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace EMS.Services
{
    public class EmployeeService
    {
        private readonly HttpClient _http;
        private readonly AuthService _auth;

        public EmployeeService(HttpClient http, AuthService auth)
        {
            _http = http;
            _auth = auth;
        }

        public async Task<EmployeeResponse> GetEmployees(int page, int pagesize, string search)
        {
            //await _auth.AttachToken();

            return await _http.GetFromJsonAsync<EmployeeResponse>
            ($"api/Employee/GetEmployees/{page}/{pagesize}?search={search}");
        }

        public async Task AddEmployee(EmployeeViewModel emp)
        {
            await _http.PostAsJsonAsync("api/Employee/AddEmployee", emp);
        }

        public async Task<EmployeeViewModel> GetEmployee(int id)
        {
            return await _http.GetFromJsonAsync<EmployeeViewModel>
            ($"api/Employee/GetEmployee/{id}");
        }

        public async Task UpdateEmployee(int id, EmployeeViewModel emp)
        {
            await _http.PutAsJsonAsync($"api/Employee/UpdateEmployee/{id}", emp);
        }

        public async Task DeleteEmployee(int id)
        {
            await _http.DeleteAsync($"api/Employee/DeleteEmployee/{id}");
        }
    }

    public class EmployeeResponse
    {
        public int total { get; set; }
        public List<EmployeeViewModel> data { get; set; }
    }
}

