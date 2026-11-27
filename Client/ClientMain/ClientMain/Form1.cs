using System.Net.Sockets;

namespace ClientMain
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Inital Start before connect
            UI_Guess_Btn.Enabled = false;
            UI_Guess_Num_Track.Enabled = false;
            UI_Current_Mark_Txt.Visible = false;
        }

        private void UI_Guess_Btn_Click(object sender, EventArgs e)
        {

        }

        private void UI_Guess_Num_Track_Scroll(object sender, EventArgs e)
        {
            UI_Current_Mark_Txt.Text = $"Current: {UI_Guess_Num_Track.Value}";
        }
    }
}
