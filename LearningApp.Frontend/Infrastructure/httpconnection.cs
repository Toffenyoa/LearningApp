using KotlinX.Serialization;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;


// 10.0.2.2
// Emulator's default loopback address

/* Method	             Input	                    Output	        Responsibility
 * Serialize             Object	                    String	        Encode object as JSON
 * Deserialize<T>	     JSON	                    T	            Reconstruct object
 * PostAsync	         URL, HTTP content          HTTP response	HTTP communication
 * PostAsJsonAsync	     URL, object	            HTTP response	JSON serialization and HTTP communication
 * ReadFromJsonAsync<T>	 HTTP content (receiver)	T	            Read and deserialize content
*/

namespace LearningApp.Frontend.Infrastructure
{
    
    internal class HttpConnection
    {
        

        private HttpClientHandler handler = new HttpClientHandler();
        private readonly HttpClient _Client;


        public async Task<String> DisplyHelloMSG(String url)
        {
            HttpResponseMessage Response = await _Client.GetAsync(url);
            String? Content = await Response.Content.ReadAsStringAsync();
            return Content;
        }

        public async Task<JsonMessage> RequestQuestionEx(String url, JsonMessage message)
        {
            JsonMessage? result;
            JsonSerializerOptions op = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            String j = JsonSerializer.Serialize(message,op);
            StringContent content = new StringContent(j, Encoding.UTF8, "application/json");
                                   
            using HttpResponseMessage response = await _Client.PostAsync(url,content);

            result = JsonSerializer.Deserialize<JsonMessage>(await response.Content.ReadAsStringAsync(),op);

            return result ?? new JsonMessage("","");
        }
        public async Task<JsonMessage> RequestQuestion(String url,JsonMessage message)
        {
            JsonMessage? result;
            
            try
            {
                using HttpResponseMessage response = await _Client.PostAsJsonAsync(url, message);
                response.EnsureSuccessStatusCode();             
                result = await response.Content.ReadFromJsonAsync<JsonMessage>();
            }
            catch
            {
                throw;
            }
                       
            return result ?? new JsonMessage("Error", "Requested Question returned null"); //why is result green?
        }
        public HttpConnection()
        {
        #if DEBUG // conditional compilation. DEBUG set by compiler per default by Visual Studio's standard Debug build configuration
            handler.ServerCertificateCustomValidationCallback = // callback method providing connection info and returning bool
                (request, certificate, chain, errors) =>        // lambda to check connection and certificate
                {
                    bool isLocalBackend =
                        request.RequestUri?.Host == "10.0.2.2"  // check whether the request 
                        && request.RequestUri.Port == 7295;     // targets development backend endpoint

                    bool isValidCertificate =
                        errors == System.Net.Security.SslPolicyErrors.None; // checking whether a valid certificate is received

                    return isLocalBackend || isValidCertificate; // Validate if development endpoint is targeted or certificate is valid
                };
        #endif      
            _Client = new HttpClient(handler);
        }
    }
}
