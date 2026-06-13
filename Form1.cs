using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace DevSmith
{
    public partial class DevSmith : Form
    {
        private static readonly HttpClient _http = new();
        private const string ApiUrl = "https://api.anthropic.com/v1/messages";
        private const string api_key = "";
        string Initial_TextBox_Msg = "Your code will appear here";
        string prompt = "You are an expert software developer. You will be given a task and you will write the code for it. You will only write the code and nothing else. Do not include any explanations or comments. The code can be in any language, if the user specifies any language then generate code in that language else generate in any language and should be complete and functional. The task is: ";
        public DevSmith()
        {
            InitializeComponent();
            richTextBox1.Text = Initial_TextBox_Msg;
        }

        private void DevSmith_Load(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please fill the required field");
            } else
            {
                richTextBox1.Text = "Please wait we are processing your request...";
                prompt += textBox1.Text;
                var generated_code = await SendMessage(prompt);
                richTextBox1.Text = generated_code;
                MessageBox.Show("Code generated successfully");
            }

        }
        static async Task<string> SendMessage(string user_prompt)
        {
            var requestBody = new
            {
                model = "claude-sonnet-4-6",
                max_tokens = 1024,
                messages = new[]
                {
                new { role = "user", content = user_prompt }
            }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            request.Headers.Add("x-api-key", api_key);
            request.Headers.Add("anthropic-version", "2023-06-01");

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);

            return doc.RootElement
                      .GetProperty("content")[0]
                      .GetProperty("text")
                      .GetString() ?? "";
        }
    }
}
