namespace SecurityApp.UI
{
    partial class ClientForm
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
            fullNameLabel = new Label();
            fullNameBox = new TextBox();
            addressLabel = new Label();
            addressBox = new TextBox();
            phoneLabel = new Label();
            phoneBox = new TextBox();
            seriesLabel = new Label();
            seriesBox = new TextBox();
            numberLabel = new Label();
            numberBox = new TextBox();
            issueDateLabel = new Label();
            issueDatePicker = new DateTimePicker();
            issuedByLabel = new Label();
            issuedByBox = new TextBox();
            okButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // fullNameLabel
            // 
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new Point(16, 21);
            fullNameLabel.Text = "ФИО";
            // 
            // fullNameBox
            // 
            fullNameBox.Name = "fullNameBox";
            fullNameBox.Location = new Point(150, 18);
            fullNameBox.Size = new Size(270, 23);
            fullNameBox.TabIndex = 1;
            // 
            // addressLabel
            // 
            addressLabel.Name = "addressLabel";
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(16, 59);
            addressLabel.Text = "Адрес";
            // 
            // addressBox
            // 
            addressBox.Name = "addressBox";
            addressBox.Location = new Point(150, 56);
            addressBox.Size = new Size(270, 23);
            addressBox.TabIndex = 2;
            // 
            // phoneLabel
            // 
            phoneLabel.Name = "phoneLabel";
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(16, 97);
            phoneLabel.Text = "Телефон";
            // 
            // phoneBox
            // 
            phoneBox.Name = "phoneBox";
            phoneBox.Location = new Point(150, 94);
            phoneBox.Size = new Size(270, 23);
            phoneBox.TabIndex = 3;
            // 
            // seriesLabel
            // 
            seriesLabel.Name = "seriesLabel";
            seriesLabel.AutoSize = true;
            seriesLabel.Location = new Point(16, 135);
            seriesLabel.Text = "Серия паспорта";
            // 
            // seriesBox
            // 
            seriesBox.Name = "seriesBox";
            seriesBox.Location = new Point(150, 132);
            seriesBox.Size = new Size(270, 23);
            seriesBox.TabIndex = 4;
            // 
            // numberLabel
            // 
            numberLabel.Name = "numberLabel";
            numberLabel.AutoSize = true;
            numberLabel.Location = new Point(16, 173);
            numberLabel.Text = "Номер паспорта";
            // 
            // numberBox
            // 
            numberBox.Name = "numberBox";
            numberBox.Location = new Point(150, 170);
            numberBox.Size = new Size(270, 23);
            numberBox.TabIndex = 5;
            // 
            // issueDateLabel
            // 
            issueDateLabel.Name = "issueDateLabel";
            issueDateLabel.AutoSize = true;
            issueDateLabel.Location = new Point(16, 211);
            issueDateLabel.Text = "Дата выдачи";
            // 
            // issueDatePicker
            // 
            issueDatePicker.Name = "issueDatePicker";
            issueDatePicker.Format = DateTimePickerFormat.Short;
            issueDatePicker.Location = new Point(150, 208);
            issueDatePicker.Size = new Size(270, 23);
            issueDatePicker.TabIndex = 6;
            // 
            // issuedByLabel
            // 
            issuedByLabel.Name = "issuedByLabel";
            issuedByLabel.AutoSize = true;
            issuedByLabel.Location = new Point(16, 249);
            issuedByLabel.Text = "Кем выдан";
            // 
            // issuedByBox
            // 
            issuedByBox.Name = "issuedByBox";
            issuedByBox.Location = new Point(150, 246);
            issuedByBox.Size = new Size(270, 23);
            issuedByBox.TabIndex = 7;
            // 
            // okButton
            // 
            okButton.Name = "okButton";
            okButton.Location = new Point(208, 288);
            okButton.Size = new Size(110, 28);
            okButton.TabIndex = 8;
            okButton.Text = "Добавить";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Name = "cancelButton";
            cancelButton.Location = new Point(324, 288);
            cancelButton.Size = new Size(100, 28);
            cancelButton.TabIndex = 9;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // ClientForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(440, 330);
            Controls.Add(fullNameLabel);
            Controls.Add(fullNameBox);
            Controls.Add(addressLabel);
            Controls.Add(addressBox);
            Controls.Add(phoneLabel);
            Controls.Add(phoneBox);
            Controls.Add(seriesLabel);
            Controls.Add(seriesBox);
            Controls.Add(numberLabel);
            Controls.Add(numberBox);
            Controls.Add(issueDateLabel);
            Controls.Add(issueDatePicker);
            Controls.Add(issuedByLabel);
            Controls.Add(issuedByBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ClientForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Новый клиент";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label fullNameLabel;
        private TextBox fullNameBox;
        private Label addressLabel;
        private TextBox addressBox;
        private Label phoneLabel;
        private TextBox phoneBox;
        private Label seriesLabel;
        private TextBox seriesBox;
        private Label numberLabel;
        private TextBox numberBox;
        private Label issueDateLabel;
        private DateTimePicker issueDatePicker;
        private Label issuedByLabel;
        private TextBox issuedByBox;
        private Button okButton;
        private Button cancelButton;
    }
}
