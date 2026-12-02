using MCPFunctionApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MCPFunctionApp.Services
{
    public class StudentApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string BaseUrl = "";

        public StudentApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            BaseUrl = Environment.GetEnvironmentVariable("BaseUrl") ?? string.Empty;
        }

        private void SetAuthorizationHeader(string jwt)
        {
            if (!string.IsNullOrEmpty(jwt))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }   
        }

        public string ListStudents(string jwt, int pageNumber, int pageSize, string? searchQuery = null)
        {
            string url = BaseUrl + $"students/list?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                url += $"&searchQuery={Uri.EscapeDataString(searchQuery)}";
            }
            SetAuthorizationHeader(jwt);
            var response = _httpClient.GetAsync(url).GetAwaiter().GetResult();

            //debug info
            Console.WriteLine(url);
            Console.WriteLine($"API Status Code: {response.StatusCode}");
            var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            Console.WriteLine($"API Response Body: '{content}'");
            //debug info

            return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        }

        public string GetStudentById(string jwt, int id)
        {
            SetAuthorizationHeader(jwt);
            var response = _httpClient.GetAsync($"{BaseUrl}students/{id}").GetAwaiter().GetResult();
            return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        }

        public string CreateStudent(string jwt, Student student)
        {
            SetAuthorizationHeader(jwt);
            var content = new StringContent(JsonSerializer.Serialize(student), Encoding.UTF8, "application/json");
            var response = _httpClient.PostAsync(BaseUrl+ "students/add", content).GetAwaiter().GetResult();
            return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        }

        public string UpdateStudent(string jwt, Student student)
        {
            SetAuthorizationHeader(jwt);
            var content = new StringContent(JsonSerializer.Serialize(student), Encoding.UTF8, "application/json");
            var response = _httpClient.PutAsync($"{BaseUrl}students/edit/{student.Id}", content).GetAwaiter().GetResult();
            return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        }

        public string DeleteStudent(string jwt, int id)
        {
            string url = $"{BaseUrl}students/delete/{id}";
            SetAuthorizationHeader(jwt);
            var response = _httpClient.DeleteAsync(url).GetAwaiter().GetResult();

            //debug info
            Console.WriteLine(url);
            Console.WriteLine($"API Status Code: {response.StatusCode}");
            var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            Console.WriteLine($"API Response Body: '{content}'");
            //debug info

            return response.IsSuccessStatusCode ? $"Successfully deleted student with ID {id}" : "Failed to delete student.";
        }
    }
}