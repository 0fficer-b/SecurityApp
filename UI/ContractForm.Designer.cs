namespace SecurityApp.UI
{
    partial class ContractForm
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
            clientLabel = new Label();
            clientBox = new ComboBox();
            startLabel = new Label();
            startPicker = new DateTimePicker();
            endLabel = new Label();
            endPicker = new DateTimePicker();
            fineLabel = new Label();
            fineBox = new NumericUpDown();
            rateLabel = new Label();
            rateBox = new NumericUpDown();
            termsLabel = new Label();
            termsBox = new TextBox();
            itemsGroup = new GroupBox();
            apartmentBox = new ComboBox();
            feeBox = new NumericUpDown();
            addItemButton = new Button();
            feeLabel = new Label();
            clearItemsButton = new Button();
            itemsBox = new ListBox();
            okButton = new Button();
            cancelButton = new Button();
            itemsGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fineBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rateBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)feeBox).BeginInit();
            SuspendLayout();
            // 
            // clientLabel
            // 
            clientLabel.Name = "clientLabel";
            clientLabel.AutoSize = true;
            clientLabel.Location = new Point(16, 21);
            clientLabel.Text = "Клиент";
            // 
            // clientBox
            // 
            clientBox.Name = "clientBox";
            clientBox.DropDownStyle = ComboBoxStyle.DropDownList;
            clientBox.Location = new Point(190, 18);
            clientBox.Size = new Size(310, 23);
            clientBox.TabIndex = 1;
            // 
            // startLabel
            // 
            startLabel.Name = "startLabel";
            startLabel.AutoSize = true;
            startLabel.Location = new Point(16, 59);
            startLabel.Text = "Начало действия";
            // 
            // startPicker
            // 
            startPicker.Name = "startPicker";
            startPicker.Format = DateTimePickerFormat.Short;
            startPicker.Location = new Point(190, 56);
            startPicker.Size = new Size(130, 23);
            startPicker.TabIndex = 2;
            // 
            // endLabel
            // 
            endLabel.Name = "endLabel";
            endLabel.AutoSize = true;
            endLabel.Location = new Point(16, 97);
            endLabel.Text = "Конец действия";
            // 
            // endPicker
            // 
            endPicker.Name = "endPicker";
            endPicker.Format = DateTimePickerFormat.Short;
            endPicker.Location = new Point(190, 94);
            endPicker.Size = new Size(130, 23);
            endPicker.TabIndex = 3;
            // 
            // fineLabel
            // 
            fineLabel.Name = "fineLabel";
            fineLabel.AutoSize = true;
            fineLabel.Location = new Point(16, 135);
            fineLabel.Text = "Штраф, руб.";
            // 
            // fineBox
            // 
            fineBox.Name = "fineBox";
            fineBox.Location = new Point(190, 132);
            fineBox.Size = new Size(130, 23);
            fineBox.TabIndex = 4;
            fineBox.DecimalPlaces = 2;
            fineBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            fineBox.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            fineBox.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // rateLabel
            // 
            rateLabel.Name = "rateLabel";
            rateLabel.AutoSize = true;
            rateLabel.Location = new Point(16, 173);
            rateLabel.Text = "Ставка страхования, %";
            // 
            // rateBox
            // 
            rateBox.Name = "rateBox";
            rateBox.Location = new Point(190, 170);
            rateBox.Size = new Size(130, 23);
            rateBox.TabIndex = 5;
            rateBox.DecimalPlaces = 2;
            rateBox.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            rateBox.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            rateBox.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // termsLabel
            // 
            termsLabel.Name = "termsLabel";
            termsLabel.AutoSize = true;
            termsLabel.Location = new Point(16, 211);
            termsLabel.Text = "Дополнительные условия";
            // 
            // termsBox
            // 
            termsBox.Name = "termsBox";
            termsBox.Location = new Point(190, 208);
            termsBox.Size = new Size(310, 23);
            termsBox.TabIndex = 6;
            // 
            // itemsGroup
            // 
            itemsGroup.Controls.Add(apartmentBox);
            itemsGroup.Controls.Add(feeBox);
            itemsGroup.Controls.Add(addItemButton);
            itemsGroup.Controls.Add(feeLabel);
            itemsGroup.Controls.Add(clearItemsButton);
            itemsGroup.Controls.Add(itemsBox);
            itemsGroup.Name = "itemsGroup";
            itemsGroup.Location = new Point(16, 244);
            itemsGroup.Size = new Size(484, 176);
            itemsGroup.TabIndex = 20;
            itemsGroup.TabStop = false;
            itemsGroup.Text = "Охраняемые квартиры";
            // 
            // apartmentBox
            // 
            apartmentBox.Name = "apartmentBox";
            apartmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
            apartmentBox.Location = new Point(12, 26);
            apartmentBox.Size = new Size(250, 23);
            apartmentBox.TabIndex = 7;
            // 
            // feeBox
            // 
            feeBox.Name = "feeBox";
            feeBox.Location = new Point(270, 26);
            feeBox.Size = new Size(90, 23);
            feeBox.TabIndex = 8;
            feeBox.DecimalPlaces = 2;
            feeBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            feeBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            feeBox.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // addItemButton
            // 
            addItemButton.Name = "addItemButton";
            addItemButton.Location = new Point(368, 23);
            addItemButton.Size = new Size(104, 28);
            addItemButton.TabIndex = 9;
            addItemButton.Text = "Добавить";
            addItemButton.UseVisualStyleBackColor = true;
            addItemButton.Click += addItemButton_Click;
            // 
            // feeLabel
            // 
            feeLabel.Name = "feeLabel";
            feeLabel.AutoSize = true;
            feeLabel.Location = new Point(12, 60);
            feeLabel.Text = "Выберите квартиру и укажите плату в месяц, руб.";
            // 
            // clearItemsButton
            // 
            clearItemsButton.Name = "clearItemsButton";
            clearItemsButton.Location = new Point(368, 53);
            clearItemsButton.Size = new Size(104, 28);
            clearItemsButton.TabIndex = 10;
            clearItemsButton.Text = "Очистить";
            clearItemsButton.UseVisualStyleBackColor = true;
            clearItemsButton.Click += clearItemsButton_Click;
            // 
            // itemsBox
            // 
            itemsBox.Name = "itemsBox";
            itemsBox.FormattingEnabled = true;
            itemsBox.Location = new Point(12, 88);
            itemsBox.Size = new Size(460, 79);
            itemsBox.TabIndex = 11;
            // 
            // okButton
            // 
            okButton.Name = "okButton";
            okButton.Location = new Point(288, 438);
            okButton.Size = new Size(110, 28);
            okButton.TabIndex = 12;
            okButton.Text = "Заключить";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Name = "cancelButton";
            cancelButton.Location = new Point(404, 438);
            cancelButton.Size = new Size(100, 28);
            cancelButton.TabIndex = 13;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // ContractForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 480);
            Controls.Add(clientLabel);
            Controls.Add(clientBox);
            Controls.Add(startLabel);
            Controls.Add(startPicker);
            Controls.Add(endLabel);
            Controls.Add(endPicker);
            Controls.Add(fineLabel);
            Controls.Add(fineBox);
            Controls.Add(rateLabel);
            Controls.Add(rateBox);
            Controls.Add(termsLabel);
            Controls.Add(termsBox);
            Controls.Add(itemsGroup);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ContractForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Новый договор";
            itemsGroup.ResumeLayout(false);
            itemsGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)fineBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)rateBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)feeBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label clientLabel;
        private ComboBox clientBox;
        private Label startLabel;
        private DateTimePicker startPicker;
        private Label endLabel;
        private DateTimePicker endPicker;
        private Label fineLabel;
        private NumericUpDown fineBox;
        private Label rateLabel;
        private NumericUpDown rateBox;
        private Label termsLabel;
        private TextBox termsBox;
        private GroupBox itemsGroup;
        private ComboBox apartmentBox;
        private NumericUpDown feeBox;
        private Button addItemButton;
        private Label feeLabel;
        private Button clearItemsButton;
        private ListBox itemsBox;
        private Button okButton;
        private Button cancelButton;
    }
}
