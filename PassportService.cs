using System;
using System.Net.Http; // For HttpClient, StringContent, HttpResponseMessage, HttpRequestException
using System.Text;     // For Encoding
using System.Text.Json;

public class PassportRequest
{
    public string Surname { get; set; }
    public string Forenames { get; set; }
    public string Nationality { get; set; }
    public string Sex { get; set; }

    public DateTime DateOfBirth { get; set; }
    public string DocNumber { get; set; }
    public string DocType { get; set; }
    public string Line1 { get; set; }
    public string Line2 { get; set; }
    public string Line3 { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public string FaceImage64 { get; set; }
    public string DocumentImage64 { get; set; }
    public string IrImage64 { get; set; }
    public string UvImage64 { get; set; }
}

namespace HLNonBlockingExample.NET
{
    public class PassportService
    {
        private static readonly HttpClient client = new HttpClient();
        public PassportRequest SetPassportRequest(MMM.Readers.CodelineData? data, string faceImage64,
        string documentImage64, string uvImage64, string irImage64)
        {
            //Console.WriteLine("Date of birth ", data.DateOfBirth);

            PassportRequest requestData = new PassportRequest
            {
                Surname = data.Value.Surname,
                Forenames = data.Value.Forenames,
                Nationality = data.Value.Nationality,
                Sex = data.Value.Sex,
                //DateOfBirth = codeline.DateOfBirth,
                DocNumber = data.Value.DocNumber,
                DocType = data.Value.DocType,
                Line1 = data.Value.Line1,
                Line2 = data.Value.Line2,
                Line3 = data.Value.Line3,
                Day = data.Value.DateOfBirth.Day,
                Month = data.Value.DateOfBirth.Month,
                Year = data.Value.DateOfBirth.Year,
                FaceImage64 = faceImage64,
                DocumentImage64 = documentImage64,
                IrImage64 = irImage64,
                UvImage64 = uvImage64
            };
            return requestData;
        }
        public void PostRequest(MMM.Readers.CodelineData? data, string faceImage64,
        string documentImage64, string uvImage64, string irImage64)
        {
            var ServerUrl = "http://127.0.0.1:3000/api/v1/checkin";
            try
            {
                PassportRequest setData = SetPassportRequest(data, faceImage64,
                    documentImage64, uvImage64, irImage64);
                //Console.WriteLine(data.Forenames);
                var jsonContent = JsonSerializer.Serialize(setData);
                //Console.WriteLine($"Sending data to server");

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(ServerUrl, content).Result;

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Successfully sent data to {ServerUrl}. Status: {response.StatusCode}");
                }
                else
                {
                    Console.Error.WriteLine($"Failed to send data to {ServerUrl}. Status: {response.StatusCode}");
                    string errorContent = response.Content.ReadAsStringAsync().Result;
                    Console.Error.WriteLine($"Server error details: {errorContent}");
                }
            }
            catch (HttpRequestException e)
            {
                Console.Error.WriteLine($"Network error or server unavailable: {e.Message}");
                Console.Error.WriteLine($"Details: {e.InnerException?.Message}");
            }
        }
    }
}