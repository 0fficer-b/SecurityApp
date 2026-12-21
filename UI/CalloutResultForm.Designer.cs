namespace SecurityApp.UI
{
    partial class CalloutResultForm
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
            calloutLabel = new Label();
            reasonLabel = new Label();
            reasonBox = new ComboBox();
            intrusionGroup = new GroupBox();
            stolenNameLabel = new Label();
            stolenValueLabel = new Label();
            stolenNameBox = new TextBox();
            stolenValueBox = new NumericUpDown();
            addStolenButton = new Button();
            stolenBox = new ListBox();
            faultBox = new CheckBox();
            detentionBox = new CheckBox();
            detentionNumberLabel = new Label();
            detentionNumberBox = new TextBox();
            detentionDateLabel = new Label();
            detentionDatePicker = new DateTimePicker();
            detentionTextLabel = new Label();
            detentionTextBox = new TextBox();
            okButton = new Button();
            cancelButton = new Button();
            intrusionGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stolenValueBox).BeginInit();
            SuspendLayout();
            // 
            // calloutLabel
            // 
            calloutLabel.Name = "calloutLabel";
            calloutLabel.AutoSize = true;
            calloutLabel.Location = new Point(16, 16);
            calloutLabel.Text = "Выезд";
            // 
            // reasonLabel
            // 
            reasonLabel.Name = "reasonLabel";
            reasonLabel.AutoSize = true;
            reasonLabel.Location = new Point(16, 49);
            reasonLabel.Text = "Причина вызова";
            // 
            // reasonBox
            // 
            reasonBox.Name = "reasonBox";
            reasonBox.DropDownStyle = ComboBoxStyle.DropDownList;
            reasonBox.Location = new Point(150, 46);
            reasonBox.Size = new Size(350, 23);
            reasonBox.TabIndex = 1;
            reasonBox.SelectedIndexChanged += reasonBox_SelectedIndexChanged;
            // 
            // intrusionGroup
            // 
            intrusionGroup.Controls.Add(stolenNameLabel);
            intrusionGroup.Controls.Add(stolenValueLabel);
            intrusionGroup.Controls.Add(stolenNameBox);
            intrusionGroup.Controls.Add(stolenValueBox);
            intrusionGroup.Controls.Add(addStolenButton);
            intrusionGroup.Controls.Add(stolenBox);
            intrusionGroup.Controls.Add(faultBox);
            intrusionGroup.Controls.Add(detentionBox);
            intrusionGroup.Controls.Add(detentionNumberLabel);
            intrusionGroup.Controls.Add(detentionNumberBox);
            intrusionGroup.Controls.Add(detentionDateLabel);
            intrusionGroup.Controls.Add(detentionDatePicker);
            intrusionGroup.Controls.Add(detentionTextLabel);
            intrusionGroup.Controls.Add(detentionTextBox);
            intrusionGroup.Name = "intrusionGroup";
            intrusionGroup.Enabled = false;
            intrusionGroup.Location = new Point(16, 82);
            intrusionGroup.Size = new Size(484, 330);
            intrusionGroup.TabIndex = 20;
            intrusionGroup.TabStop = false;
            intrusionGroup.Text = "Заполняется при проникновении посторонних";
            // 
            // stolenNameLabel
            // 
            stolenNameLabel.Name = "stolenNameLabel";
            stolenNameLabel.AutoSize = true;
            stolenNameLabel.Location = new Point(12, 26);
            stolenNameLabel.Text = "Похищенная вещь";
            // 
            // stolenValueLabel
            // 
            stolenValueLabel.Name = "stolenValueLabel";
            stolenValueLabel.AutoSize = true;
            stolenValueLabel.Location = new Point(262, 26);
            stolenValueLabel.Text = "Стоимость, руб.";
            // 
            // stolenNameBox
            // 
            stolenNameBox.Name = "stolenNameBox";
            stolenNameBox.Location = new Point(12, 46);
            stolenNameBox.Size = new Size(240, 23);
            stolenNameBox.TabIndex = 2;
            // 
            // stolenValueBox
            // 
            stolenValueBox.Name = "stolenValueBox";
            stolenValueBox.Location = new Point(262, 46);
            stolenValueBox.Size = new Size(98, 23);
            stolenValueBox.TabIndex = 3;
            stolenValueBox.DecimalPlaces = 2;
            stolenValueBox.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            stolenValueBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            stolenValueBox.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // addStolenButton
            // 
            addStolenButton.Name = "addStolenButton";
            addStolenButton.Location = new Point(368, 43);
            addStolenButton.Size = new Size(104, 28);
            addStolenButton.TabIndex = 4;
            addStolenButton.Text = "Добавить";
            addStolenButton.UseVisualStyleBackColor = true;
            addStolenButton.Click += addStolenButton_Click;
            // 
            // stolenBox
            // 
            stolenBox.Name = "stolenBox";
            stolenBox.FormattingEnabled = true;
            stolenBox.Location = new Point(12, 78);
            stolenBox.Size = new Size(460, 80);
            stolenBox.TabIndex = 5;
            // 
            // faultBox
            // 
            faultBox.Name = "faultBox";
            faultBox.AutoSize = true;
            faultBox.Location = new Point(12, 168);
            faultBox.Size = new Size(100, 19);
            faultBox.TabIndex = 6;
            faultBox.Text = "Кража произошла по вине отдела";
            faultBox.UseVisualStyleBackColor = true;
            // 
            // detentionBox
            // 
            detentionBox.Name = "detentionBox";
            detentionBox.AutoSize = true;
            detentionBox.Location = new Point(12, 200);
            detentionBox.Size = new Size(100, 19);
            detentionBox.TabIndex = 7;
            detentionBox.Text = "Нарушитель задержан";
            detentionBox.UseVisualStyleBackColor = true;
            // 
            // detentionNumberLabel
            // 
            detentionNumberLabel.Name = "detentionNumberLabel";
            detentionNumberLabel.AutoSize = true;
            detentionNumberLabel.Location = new Point(12, 231);
            detentionNumberLabel.Text = "Номер протокола";
            // 
            // detentionNumberBox
            // 
            detentionNumberBox.Name = "detentionNumberBox";
            detentionNumberBox.Location = new Point(150, 228);
            detentionNumberBox.Size = new Size(120, 23);
            detentionNumberBox.TabIndex = 8;
            // 
            // detentionDateLabel
            // 
            detentionDateLabel.Name = "detentionDateLabel";
            detentionDateLabel.AutoSize = true;
            detentionDateLabel.Location = new Point(290, 231);
            detentionDateLabel.Text = "Дата";
            // 
            // detentionDatePicker
            // 
            detentionDatePicker.Name = "detentionDatePicker";
            detentionDatePicker.Format = DateTimePickerFormat.Short;
            detentionDatePicker.Location = new Point(332, 228);
            detentionDatePicker.Size = new Size(140, 23);
            detentionDatePicker.TabIndex = 9;
            // 
            // detentionTextLabel
            // 
            detentionTextLabel.Name = "detentionTextLabel";
            detentionTextLabel.AutoSize = true;
            detentionTextLabel.Location = new Point(12, 265);
            detentionTextLabel.Text = "Описание";
            // 
            // detentionTextBox
            // 
            detentionTextBox.Name = "detentionTextBox";
            detentionTextBox.Location = new Point(150, 262);
            detentionTextBox.Size = new Size(322, 54);
            detentionTextBox.TabIndex = 10;
            detentionTextBox.Multiline = true;
            // 
            // okButton
            // 
            okButton.Name = "okButton";
            okButton.Location = new Point(288, 428);
            okButton.Size = new Size(110, 28);
            okButton.TabIndex = 11;
            okButton.Text = "Сохранить";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Name = "cancelButton";
            cancelButton.Location = new Point(404, 428);
            cancelButton.Size = new Size(100, 28);
            cancelButton.TabIndex = 12;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // CalloutResultForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 470);
            Controls.Add(calloutLabel);
            Controls.Add(reasonLabel);
            Controls.Add(reasonBox);
            Controls.Add(intrusionGroup);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CalloutResultForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Результат выезда";
            intrusionGroup.ResumeLayout(false);
            intrusionGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)stolenValueBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label calloutLabel;
        private Label reasonLabel;
        private ComboBox reasonBox;
        private GroupBox intrusionGroup;
        private Label stolenNameLabel;
        private Label stolenValueLabel;
        private TextBox stolenNameBox;
        private NumericUpDown stolenValueBox;
        private Button addStolenButton;
        private ListBox stolenBox;
        private CheckBox faultBox;
        private CheckBox detentionBox;
        private Label detentionNumberLabel;
        private TextBox detentionNumberBox;
        private Label detentionDateLabel;
        private DateTimePicker detentionDatePicker;
        private Label detentionTextLabel;
        private TextBox detentionTextBox;
        private Button okButton;
        private Button cancelButton;
    }
}
