namespace SecurityApp.UI
{
    partial class CalloutForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            apartmentLabel = new Label();
            apartmentBox = new ComboBox();
            crewLabel = new Label();
            crewBox = new ComboBox();
            calledAtLabel = new Label();
            calledAtPicker = new DateTimePicker();
            okButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // apartmentLabel
            // 
            apartmentLabel.Name = "apartmentLabel";
            apartmentLabel.AutoSize = true;
            apartmentLabel.Location = new Point(16, 21);
            apartmentLabel.Text = "Квартира";
            // 
            // apartmentBox
            // 
            apartmentBox.Name = "apartmentBox";
            apartmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
            apartmentBox.Location = new Point(150, 18);
            apartmentBox.Size = new Size(270, 23);
            apartmentBox.TabIndex = 1;
            // 
            // crewLabel
            // 
            crewLabel.Name = "crewLabel";
            crewLabel.AutoSize = true;
            crewLabel.Location = new Point(16, 59);
            crewLabel.Text = "Экипаж";
            // 
            // crewBox
            // 
            crewBox.Name = "crewBox";
            crewBox.DropDownStyle = ComboBoxStyle.DropDownList;
            crewBox.Location = new Point(150, 56);
            crewBox.Size = new Size(270, 23);
            crewBox.TabIndex = 2;
            // 
            // calledAtLabel
            // 
            calledAtLabel.Name = "calledAtLabel";
            calledAtLabel.AutoSize = true;
            calledAtLabel.Location = new Point(16, 97);
            calledAtLabel.Text = "Дата и время вызова";
            // 
            // calledAtPicker
            // 
            calledAtPicker.Name = "calledAtPicker";
            calledAtPicker.CustomFormat = "dd.MM.yyyy HH:mm";
            calledAtPicker.Format = DateTimePickerFormat.Custom;
            calledAtPicker.Location = new Point(150, 94);
            calledAtPicker.Size = new Size(160, 23);
            calledAtPicker.TabIndex = 3;
            // 
            // okButton
            // 
            okButton.Name = "okButton";
            okButton.Location = new Point(208, 143);
            okButton.Size = new Size(110, 28);
            okButton.TabIndex = 4;
            okButton.Text = "Добавить";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Name = "cancelButton";
            cancelButton.Location = new Point(324, 143);
            cancelButton.Size = new Size(100, 28);
            cancelButton.TabIndex = 5;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // CalloutForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(440, 185);
            Controls.Add(apartmentLabel);
            Controls.Add(apartmentBox);
            Controls.Add(crewLabel);
            Controls.Add(crewBox);
            Controls.Add(calledAtLabel);
            Controls.Add(calledAtPicker);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CalloutForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Регистрация выезда";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label apartmentLabel;
        private ComboBox apartmentBox;
        private Label crewLabel;
        private ComboBox crewBox;
        private Label calledAtLabel;
        private DateTimePicker calledAtPicker;
        private Button okButton;
        private Button cancelButton;
    }
}
