namespace heh1488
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
            menuStrip1 = new MenuStrip();
            действиеСКакашкэToolStripMenuItem = new ToolStripMenuItem();
            добавитьКакашкэToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.Items.AddRange(new ToolStripItem[] { действиеСКакашкэToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(59, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // действиеСКакашкэToolStripMenuItem
            // 
            действиеСКакашкэToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добавитьКакашкэToolStripMenuItem });
            действиеСКакашкэToolStripMenuItem.Name = "действиеСКакашкэToolStripMenuItem";
            действиеСКакашкэToolStripMenuItem.Size = new Size(51, 20);
            действиеСКакашкэToolStripMenuItem.Text = "меню";
            // 
            // добавитьКакашкэToolStripMenuItem
            // 
            добавитьКакашкэToolStripMenuItem.Name = "добавитьКакашкэToolStripMenuItem";
            добавитьКакашкэToolStripMenuItem.Size = new Size(171, 22);
            добавитьКакашкэToolStripMenuItem.Text = "добавить клиента";
            добавитьКакашкэToolStripMenuItem.Click += добавитьКакашкэToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.AutoSize = true;
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 427);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(764, 354);
            dataGridView1.TabIndex = 5;
            dataGridView1.KeyDown += dataGridView1_KeyDown;
            // 
            // button1
            // 
            button1.Location = new Point(6, 382);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "партнёры";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem действиеСКакашкэToolStripMenuItem;
        private ToolStripMenuItem добавитьКакашкэToolStripMenuItem;
        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private Button button1;
    }
}
