namespace WindowsFormsApp12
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
            this.btnEnter = new System.Windows.Forms.Button();
            this.chbmilk = new System.Windows.Forms.CheckBox();
            this.chbmango = new System.Windows.Forms.CheckBox();
            this.chbbutter = new System.Windows.Forms.CheckBox();
            this.chbjelly = new System.Windows.Forms.CheckBox();
            this.chbcarrot = new System.Windows.Forms.CheckBox();
            this.lblproducts = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.rbnMessage = new System.Windows.Forms.RadioButton();
            this.rbnText = new System.Windows.Forms.RadioButton();
            this.lblorder = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEnter
            // 
            this.btnEnter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEnter.Location = new System.Drawing.Point(353, 304);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(75, 45);
            this.btnEnter.TabIndex = 0;
            this.btnEnter.Text = "Ввод";
            this.btnEnter.UseVisualStyleBackColor = true;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // 
            // chbmilk
            // 
            this.chbmilk.AutoSize = true;
            this.chbmilk.Location = new System.Drawing.Point(104, 200);
            this.chbmilk.Name = "chbmilk";
            this.chbmilk.Size = new System.Drawing.Size(68, 17);
            this.chbmilk.TabIndex = 1;
            this.chbmilk.Text = "Молоко ";
            this.chbmilk.UseVisualStyleBackColor = true;
            this.chbmilk.CheckedChanged += new System.EventHandler(this.chbMilk_CheckedChanged);
            // 
            // chbmango
            // 
            this.chbmango.AutoSize = true;
            this.chbmango.Location = new System.Drawing.Point(104, 108);
            this.chbmango.Name = "chbmango";
            this.chbmango.Size = new System.Drawing.Size(58, 17);
            this.chbmango.TabIndex = 2;
            this.chbmango.Text = "Манго";
            this.chbmango.UseVisualStyleBackColor = true;
            // 
            // chbbutter
            // 
            this.chbbutter.AutoSize = true;
            this.chbbutter.Location = new System.Drawing.Point(104, 131);
            this.chbbutter.Name = "chbbutter";
            this.chbbutter.Size = new System.Drawing.Size(59, 17);
            this.chbbutter.TabIndex = 3;
            this.chbbutter.Text = "Масло";
            this.chbbutter.UseVisualStyleBackColor = true;
            // 
            // chbjelly
            // 
            this.chbjelly.AutoSize = true;
            this.chbjelly.Location = new System.Drawing.Point(104, 154);
            this.chbjelly.Name = "chbjelly";
            this.chbjelly.Size = new System.Drawing.Size(63, 17);
            this.chbjelly.TabIndex = 4;
            this.chbjelly.Text = "Кисель";
            this.chbjelly.UseVisualStyleBackColor = true;
            // 
            // chbcarrot
            // 
            this.chbcarrot.AutoSize = true;
            this.chbcarrot.Location = new System.Drawing.Point(104, 177);
            this.chbcarrot.Name = "chbcarrot";
            this.chbcarrot.Size = new System.Drawing.Size(71, 17);
            this.chbcarrot.TabIndex = 5;
            this.chbcarrot.Text = "Морковь";
            this.chbcarrot.UseVisualStyleBackColor = true;
            // 
            // lblproducts
            // 
            this.lblproducts.AutoSize = true;
            this.lblproducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblproducts.Location = new System.Drawing.Point(78, 27);
            this.lblproducts.Name = "lblproducts";
            this.lblproducts.Size = new System.Drawing.Size(245, 55);
            this.lblproducts.TabIndex = 6;
            this.lblproducts.Text = "Продукты";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(481, 27);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(254, 55);
            this.lblResult.TabIndex = 7;
            this.lblResult.Text = "Результат";
            this.lblResult.Click += new System.EventHandler(this.label1_Click);
            // 
            // rbnMessage
            // 
            this.rbnMessage.AutoSize = true;
            this.rbnMessage.Location = new System.Drawing.Point(491, 108);
            this.rbnMessage.Name = "rbnMessage";
            this.rbnMessage.Size = new System.Drawing.Size(83, 17);
            this.rbnMessage.TabIndex = 8;
            this.rbnMessage.TabStop = true;
            this.rbnMessage.Text = "Сообщение";
            this.rbnMessage.UseVisualStyleBackColor = true;
            // 
            // rbnText
            // 
            this.rbnText.AutoSize = true;
            this.rbnText.Location = new System.Drawing.Point(650, 108);
            this.rbnText.Name = "rbnText";
            this.rbnText.Size = new System.Drawing.Size(55, 17);
            this.rbnText.TabIndex = 9;
            this.rbnText.TabStop = true;
            this.rbnText.Text = "Текст";
            this.rbnText.UseVisualStyleBackColor = true;
            // 
            // lblorder
            // 
            this.lblorder.AutoSize = true;
            this.lblorder.Location = new System.Drawing.Point(581, 158);
            this.lblorder.Name = "lblorder";
            this.lblorder.Size = new System.Drawing.Size(7, 26);
            this.lblorder.TabIndex = 10;
            this.lblorder.Text = "\r\n\r\n";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblorder);
            this.Controls.Add(this.rbnText);
            this.Controls.Add(this.rbnMessage);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblproducts);
            this.Controls.Add(this.chbcarrot);
            this.Controls.Add(this.chbjelly);
            this.Controls.Add(this.chbbutter);
            this.Controls.Add(this.chbmango);
            this.Controls.Add(this.chbmilk);
            this.Controls.Add(this.btnEnter);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.CheckBox chbmilk;
        private System.Windows.Forms.CheckBox chbmango;
        private System.Windows.Forms.CheckBox chbbutter;
        private System.Windows.Forms.CheckBox chbjelly;
        private System.Windows.Forms.CheckBox chbcarrot;
        private System.Windows.Forms.Label lblproducts;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.RadioButton rbnMessage;
        private System.Windows.Forms.RadioButton rbnText;
        private System.Windows.Forms.Label lblorder;
    }
}

