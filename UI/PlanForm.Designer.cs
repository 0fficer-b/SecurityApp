namespace SecurityApp.UI
{
    partial class PlanForm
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
            descriptionLabel = new Label();
            hintLabel = new Label();
            planPicture = new PictureBox();
            chooseButton = new Button();
            closeButton = new Button();
            ((System.ComponentModel.ISupportInitialize)planPicture).BeginInit();
            SuspendLayout();
            // 
            // descriptionLabel
            // 
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Location = new Point(16, 12);
            descriptionLabel.Size = new Size(668, 40);
            descriptionLabel.Text = "Описание";
            // 
            // hintLabel
            // 
            hintLabel.Name = "hintLabel";
            hintLabel.BackColor = SystemColors.Window;
            hintLabel.Location = new Point(200, 280);
            hintLabel.Size = new Size(300, 30);
            hintLabel.Text = "Картинка не добавлена";
            hintLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // planPicture
            // 
            planPicture.Name = "planPicture";
            planPicture.BackColor = SystemColors.Window;
            planPicture.BorderStyle = BorderStyle.FixedSingle;
            planPicture.Location = new Point(16, 58);
            planPicture.Size = new Size(668, 488);
            planPicture.SizeMode = PictureBoxSizeMode.Zoom;
            planPicture.TabIndex = 0;
            planPicture.TabStop = false;
            // 
            // chooseButton
            // 
            chooseButton.Name = "chooseButton";
            chooseButton.Location = new Point(16, 558);
            chooseButton.Size = new Size(150, 28);
            chooseButton.TabIndex = 1;
            chooseButton.Text = "Выбрать картинку...";
            chooseButton.UseVisualStyleBackColor = true;
            chooseButton.Click += chooseButton_Click;
            // 
            // closeButton
            // 
            closeButton.Name = "closeButton";
            closeButton.Location = new Point(584, 558);
            closeButton.Size = new Size(100, 28);
            closeButton.TabIndex = 2;
            closeButton.Text = "Закрыть";
            closeButton.UseVisualStyleBackColor = true;
            closeButton.DialogResult = DialogResult.Cancel;
            // 
            // PlanForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = closeButton;
            ClientSize = new Size(700, 600);
            Controls.Add(descriptionLabel);
            Controls.Add(hintLabel);
            Controls.Add(planPicture);
            Controls.Add(chooseButton);
            Controls.Add(closeButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PlanForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "План квартиры";
            ((System.ComponentModel.ISupportInitialize)planPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label descriptionLabel;
        private Label hintLabel;
        private PictureBox planPicture;
        private Button chooseButton;
        private Button closeButton;
    }
}
