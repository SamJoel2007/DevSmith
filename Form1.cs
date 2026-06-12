namespace DevSmith
{
    public partial class DevSmith : Form
    {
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

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please fill the required field");
            } else
            {
                richTextBox1.Text = "Please wait we are processing your request...";
            }

        }
    }
}
