using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Variable_Case_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string ToSnakeCase(string Name)
        {
            string S1 = Regex.Replace(Name, "(.)([A-Z][a-z]+)", "$1_$2");
            return Regex.Replace(S1, "([a-z0-9])([A-Z])", "$1_$2").ToLower();
        }
        private string ToPascalCase(string Name)
        {
            string[] parts = Name.Split('_');
            for (int İ = 0; İ < parts.Length; İ++)
                parts[İ] = char.ToUpper(parts[İ][0]) + parts[İ].Substring(1);
            return string.Join("", parts);
        }
        private string ToCamelCase(string Name)
        {
            string Pascal = ToPascalCase(Name);
            return char.ToLower(Pascal[0]) + Pascal.Substring(1);
        }

        private Regex varPattern = new Regex(@"\b(?:int|float|double|string|var|bool|decimal|char)\s+([A-Za-z_][A-Za-z0-9_]*)\b");

        private void SnakeCase_Click(object sender, EventArgs e)
        {
            ConvertVariables(ToSnakeCase);
        }

        private void PascalCase_Click(object sender, EventArgs e)
        {
            ConvertVariables(ToPascalCase);
        }

        private void CamelCase_Click(object sender, EventArgs e)
        {
            ConvertVariables(ToCamelCase);
        }

        private void ConvertVariables(Func<string, string> converter)
        {
            string Code = richTextBox1.Text;
            var Matches = varPattern.Matches(Code);
            foreach (Match match in Matches)
            {
                string OldVar = match.Groups[1].Value;
                string NewVar = converter(OldVar);
                if (OldVar != NewVar)
                    Code = Regex.Replace(Code, $@"\b{OldVar}\b", NewVar);
            }
            richTextBox1.Text = Code;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "C# Files|*.cs";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, richTextBox1.Text);
                MessageBox.Show("Dosya kaydedildi!");
            }
        }
    }
}