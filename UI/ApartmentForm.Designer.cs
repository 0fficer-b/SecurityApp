namespace SecurityApp.UI
{
    partial class ApartmentForm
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
            addressLabel = new Label();
            addressBox = new TextBox();
            houseFloorsLabel = new Label();
            houseFloorsBox = new NumericUpDown();
            floorLabel = new Label();
            floorBox = new NumericUpDown();
            houseTypeLabel = new Label();
            houseTypeBox = new ComboBox();
            doorTypeLabel = new Label();
            doorTypeBox = new ComboBox();
            balconyTypeLabel = new Label();
            balconyTypeBox = new ComboBox();
            codeLockBox = new CheckBox();
            planLabel = new Label();
            planBox = new TextBox();
            okButton = new Button();
            cancelButton = new Button();
            ((System.ComponentModel.ISupportInitialize)houseFloorsBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)floorBox).BeginInit();
            SuspendLayout();
            // 
            // addressLabel
            // 
            addressLabel.Name = "addressLabel";
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(16, 21);
            addressLabel.Text = "Адрес";
            // 
            // addressBox
            // 
            addressBox.Name = "addressBox";
            addressBox.Location = new Point(150, 18);
            addressBox.Size = new Size(270, 23);
            addressBox.TabIndex = 1;
            // 
            // houseFloorsLabel
            // 
            houseFloorsLabel.Name = "houseFloorsLabel";
            houseFloorsLabel.AutoSize = true;
            houseFloorsLabel.Location = new Point(16, 59);
            houseFloorsLabel.Text = "Этажей в доме";
            // 
            // houseFloorsBox
            // 
            houseFloorsBox.Name = "houseFloorsBox";
            houseFloorsBox.Location = new Point(150, 56);
            houseFloorsBox.Size = new Size(90, 23);
            houseFloorsBox.TabIndex = 2;
            houseFloorsBox.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            houseFloorsBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            houseFloorsBox.Value = new decimal(new int[] { 9, 0, 0, 0 });
            // 
            // floorLabel
            // 
            floorLabel.Name = "floorLabel";
            floorLabel.AutoSize = true;
            floorLabel.Location = new Point(16, 97);
            floorLabel.Text = "Этаж квартиры";
            // 
            // floorBox
            // 
            floorBox.Name = "floorBox";
            floorBox.Location = new Point(150, 94);
            floorBox.Size = new Size(90, 23);
            floorBox.TabIndex = 3;
            floorBox.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            floorBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            floorBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // houseTypeLabel
            // 
            houseTypeLabel.Name = "houseTypeLabel";
            houseTypeLabel.AutoSize = true;
            houseTypeLabel.Location = new Point(16, 135);
            houseTypeLabel.Text = "Тип дома";
            // 
            // houseTypeBox
            // 
            houseTypeBox.Name = "houseTypeBox";
            houseTypeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            houseTypeBox.Location = new Point(150, 132);
            houseTypeBox.Size = new Size(270, 23);
            houseTypeBox.TabIndex = 4;
            // 
            // doorTypeLabel
            // 
            doorTypeLabel.Name = "doorTypeLabel";
            doorTypeLabel.AutoSize = true;
            doorTypeLabel.Location = new Point(16, 173);
            doorTypeLabel.Text = "Тип двери";
            // 
            // doorTypeBox
            // 
            doorTypeBox.Name = "doorTypeBox";
            doorTypeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            doorTypeBox.Location = new Point(150, 170);
            doorTypeBox.Size = new Size(270, 23);
            doorTypeBox.TabIndex = 5;
            // 
            // balconyTypeLabel
            // 
            balconyTypeLabel.Name = "balconyTypeLabel";
            balconyTypeLabel.AutoSize = true;
            balconyTypeLabel.Location = new Point(16, 211);
            balconyTypeLabel.Text = "Тип балкона";
            // 
            // balconyTypeBox
            // 
            balconyTypeBox.Name = "balconyTypeBox";
            balconyTypeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            balconyTypeBox.Location = new Point(150, 208);
            balconyTypeBox.Size = new Size(270, 23);
            balconyTypeBox.TabIndex = 6;
            // 
            // codeLockBox
            // 
            codeLockBox.Name = "codeLockBox";
            codeLockBox.AutoSize = true;
            codeLockBox.Location = new Point(150, 246);
            codeLockBox.Size = new Size(100, 19);
            codeLockBox.TabIndex = 7;
            codeLockBox.Text = "Кодовый замок на подъезде";
            codeLockBox.UseVisualStyleBackColor = true;
            // 
            // planLabel
            // 
            planLabel.Name = "planLabel";
            planLabel.AutoSize = true;
            planLabel.Location = new Point(16, 281);
            planLabel.Text = "Описание плана";
            // 
            // planBox
            // 
            planBox.Name = "planBox";
            planBox.Location = new Point(150, 278);
            planBox.Size = new Size(270, 70);
            planBox.TabIndex = 8;
            planBox.Multiline = true;
            // 
            // okButton
            // 
            okButton.Name = "okButton";
            okButton.Location = new Point(208, 368);
            okButton.Size = new Size(110, 28);
            okButton.TabIndex = 9;
            okButton.Text = "Добавить";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Name = "cancelButton";
            cancelButton.Location = new Point(324, 368);
            cancelButton.Size = new Size(100, 28);
            cancelButton.TabIndex = 10;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // ApartmentForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(440, 410);
            Controls.Add(addressLabel);
            Controls.Add(addressBox);
            Controls.Add(houseFloorsLabel);
            Controls.Add(houseFloorsBox);
            Controls.Add(floorLabel);
            Controls.Add(floorBox);
            Controls.Add(houseTypeLabel);
            Controls.Add(houseTypeBox);
            Controls.Add(doorTypeLabel);
            Controls.Add(doorTypeBox);
            Controls.Add(balconyTypeLabel);
            Controls.Add(balconyTypeBox);
            Controls.Add(codeLockBox);
            Controls.Add(planLabel);
            Controls.Add(planBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ApartmentForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Новая квартира";
            ((System.ComponentModel.ISupportInitialize)houseFloorsBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)floorBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label addressLabel;
        private TextBox addressBox;
        private Label houseFloorsLabel;
        private NumericUpDown houseFloorsBox;
        private Label floorLabel;
        private NumericUpDown floorBox;
        private Label houseTypeLabel;
        private ComboBox houseTypeBox;
        private Label doorTypeLabel;
        private ComboBox doorTypeBox;
        private Label balconyTypeLabel;
        private ComboBox balconyTypeBox;
        private CheckBox codeLockBox;
        private Label planLabel;
        private TextBox planBox;
        private Button okButton;
        private Button cancelButton;
    }
}
