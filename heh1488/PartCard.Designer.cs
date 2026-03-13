namespace heh1488
{
    partial class PartCard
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            typeNname = new Label();
            whocares = new Label();
            phone = new Label();
            constText = new Label();
            rate = new Label();
            procent = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // typeNname
            // 
            typeNname.AutoSize = true;
            typeNname.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            typeNname.Location = new Point(22, 17);
            typeNname.Name = "typeNname";
            typeNname.Size = new Size(0, 32);
            typeNname.TabIndex = 0;
            // 
            // whocares
            // 
            whocares.AutoSize = true;
            whocares.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            whocares.Location = new Point(22, 60);
            whocares.Name = "whocares";
            whocares.Size = new Size(0, 21);
            whocares.TabIndex = 1;
            // 
            // phone
            // 
            phone.AutoSize = true;
            phone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            phone.Location = new Point(22, 91);
            phone.Name = "phone";
            phone.Size = new Size(0, 21);
            phone.TabIndex = 2;
            // 
            // constText
            // 
            constText.AutoSize = true;
            constText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            constText.Location = new Point(22, 123);
            constText.Name = "constText";
            constText.Size = new Size(70, 21);
            constText.TabIndex = 3;
            constText.Text = "Рейтинг:";
            // 
            // rate
            // 
            rate.AutoSize = true;
            rate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            rate.Location = new Point(98, 123);
            rate.Name = "rate";
            rate.Size = new Size(0, 21);
            rate.TabIndex = 4;
            // 
            // procent
            // 
            procent.AutoSize = true;
            procent.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            procent.Location = new Point(567, 17);
            procent.Name = "procent";
            procent.Size = new Size(54, 32);
            procent.TabIndex = 5;
            procent.Text = "0 %";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(22, 60);
            label1.Name = "label1";
            label1.Size = new Size(80, 21);
            label1.TabIndex = 6;
            label1.Text = "Директор";
            // 
            // PartCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(procent);
            Controls.Add(rate);
            Controls.Add(constText);
            Controls.Add(phone);
            Controls.Add(whocares);
            Controls.Add(typeNname);
            Name = "PartCard";
            Size = new Size(695, 167);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label typeNname;
        public Label whocares;
        public Label phone;
        public Label constText;
        public Label rate;
        public Label procent;
        public Label label1;
    }
}
