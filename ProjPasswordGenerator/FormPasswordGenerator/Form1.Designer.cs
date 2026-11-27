namespace FormPasswordGenerator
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
            label1 = new Label();
            ckLower = new CheckBox();
            ckUpper = new CheckBox();
            ckDigits = new CheckBox();
            ckSpecial = new CheckBox();
            label2 = new Label();
            label3 = new Label();
            edLength = new NumericUpDown();
            edCount = new NumericUpDown();
            edResult = new TextBox();
            btnGenerate = new Button();
            btnCopyOne = new Button();
            btnCopyAll = new Button();
            ckSimilar = new CheckBox();
            btnDefault = new Button();
            btnLetters = new Button();
            btnDigits = new Button();
            ((System.ComponentModel.ISupportInitialize)edLength).BeginInit();
            ((System.ComponentModel.ISupportInitialize)edCount).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(73, 27);
            label1.Name = "label1";
            label1.Size = new Size(179, 28);
            label1.TabIndex = 0;
            label1.Text = "Набор символов";
            // 
            // ckLower
            // 
            ckLower.AutoSize = true;
            ckLower.Location = new Point(25, 63);
            ckLower.Name = "ckLower";
            ckLower.Size = new Size(246, 24);
            ckLower.TabIndex = 1;
            ckLower.Text = "Использовать строчные буквы";
            ckLower.UseVisualStyleBackColor = true;
            // 
            // ckUpper
            // 
            ckUpper.AutoSize = true;
            ckUpper.Location = new Point(25, 93);
            ckUpper.Name = "ckUpper";
            ckUpper.Size = new Size(252, 24);
            ckUpper.TabIndex = 2;
            ckUpper.Text = "Использовать заглавные буквы";
            ckUpper.UseVisualStyleBackColor = true;
            // 
            // ckDigits
            // 
            ckDigits.AutoSize = true;
            ckDigits.Location = new Point(25, 123);
            ckDigits.Name = "ckDigits";
            ckDigits.Size = new Size(181, 24);
            ckDigits.TabIndex = 3;
            ckDigits.Text = "Использовать цифры";
            ckDigits.UseVisualStyleBackColor = true;
            // 
            // ckSpecial
            // 
            ckSpecial.AutoSize = true;
            ckSpecial.Location = new Point(25, 153);
            ckSpecial.Name = "ckSpecial";
            ckSpecial.Size = new Size(294, 24);
            ckSpecial.TabIndex = 4;
            ckSpecial.Text = "Использовать специальные символы";
            ckSpecial.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 392);
            label2.Name = "label2";
            label2.Size = new Size(108, 20);
            label2.TabIndex = 5;
            label2.Text = "Длина пароля";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 436);
            label3.Name = "label3";
            label3.Size = new Size(154, 20);
            label3.TabIndex = 6;
            label3.Text = "Количество паролей";
            // 
            // edLength
            // 
            edLength.Location = new Point(185, 390);
            edLength.Name = "edLength";
            edLength.Size = new Size(150, 27);
            edLength.TabIndex = 7;
            // 
            // edCount
            // 
            edCount.Location = new Point(185, 434);
            edCount.Name = "edCount";
            edCount.Size = new Size(150, 27);
            edCount.TabIndex = 8;
            // 
            // edResult
            // 
            edResult.Font = new Font("Segoe UI", 12F);
            edResult.Location = new Point(381, 27);
            edResult.Multiline = true;
            edResult.Name = "edResult";
            edResult.Size = new Size(381, 256);
            edResult.TabIndex = 9;
            edResult.Text = "<Password>";
            // 
            // btnGenerate
            // 
            btnGenerate.Font = new Font("Segoe UI", 12F);
            btnGenerate.Location = new Point(73, 485);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(204, 63);
            btnGenerate.TabIndex = 10;
            btnGenerate.Text = "Сгенерировать";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // btnCopyOne
            // 
            btnCopyOne.Font = new Font("Segoe UI", 12F);
            btnCopyOne.Location = new Point(381, 310);
            btnCopyOne.Name = "btnCopyOne";
            btnCopyOne.Size = new Size(381, 40);
            btnCopyOne.TabIndex = 11;
            btnCopyOne.Text = "Копировать один случайный пароль";
            btnCopyOne.UseVisualStyleBackColor = true;
            // 
            // btnCopyAll
            // 
            btnCopyAll.Font = new Font("Segoe UI", 12F);
            btnCopyAll.Location = new Point(381, 361);
            btnCopyAll.Name = "btnCopyAll";
            btnCopyAll.Size = new Size(381, 40);
            btnCopyAll.TabIndex = 12;
            btnCopyAll.Text = "Копировать все пароли";
            btnCopyAll.UseVisualStyleBackColor = true;
            // 
            // ckSimilar
            // 
            ckSimilar.AutoSize = true;
            ckSimilar.Location = new Point(23, 183);
            ckSimilar.Name = "ckSimilar";
            ckSimilar.Size = new Size(239, 24);
            ckSimilar.TabIndex = 13;
            ckSimilar.Text = "Разрешить похожие символы";
            ckSimilar.UseVisualStyleBackColor = true;
            // 
            // btnDefault
            // 
            btnDefault.Location = new Point(24, 240);
            btnDefault.Name = "btnDefault";
            btnDefault.Size = new Size(94, 29);
            btnDefault.TabIndex = 14;
            btnDefault.Text = "defaut";
            btnDefault.UseVisualStyleBackColor = true;
            // 
            // btnLetters
            // 
            btnLetters.Location = new Point(177, 240);
            btnLetters.Name = "btnLetters";
            btnLetters.Size = new Size(94, 29);
            btnLetters.TabIndex = 15;
            btnLetters.Text = "letters";
            btnLetters.UseVisualStyleBackColor = true;
            // 
            // btnDigits
            // 
            btnDigits.Location = new Point(112, 299);
            btnDigits.Name = "btnDigits";
            btnDigits.Size = new Size(94, 29);
            btnDigits.TabIndex = 16;
            btnDigits.Text = "digits";
            btnDigits.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 615);
            Controls.Add(btnDigits);
            Controls.Add(btnLetters);
            Controls.Add(btnDefault);
            Controls.Add(ckSimilar);
            Controls.Add(btnCopyAll);
            Controls.Add(btnCopyOne);
            Controls.Add(btnGenerate);
            Controls.Add(edResult);
            Controls.Add(edCount);
            Controls.Add(edLength);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(ckSpecial);
            Controls.Add(ckDigits);
            Controls.Add(ckUpper);
            Controls.Add(ckLower);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)edLength).EndInit();
            ((System.ComponentModel.ISupportInitialize)edCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private CheckBox ckLower;
        private CheckBox ckUpper;
        private CheckBox ckDigits;
        private CheckBox ckSpecial;
        private Label label2;
        private Label label3;
        private NumericUpDown edLength;
        private NumericUpDown edCount;
        private TextBox edResult;
        private Button btnGenerate;
        private Button btnCopyOne;
        private Button btnCopyAll;
        private CheckBox ckSimilar;
        private Button btnDefault;
        private Button btnLetters;
        private Button btnDigits;
    }
}
