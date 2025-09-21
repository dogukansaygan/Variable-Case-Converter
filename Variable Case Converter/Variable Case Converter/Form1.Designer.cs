namespace Variable_Case_Converter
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
            richTextBox1 = new RichTextBox();
            Save = new Button();
            CamelCase = new Button();
            PascalCase = new Button();
            SnakeCase = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(37, 42, 47);
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.ForeColor = Color.White;
            richTextBox1.Location = new Point(12, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(783, 459);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // Save
            // 
            Save.BackColor = Color.FromArgb(37, 42, 47);
            Save.FlatAppearance.BorderSize = 0;
            Save.FlatStyle = FlatStyle.Flat;
            Save.ForeColor = Color.White;
            Save.Location = new Point(658, 482);
            Save.Name = "Save";
            Save.Size = new Size(137, 46);
            Save.TabIndex = 1;
            Save.Text = "Save";
            Save.UseVisualStyleBackColor = false;
            Save.Click += Save_Click;
            // 
            // CamelCase
            // 
            CamelCase.BackColor = Color.FromArgb(37, 42, 47);
            CamelCase.FlatAppearance.BorderSize = 0;
            CamelCase.FlatStyle = FlatStyle.Flat;
            CamelCase.ForeColor = Color.White;
            CamelCase.Location = new Point(515, 482);
            CamelCase.Name = "CamelCase";
            CamelCase.Size = new Size(137, 46);
            CamelCase.TabIndex = 2;
            CamelCase.Text = "camelCase";
            CamelCase.UseVisualStyleBackColor = false;
            CamelCase.Click += CamelCase_Click;
            // 
            // PascalCase
            // 
            PascalCase.BackColor = Color.FromArgb(37, 42, 47);
            PascalCase.FlatAppearance.BorderSize = 0;
            PascalCase.FlatStyle = FlatStyle.Flat;
            PascalCase.ForeColor = Color.White;
            PascalCase.Location = new Point(372, 482);
            PascalCase.Name = "PascalCase";
            PascalCase.Size = new Size(137, 46);
            PascalCase.TabIndex = 3;
            PascalCase.Text = "PascalCase";
            PascalCase.UseVisualStyleBackColor = false;
            PascalCase.Click += PascalCase_Click;
            // 
            // SnakeCase
            // 
            SnakeCase.BackColor = Color.FromArgb(37, 42, 47);
            SnakeCase.FlatAppearance.BorderSize = 0;
            SnakeCase.FlatStyle = FlatStyle.Flat;
            SnakeCase.ForeColor = Color.White;
            SnakeCase.Location = new Point(229, 482);
            SnakeCase.Name = "SnakeCase";
            SnakeCase.Size = new Size(137, 46);
            SnakeCase.TabIndex = 4;
            SnakeCase.Text = "snake_case";
            SnakeCase.UseVisualStyleBackColor = false;
            SnakeCase.Click += SnakeCase_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 7F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 510);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 5;
            label1.Text = "By Doğukan Sayğan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 485);
            label2.Name = "label2";
            label2.Size = new Size(198, 20);
            label2.TabIndex = 6;
            label2.Text = "Variable Case Converter V1.0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 15, 17);
            ClientSize = new Size(807, 540);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(SnakeCase);
            Controls.Add(PascalCase);
            Controls.Add(CamelCase);
            Controls.Add(Save);
            Controls.Add(richTextBox1);
            MaximumSize = new Size(825, 587);
            MinimumSize = new Size(825, 587);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Variable Case Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private Button Save;
        private Button CamelCase;
        private Button PascalCase;
        private Button SnakeCase;
        private Label label1;
        private Label label2;
    }
}
