namespace heh1488.forms
{
    partial class editPart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox7 = new TextBox();
            label8 = new Label();
            button1 = new Button();
            textBox6 = new TextBox();
            label7 = new Label();
            textBox5 = new TextBox();
            label6 = new Label();
            textBox4 = new TextBox();
            label5 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // textBox7
            // 
            textBox7.Location = new Point(101, 38);
            textBox7.MaxLength = 60;
            textBox7.Name = "textBox7";
            textBox7.PlaceholderText = "-=6reCH4=-";
            textBox7.Size = new Size(168, 23);
            textBox7.TabIndex = 33;
            textBox7.KeyPress += textBox7_KeyPress;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(37, 41);
            label8.Name = "label8";
            label8.Size = new Size(58, 15);
            label8.TabIndex = 32;
            label8.Text = "Фамилия";
            // 
            // button1
            // 
            button1.Location = new Point(12, 249);
            button1.Name = "button1";
            button1.Size = new Size(255, 23);
            button1.TabIndex = 31;
            button1.Text = "Изменить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(101, 212);
            textBox6.MaxLength = 4;
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(168, 23);
            textBox6.TabIndex = 30;
            textBox6.KeyPress += textBox6_KeyPress;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(44, 215);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 29;
            label7.Text = "рейтинг";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(101, 183);
            textBox5.MaxLength = 11;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(168, 23);
            textBox5.TabIndex = 28;
            textBox5.KeyPress += textBox5_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(61, 186);
            label6.Name = "label6";
            label6.Size = new Size(34, 15);
            label6.TabIndex = 27;
            label6.Text = "ИНН";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(101, 154);
            textBox4.MaxLength = 100;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(168, 23);
            textBox4.TabIndex = 26;
            textBox4.KeyPress += textBox4_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 157);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 25;
            label5.Text = "Юр. адрес";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(101, 125);
            textBox3.MaxLength = 16;
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "+7 (999) 888 77-66";
            textBox3.Size = new Size(168, 23);
            textBox3.TabIndex = 24;
            textBox3.KeyPress += textBox3_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 128);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 23;
            label4.Text = "Телефон";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(101, 96);
            textBox2.MaxLength = 60;
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "example@gmail.com";
            textBox2.Size = new Size(168, 23);
            textBox2.TabIndex = 22;
            textBox2.KeyPress += textBox2_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 99);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 21;
            label3.Text = "Почта";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(101, 67);
            textBox1.MaxLength = 60;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "PR0_IV4NCH1K";
            textBox1.Size = new Size(168, 23);
            textBox1.TabIndex = 20;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 70);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 19;
            label2.Text = "Имя";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 18;
            label1.Text = "Тип Партнёра";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Производитель какашэк", "Поставщик какашэк", "Реализатор какашэк" });
            comboBox1.Location = new Point(101, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(168, 23);
            comboBox1.TabIndex = 17;
            // 
            // editPart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(275, 286);
            Controls.Add(textBox7);
            Controls.Add(label8);
            Controls.Add(button1);
            Controls.Add(textBox6);
            Controls.Add(label7);
            Controls.Add(textBox5);
            Controls.Add(label6);
            Controls.Add(textBox4);
            Controls.Add(label5);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Name = "editPart";
            Text = "editPart";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox7;
        private Label label8;
        private Button button1;
        private TextBox textBox6;
        private Label label7;
        private TextBox textBox5;
        private Label label6;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private ComboBox comboBox1;
    }
}