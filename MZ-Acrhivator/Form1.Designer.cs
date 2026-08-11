namespace MZ_Acrhivator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button2 = new Button();
            label1 = new Label();
            textBox2 = new TextBox();
            button1 = new Button();
            textBox1 = new TextBox();
            tabPage2 = new TabPage();
            button3 = new Button();
            label2 = new Label();
            textBox3 = new TextBox();
            button4 = new Button();
            textBox4 = new TextBox();
            folderBrowserDialog1 = new FolderBrowserDialog();
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(-1, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(311, 266);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.ControlDarkDark;
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(303, 238);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            // 
            // button2
            // 
            button2.Font = new Font("Courier New", 12F, FontStyle.Bold);
            button2.Location = new Point(12, 179);
            button2.Name = "button2";
            button2.Size = new Size(282, 26);
            button2.TabIndex = 4;
            button2.Text = "ЗАПАКОВАТЬ!!";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 12F, FontStyle.Bold);
            label1.Location = new Point(9, 86);
            label1.Name = "label1";
            label1.Size = new Size(148, 18);
            label1.TabIndex = 3;
            label1.Text = "Введите пароль";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Courier New", 12F, FontStyle.Bold);
            textBox2.Location = new Point(9, 104);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(285, 26);
            textBox2.TabIndex = 2;
            // 
            // button1
            // 
            button1.Font = new Font("Courier New", 12F, FontStyle.Bold);
            button1.Location = new Point(9, 35);
            button1.Name = "button1";
            button1.Size = new Size(282, 26);
            button1.TabIndex = 1;
            button1.Text = "Выбрать файл";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Courier New", 12F, FontStyle.Bold);
            textBox1.Location = new Point(6, 6);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Выберете файл";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(289, 26);
            textBox1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = SystemColors.ControlDarkDark;
            tabPage2.Controls.Add(button3);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(textBox3);
            tabPage2.Controls.Add(button4);
            tabPage2.Controls.Add(textBox4);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(303, 238);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            // 
            // button3
            // 
            button3.Font = new Font("Courier New", 12F, FontStyle.Bold);
            button3.Location = new Point(11, 179);
            button3.Name = "button3";
            button3.Size = new Size(282, 26);
            button3.TabIndex = 9;
            button3.Text = "РАПАКОВАТЬ!!";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 12F, FontStyle.Bold);
            label2.Location = new Point(8, 86);
            label2.Name = "label2";
            label2.Size = new Size(148, 18);
            label2.TabIndex = 8;
            label2.Text = "Введите пароль";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Courier New", 12F, FontStyle.Bold);
            textBox3.Location = new Point(8, 104);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(285, 26);
            textBox3.TabIndex = 7;
            // 
            // button4
            // 
            button4.Font = new Font("Courier New", 12F, FontStyle.Bold);
            button4.Location = new Point(8, 35);
            button4.Name = "button4";
            button4.Size = new Size(282, 26);
            button4.TabIndex = 6;
            button4.Text = "Выбрать файл";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Courier New", 12F, FontStyle.Bold);
            textBox4.Location = new Point(5, 6);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Выберете файл";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(289, 26);
            textBox4.TabIndex = 5;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(309, 267);
            Controls.Add(tabControl1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "MZ-Acrhivator";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button button1;
        private TextBox textBox1;
        private FolderBrowserDialog folderBrowserDialog1;
        private TextBox textBox2;
        private Label label1;
        private Button button2;
        private Button button3;
        private Label label2;
        private TextBox textBox3;
        private Button button4;
        private TextBox textBox4;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
    }
}
