namespace Email_validation
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.buttonCheckEmail = new System.Windows.Forms.Button();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonCheckDomain = new System.Windows.Forms.Button();
            this.AboutForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxEmail.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBoxEmail.Location = new System.Drawing.Point(12, 12);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(270, 28);
            this.textBoxEmail.TabIndex = 0;
            this.textBoxEmail.Text = "Введите почту или домен";
            this.textBoxEmail.TextChanged += new System.EventHandler(this.textBoxEmail_TextChanged);
            // 
            // buttonCheckEmail
            // 
            this.buttonCheckEmail.Location = new System.Drawing.Point(150, 66);
            this.buttonCheckEmail.Name = "buttonCheckEmail";
            this.buttonCheckEmail.Size = new System.Drawing.Size(132, 52);
            this.buttonCheckEmail.TabIndex = 1;
            this.buttonCheckEmail.Text = "Проверить почту";
            this.buttonCheckEmail.UseVisualStyleBackColor = true;
            this.buttonCheckEmail.Click += new System.EventHandler(this.buttonCheckEmail_Click);
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(12, 124);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.Size = new System.Drawing.Size(270, 105);
            this.textBoxResult.TabIndex = 2;
            // 
            // buttonCheckDomain
            // 
            this.buttonCheckDomain.Location = new System.Drawing.Point(12, 66);
            this.buttonCheckDomain.Name = "buttonCheckDomain";
            this.buttonCheckDomain.Size = new System.Drawing.Size(132, 52);
            this.buttonCheckDomain.TabIndex = 4;
            this.buttonCheckDomain.Text = "Проверить домен";
            this.buttonCheckDomain.UseVisualStyleBackColor = true;
            this.buttonCheckDomain.Click += new System.EventHandler(this.buttonCheckDomain_Click);
            // 
            // AboutForm
            // 
            this.AboutForm.Location = new System.Drawing.Point(80, 235);
            this.AboutForm.Name = "AboutForm";
            this.AboutForm.Size = new System.Drawing.Size(127, 23);
            this.AboutForm.TabIndex = 5;
            this.AboutForm.Text = "О программе";
            this.AboutForm.UseVisualStyleBackColor = true;
            this.AboutForm.Click += new System.EventHandler(this.AboutForm_Click);
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(297, 267);
            this.Controls.Add(this.AboutForm);
            this.Controls.Add(this.buttonCheckDomain);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.buttonCheckEmail);
            this.Controls.Add(this.textBoxEmail);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Checker";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Button buttonCheckEmail;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonCheckDomain;
        private System.Windows.Forms.Button AboutForm;
    }
}

