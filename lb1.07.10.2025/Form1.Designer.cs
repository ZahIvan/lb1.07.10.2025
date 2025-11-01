namespace lb1._07._10._2025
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
            this.btnTuesday = new System.Windows.Forms.Button();
            this.btnThursday = new System.Windows.Forms.Button();
            this.btnSaturday = new System.Windows.Forms.Button();
            this.txtWorkoutPlan = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEquipment = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnTuesday
            // 
            this.btnTuesday.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnTuesday.Location = new System.Drawing.Point(50, 80);
            this.btnTuesday.Name = "btnTuesday";
            this.btnTuesday.Size = new System.Drawing.Size(200, 50);
            this.btnTuesday.TabIndex = 0;
            this.btnTuesday.Text = "ВТОРНИК - НОГИ";
            this.btnTuesday.UseVisualStyleBackColor = true;
            this.btnTuesday.Click += new System.EventHandler(this.btnTuesday_Click);
            // 
            // btnThursday
            // 
            this.btnThursday.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnThursday.Location = new System.Drawing.Point(50, 150);
            this.btnThursday.Name = "btnThursday";
            this.btnThursday.Size = new System.Drawing.Size(200, 50);
            this.btnThursday.TabIndex = 1;
            this.btnThursday.Text = "ЧЕТВЕРГ - СПИНА";
            this.btnThursday.UseVisualStyleBackColor = true;
            this.btnThursday.Click += new System.EventHandler(this.btnThursday_Click);
            // 
            // btnSaturday
            // 
            this.btnSaturday.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaturday.Location = new System.Drawing.Point(50, 220);
            this.btnSaturday.Name = "btnSaturday";
            this.btnSaturday.Size = new System.Drawing.Size(200, 50);
            this.btnSaturday.TabIndex = 2;
            this.btnSaturday.Text = "СУББОТА - ГРУДЬ+РУКИ";
            this.btnSaturday.UseVisualStyleBackColor = true;
            this.btnSaturday.Click += new System.EventHandler(this.btnSaturday_Click);
            // 
            // txtWorkoutPlan
            // 
            this.txtWorkoutPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtWorkoutPlan.Location = new System.Drawing.Point(280, 80);
            this.txtWorkoutPlan.Multiline = true;
            this.txtWorkoutPlan.Name = "txtWorkoutPlan";
            this.txtWorkoutPlan.ReadOnly = true;
            this.txtWorkoutPlan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtWorkoutPlan.Size = new System.Drawing.Size(500, 350);
            this.txtWorkoutPlan.TabIndex = 3;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(280, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 29);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "ПЛАН ТРЕНИРОВОК";
            // 
            // lblEquipment
            // 
            this.lblEquipment.AutoSize = true;
            this.lblEquipment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblEquipment.Location = new System.Drawing.Point(50, 300);
            this.lblEquipment.Name = "lblEquipment";
            this.lblEquipment.Size = new System.Drawing.Size(200, 130);
            this.lblEquipment.TabIndex = 5;
            this.lblEquipment.Text = "ИНВЕНТАРЬ:\r\n• Гантели (до 20кг каждая)\r\n• Штанга (из гантелей)\r\n• Турник\r\n\r\nЦЕЛЬ:\r\n• Набор мышечной массы\r\n• ЗОЖ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.lblEquipment);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtWorkoutPlan);
            this.Controls.Add(this.btnSaturday);
            this.Controls.Add(this.btnThursday);
            this.Controls.Add(this.btnTuesday);
            this.Name = "Form1";
            this.Text = "Планировщик тренировок";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTuesday;
        private System.Windows.Forms.Button btnThursday;
        private System.Windows.Forms.Button btnSaturday;
        private System.Windows.Forms.TextBox txtWorkoutPlan;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEquipment;
    }
}

