namespace SecurityApp.UI
{
    partial class CrewForm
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
            commanderLabel = new Label();
            commanderBox = new TextBox();
            okButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // commanderLabel
            // 
            commanderLabel.Name = "commanderLabel";
            commanderLabel.AutoSize = true;
            commanderLabel.Location = new Point(16, 21);
            commanderLabel.Text = "ФИО командира";
            // 
            // commanderBox
            // 
            commanderBox.Name = "commanderBox";
            commanderBox.Location = new Point(150, 18);
            commanderBox.Size = new Size(270, 23);
            commanderBox.TabIndex = 1;
            // 
            // okButton
            // 
            okButton.Name = "okButton";
            okButton.Location = new Point(208, 63);
            okButton.Size = new Size(110, 28);
            okButton.TabIndex = 2;
            okButton.Text = "Добавить";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Name = "cancelButton";
            cancelButton.Location = new Point(324, 63);
            cancelButton.Size = new Size(100, 28);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.DialogResult = DialogResult.Cancel;
            // 
            // CrewForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(440, 105);
            Controls.Add(commanderLabel);
            Controls.Add(commanderBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CrewForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Новый экипаж";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label commanderLabel;
        private TextBox commanderBox;
        private Button okButton;
        private Button cancelButton;
    }
}
