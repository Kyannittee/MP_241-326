using libConsoleUtils;
using LibPasswordGenerator;
using System.IO.Pipelines;
using System.Security.Cryptography;

namespace FormPasswordGenerator
{
    public partial class Form1 : Form
    {
        private CharsetConfig _charsetConfig = CharsetConfig.Default;
        private readonly int _length = PasswordGenerator.DefaultLength;

        public Form1()
        {
            InitializeComponent();

            ApplyCharsetConfig(CharsetConfig.Default);

            edLength.Minimum = PasswordGenerator.MinLength; //тут писать
            edLength.Maximum = PasswordGenerator.MaxLength;
            edLength.Value = PasswordGenerator.DefaultLength;

            edCount.Minimum = PasswordGenerator.MinCount; //тут писать
            edCount.Maximum = PasswordGenerator.MaxCount;
            edCount.Value = PasswordGenerator.DefaultCount;

            btnGenerate.Click += BuPasswordGenerator_Click;

            btnDefault.Click += (s, e) => ApplyCharsetConfig(CharsetConfig.Default); 
            btnLetters.Click += (s, e) => ApplyCharsetConfig(CharsetConfig.LettersOnly);
            btnDigits.Click += (s, e) => ApplyCharsetConfig(CharsetConfig.DigitsOnly);

            btnCopyOne.Click += (s, e) => Clipboard.SetText(edResult.Lines[RandomNumberGenerator.GetInt32(edResult.Lines.Length)]);
            btnCopyAll.Click += (s, e) => Clipboard.SetText(edResult.Text);
        }
        
        private void ApplyCharsetConfig(CharsetConfig charsetConfig)
        {
            ckLower.Checked = charsetConfig.UseLower;
            ckUpper.Checked = charsetConfig.UseUpper; // тут менять
            ckDigits.Checked = charsetConfig.UseDigits;
            ckSpecial.Checked = charsetConfig.UseSpecial;
            ckSimilar.Checked = charsetConfig.UseSimilar;
        }

        private CharsetConfig BuildCharsetConfig()
        {
            return CharsetConfig.Default with
            {
                UseLower = ckLower.Checked,
                UseUpper = ckUpper.Checked,
                UseDigits = ckDigits.Checked,
                UseSpecial = ckSpecial.Checked,
                UseSimilar = ckSimilar.Checked,
            };
        }

        private void BuPasswordGenerator_Click(object? sender, EventArgs e)
        {
            if (!ValidateControl()) return;

            var passwords = PasswordGenerator.GeneratorMany(
                Convert.ToInt32(edCount.Value),
                Convert.ToInt32(edLength.Value),
                BuildCharsetConfig()
                );

            edResult.Text = string.Join(Environment.NewLine, passwords);
        }

        private bool ValidateControl()
        {
            if (ckLower.Checked || ckUpper.Checked || ckDigits.Checked || ckSpecial.Checked)
                return true;

            MessageBox.Show(
                this,
                "Выберите хотя бы 1 набор символов",
                "Настройки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ckLower.Focus();
            return false;
        }
    }
}
