namespace ClientMain
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UI_User_Connect = new Button();
            UI_Guess_Num_Track = new TrackBar();
            UI_Message = new Label();
            UI_Guess_Btn = new Button();
            UI_Min_Mark = new Label();
            UI_Current_Mark_Txt = new Label();
            UI_High_Mark = new Label();
            ((System.ComponentModel.ISupportInitialize)UI_Guess_Num_Track).BeginInit();
            SuspendLayout();
            // 
            // UI_User_Connect
            // 
            UI_User_Connect.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UI_User_Connect.Location = new Point(17, 20);
            UI_User_Connect.Margin = new Padding(4, 5, 4, 5);
            UI_User_Connect.Name = "UI_User_Connect";
            UI_User_Connect.Size = new Size(415, 92);
            UI_User_Connect.TabIndex = 0;
            UI_User_Connect.Text = "Connect";
            UI_User_Connect.UseVisualStyleBackColor = true;
            // 
            // UI_Guess_Num_Track
            // 
            UI_Guess_Num_Track.BackColor = SystemColors.Control;
            UI_Guess_Num_Track.Location = new Point(29, 263);
            UI_Guess_Num_Track.Maximum = 1000;
            UI_Guess_Num_Track.Minimum = 1;
            UI_Guess_Num_Track.Name = "UI_Guess_Num_Track";
            UI_Guess_Num_Track.Size = new Size(1054, 69);
            UI_Guess_Num_Track.TabIndex = 1;
            UI_Guess_Num_Track.TickFrequency = 10;
            UI_Guess_Num_Track.Value = 1;
            UI_Guess_Num_Track.Scroll += UI_Guess_Num_Track_Scroll;
            // 
            // UI_Message
            // 
            UI_Message.AutoSize = true;
            UI_Message.Font = new Font("Source Code Pro", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UI_Message.ForeColor = Color.DarkSlateGray;
            UI_Message.Location = new Point(420, 599);
            UI_Message.Name = "UI_Message";
            UI_Message.Size = new Size(308, 43);
            UI_Message.TabIndex = 2;
            UI_Message.Text = "Connect To Start!";
            // 
            // UI_Guess_Btn
            // 
            UI_Guess_Btn.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UI_Guess_Btn.Location = new Point(444, 443);
            UI_Guess_Btn.Name = "UI_Guess_Btn";
            UI_Guess_Btn.Size = new Size(253, 80);
            UI_Guess_Btn.TabIndex = 3;
            UI_Guess_Btn.Text = "Guess";
            UI_Guess_Btn.UseVisualStyleBackColor = true;
            UI_Guess_Btn.Click += UI_Guess_Btn_Click;
            // 
            // UI_Min_Mark
            // 
            UI_Min_Mark.AutoSize = true;
            UI_Min_Mark.Location = new Point(29, 326);
            UI_Min_Mark.Name = "UI_Min_Mark";
            UI_Min_Mark.Size = new Size(22, 25);
            UI_Min_Mark.TabIndex = 4;
            UI_Min_Mark.Text = "1";
            // 
            // UI_Current_Mark_Txt
            // 
            UI_Current_Mark_Txt.AutoSize = true;
            UI_Current_Mark_Txt.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UI_Current_Mark_Txt.Location = new Point(507, 374);
            UI_Current_Mark_Txt.Name = "UI_Current_Mark_Txt";
            UI_Current_Mark_Txt.Size = new Size(119, 32);
            UI_Current_Mark_Txt.TabIndex = 5;
            UI_Current_Mark_Txt.Text = "Current: 1";
            // 
            // UI_High_Mark
            // 
            UI_High_Mark.AutoSize = true;
            UI_High_Mark.Location = new Point(1041, 326);
            UI_High_Mark.Name = "UI_High_Mark";
            UI_High_Mark.Size = new Size(52, 25);
            UI_High_Mark.TabIndex = 6;
            UI_High_Mark.Text = "1000";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(UI_High_Mark);
            Controls.Add(UI_Current_Mark_Txt);
            Controls.Add(UI_Min_Mark);
            Controls.Add(UI_Guess_Btn);
            Controls.Add(UI_Message);
            Controls.Add(UI_Guess_Num_Track);
            Controls.Add(UI_User_Connect);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)UI_Guess_Num_Track).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button UI_User_Connect;
        private TrackBar UI_Guess_Num_Track;
        private Label UI_Message;
        private Button UI_Guess_Btn;
        private Label UI_Min_Mark;
        private Label UI_Current_Mark_Txt;
        private Label UI_High_Mark;
    }
}
