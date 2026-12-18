using LearningApp.Frontend.Infrastructure;
using System.Net.Cache;
// 10.0.2.2
// https://10.0.2.2:7295/hello
// Android emulator's default loopback address


namespace LearningApp.Frontend
{
    public partial class MainPage : ContentPage
    {
        public String _url = "https://10.0.2.2:7295/hello";
        private HttpConnection conn = new HttpConnection();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void SendToBackendBtnClicked(object? sender, EventArgs e)
        {
            ResponseLabel.Text = "Waiting for response...";        

            try
            {                
                String result = await conn.DisplyHelloMSG(_url);
                ResponseLabel.Text = result;
            }
            catch (Exception ex)
            {
                ResponseLabel.Text = ex.InnerException.ToString();
            }
            finally
            {
                SemanticScreenReader.Announce(ResponseLabel.Text);
            }
        }

        private async void SendJsonToBackendBtnClicked(object? sender, EventArgs e)
        {
            _url = "https://10.0.2.2:7295/jsonmsg";
            ResponseLabel.Text = "Waiting for response...";
            JsonMessage message = new JsonMessage("Android",MessageEntry.Text); // message to be send

            try
            {
                JsonMessage? result = await conn.RequestQuestionEx(_url, message); // requesting a response, awaiting case connection is slow or stream is big

                ResponseLabel.Text = $"Sender: {result.Sender}\n" +
                                     $"Content: {result.Content}";
            }
            catch (Exception ex)
            {
                ResponseLabel.Text = ex.InnerException?.ToString();
            }
            finally
            {
                SemanticScreenReader.Announce(ResponseLabel.Text); // what even is that? also why is the argument green?
            }
        }
    }
}
