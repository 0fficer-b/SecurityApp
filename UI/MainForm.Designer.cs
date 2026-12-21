namespace SecurityApp.UI
{
    partial class MainForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            tabControl = new TabControl();
            clientsPage = new TabPage();
            clientsGrid = new DataGridView();
            clientIdColumn = new DataGridViewTextBoxColumn();
            clientNameColumn = new DataGridViewTextBoxColumn();
            clientAddressColumn = new DataGridViewTextBoxColumn();
            clientPhoneColumn = new DataGridViewTextBoxColumn();
            clientPassportColumn = new DataGridViewTextBoxColumn();
            clientsPanel = new Panel();
            addClientButton = new Button();
            clientSearchLabel = new Label();
            clientSearchBox = new TextBox();
            apartmentsPage = new TabPage();
            apartmentsGrid = new DataGridView();
            apartmentIdColumn = new DataGridViewTextBoxColumn();
            apartmentAddressColumn = new DataGridViewTextBoxColumn();
            apartmentFloorColumn = new DataGridViewTextBoxColumn();
            apartmentHouseColumn = new DataGridViewTextBoxColumn();
            apartmentDoorColumn = new DataGridViewTextBoxColumn();
            apartmentBalconyColumn = new DataGridViewTextBoxColumn();
            apartmentLockColumn = new DataGridViewTextBoxColumn();
            apartmentPlanColumn = new DataGridViewTextBoxColumn();
            apartmentContractColumn = new DataGridViewTextBoxColumn();
            apartmentsPanel = new Panel();
            addApartmentButton = new Button();
            apartmentSearchLabel = new Label();
            apartmentSearchBox = new TextBox();
            planButton = new Button();
            contractsPage = new TabPage();
            contractsGrid = new DataGridView();
            contractIdColumn = new DataGridViewTextBoxColumn();
            contractClientColumn = new DataGridViewTextBoxColumn();
            contractPeriodColumn = new DataGridViewTextBoxColumn();
            contractFineColumn = new DataGridViewTextBoxColumn();
            contractRateColumn = new DataGridViewTextBoxColumn();
            contractItemsColumn = new DataGridViewTextBoxColumn();
            contractTotalColumn = new DataGridViewTextBoxColumn();
            contractTermsColumn = new DataGridViewTextBoxColumn();
            contractsPanel = new Panel();
            addContractButton = new Button();
            crewsPage = new TabPage();
            crewsGrid = new DataGridView();
            crewIdColumn = new DataGridViewTextBoxColumn();
            crewCommanderColumn = new DataGridViewTextBoxColumn();
            crewsPanel = new Panel();
            addCrewButton = new Button();
            calloutsPage = new TabPage();
            calloutsGrid = new DataGridView();
            calloutIdColumn = new DataGridViewTextBoxColumn();
            calloutDateColumn = new DataGridViewTextBoxColumn();
            calloutApartmentColumn = new DataGridViewTextBoxColumn();
            calloutCrewColumn = new DataGridViewTextBoxColumn();
            calloutReasonColumn = new DataGridViewTextBoxColumn();
            calloutStolenColumn = new DataGridViewTextBoxColumn();
            calloutFaultColumn = new DataGridViewTextBoxColumn();
            calloutDetentionColumn = new DataGridViewTextBoxColumn();
            calloutFineColumn = new DataGridViewTextBoxColumn();
            calloutInsuranceColumn = new DataGridViewTextBoxColumn();
            calloutsPanel = new Panel();
            addCalloutButton = new Button();
            completeCalloutButton = new Button();
            periodFromLabel = new Label();
            periodFromPicker = new DateTimePicker();
            periodToLabel = new Label();
            periodToPicker = new DateTimePicker();
            showPeriodButton = new Button();
            showAllButton = new Button();
            totalsLabel = new Label();
            tabControl.SuspendLayout();
            clientsPage.SuspendLayout();
            clientsPanel.SuspendLayout();
            apartmentsPage.SuspendLayout();
            apartmentsPanel.SuspendLayout();
            contractsPage.SuspendLayout();
            contractsPanel.SuspendLayout();
            crewsPage.SuspendLayout();
            crewsPanel.SuspendLayout();
            calloutsPage.SuspendLayout();
            calloutsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)clientsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)apartmentsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)contractsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)crewsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)calloutsGrid).BeginInit();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(clientsPage);
            tabControl.Controls.Add(apartmentsPage);
            tabControl.Controls.Add(contractsPage);
            tabControl.Controls.Add(crewsPage);
            tabControl.Controls.Add(calloutsPage);
            tabControl.Name = "tabControl";
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1080, 600);
            tabControl.TabIndex = 0;
            // 
            // clientsPage
            // 
            clientsPage.Controls.Add(clientsGrid);
            clientsPage.Controls.Add(clientsPanel);
            clientsPage.Name = "clientsPage";
            clientsPage.Location = new Point(4, 24);
            clientsPage.Size = new Size(1072, 572);
            clientsPage.Text = "Клиенты";
            clientsPage.UseVisualStyleBackColor = true;
            // 
            // clientsGrid
            // 
            clientsGrid.AllowUserToAddRows = false;
            clientsGrid.AllowUserToDeleteRows = false;
            clientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            clientsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            clientsGrid.BackgroundColor = SystemColors.Window;
            clientsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            clientsGrid.Columns.AddRange(new DataGridViewColumn[] { clientIdColumn, clientNameColumn, clientAddressColumn, clientPhoneColumn, clientPassportColumn });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            clientsGrid.DefaultCellStyle = dataGridViewCellStyle1;
            clientsGrid.Dock = DockStyle.Fill;
            clientsGrid.MultiSelect = false;
            clientsGrid.Name = "clientsGrid";
            clientsGrid.ReadOnly = true;
            clientsGrid.RowHeadersVisible = false;
            clientsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            clientsGrid.Location = new Point(0, 44);
            clientsGrid.Size = new Size(1072, 528);
            clientsGrid.TabIndex = 1;
            // 
            // clientIdColumn
            // 
            clientIdColumn.Name = "clientIdColumn";
            clientIdColumn.FillWeight = 25F;
            clientIdColumn.HeaderText = "№";
            clientIdColumn.ReadOnly = true;
            // 
            // clientNameColumn
            // 
            clientNameColumn.Name = "clientNameColumn";
            clientNameColumn.FillWeight = 130F;
            clientNameColumn.HeaderText = "ФИО";
            clientNameColumn.ReadOnly = true;
            // 
            // clientAddressColumn
            // 
            clientAddressColumn.Name = "clientAddressColumn";
            clientAddressColumn.FillWeight = 130F;
            clientAddressColumn.HeaderText = "Адрес";
            clientAddressColumn.ReadOnly = true;
            // 
            // clientPhoneColumn
            // 
            clientPhoneColumn.Name = "clientPhoneColumn";
            clientPhoneColumn.FillWeight = 90F;
            clientPhoneColumn.HeaderText = "Телефон";
            clientPhoneColumn.ReadOnly = true;
            // 
            // clientPassportColumn
            // 
            clientPassportColumn.Name = "clientPassportColumn";
            clientPassportColumn.FillWeight = 190F;
            clientPassportColumn.HeaderText = "Паспорт";
            clientPassportColumn.ReadOnly = true;
            // 
            // clientsPanel
            // 
            clientsPanel.Controls.Add(addClientButton);
            clientsPanel.Controls.Add(clientSearchLabel);
            clientsPanel.Controls.Add(clientSearchBox);
            clientsPanel.Name = "clientsPanel";
            clientsPanel.Dock = DockStyle.Top;
            clientsPanel.Location = new Point(0, 0);
            clientsPanel.Size = new Size(1072, 44);
            clientsPanel.TabIndex = 0;
            // 
            // addClientButton
            // 
            addClientButton.Name = "addClientButton";
            addClientButton.Location = new Point(8, 8);
            addClientButton.Size = new Size(140, 28);
            addClientButton.TabIndex = 1;
            addClientButton.Text = "Добавить клиента";
            addClientButton.UseVisualStyleBackColor = true;
            addClientButton.Click += addClientButton_Click;
            // 
            // clientSearchLabel
            // 
            clientSearchLabel.Name = "clientSearchLabel";
            clientSearchLabel.AutoSize = true;
            clientSearchLabel.Location = new Point(170, 14);
            clientSearchLabel.Text = "Поиск по ФИО:";
            // 
            // clientSearchBox
            // 
            clientSearchBox.Name = "clientSearchBox";
            clientSearchBox.Location = new Point(265, 11);
            clientSearchBox.Size = new Size(240, 23);
            clientSearchBox.TabIndex = 2;
            clientSearchBox.TextChanged += clientSearchBox_TextChanged;
            // 
            // apartmentsPage
            // 
            apartmentsPage.Controls.Add(apartmentsGrid);
            apartmentsPage.Controls.Add(apartmentsPanel);
            apartmentsPage.Name = "apartmentsPage";
            apartmentsPage.Location = new Point(4, 24);
            apartmentsPage.Size = new Size(1072, 572);
            apartmentsPage.Text = "Квартиры";
            apartmentsPage.UseVisualStyleBackColor = true;
            // 
            // apartmentsGrid
            // 
            apartmentsGrid.AllowUserToAddRows = false;
            apartmentsGrid.AllowUserToDeleteRows = false;
            apartmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            apartmentsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            apartmentsGrid.BackgroundColor = SystemColors.Window;
            apartmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            apartmentsGrid.Columns.AddRange(new DataGridViewColumn[] { apartmentIdColumn, apartmentAddressColumn, apartmentFloorColumn, apartmentHouseColumn, apartmentDoorColumn, apartmentBalconyColumn, apartmentLockColumn, apartmentPlanColumn, apartmentContractColumn });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            apartmentsGrid.DefaultCellStyle = dataGridViewCellStyle2;
            apartmentsGrid.Dock = DockStyle.Fill;
            apartmentsGrid.MultiSelect = false;
            apartmentsGrid.Name = "apartmentsGrid";
            apartmentsGrid.ReadOnly = true;
            apartmentsGrid.RowHeadersVisible = false;
            apartmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            apartmentsGrid.Location = new Point(0, 44);
            apartmentsGrid.Size = new Size(1072, 528);
            apartmentsGrid.TabIndex = 1;
            // 
            // apartmentIdColumn
            // 
            apartmentIdColumn.Name = "apartmentIdColumn";
            apartmentIdColumn.FillWeight = 25F;
            apartmentIdColumn.HeaderText = "№";
            apartmentIdColumn.ReadOnly = true;
            // 
            // apartmentAddressColumn
            // 
            apartmentAddressColumn.Name = "apartmentAddressColumn";
            apartmentAddressColumn.FillWeight = 130F;
            apartmentAddressColumn.HeaderText = "Адрес";
            apartmentAddressColumn.ReadOnly = true;
            // 
            // apartmentFloorColumn
            // 
            apartmentFloorColumn.Name = "apartmentFloorColumn";
            apartmentFloorColumn.FillWeight = 45F;
            apartmentFloorColumn.HeaderText = "Этаж";
            apartmentFloorColumn.ReadOnly = true;
            // 
            // apartmentHouseColumn
            // 
            apartmentHouseColumn.Name = "apartmentHouseColumn";
            apartmentHouseColumn.FillWeight = 65F;
            apartmentHouseColumn.HeaderText = "Дом";
            apartmentHouseColumn.ReadOnly = true;
            // 
            // apartmentDoorColumn
            // 
            apartmentDoorColumn.Name = "apartmentDoorColumn";
            apartmentDoorColumn.FillWeight = 75F;
            apartmentDoorColumn.HeaderText = "Дверь";
            apartmentDoorColumn.ReadOnly = true;
            // 
            // apartmentBalconyColumn
            // 
            apartmentBalconyColumn.Name = "apartmentBalconyColumn";
            apartmentBalconyColumn.FillWeight = 70F;
            apartmentBalconyColumn.HeaderText = "Балкон";
            apartmentBalconyColumn.ReadOnly = true;
            // 
            // apartmentLockColumn
            // 
            apartmentLockColumn.Name = "apartmentLockColumn";
            apartmentLockColumn.FillWeight = 55F;
            apartmentLockColumn.HeaderText = "Кодовый замок";
            apartmentLockColumn.ReadOnly = true;
            // 
            // apartmentPlanColumn
            // 
            apartmentPlanColumn.Name = "apartmentPlanColumn";
            apartmentPlanColumn.FillWeight = 230F;
            apartmentPlanColumn.HeaderText = "План";
            apartmentPlanColumn.ReadOnly = true;
            // 
            // apartmentContractColumn
            // 
            apartmentContractColumn.Name = "apartmentContractColumn";
            apartmentContractColumn.FillWeight = 75F;
            apartmentContractColumn.HeaderText = "Под охраной сегодня";
            apartmentContractColumn.ReadOnly = true;
            // 
            // apartmentsPanel
            // 
            apartmentsPanel.Controls.Add(addApartmentButton);
            apartmentsPanel.Controls.Add(apartmentSearchLabel);
            apartmentsPanel.Controls.Add(apartmentSearchBox);
            apartmentsPanel.Controls.Add(planButton);
            apartmentsPanel.Name = "apartmentsPanel";
            apartmentsPanel.Dock = DockStyle.Top;
            apartmentsPanel.Location = new Point(0, 0);
            apartmentsPanel.Size = new Size(1072, 44);
            apartmentsPanel.TabIndex = 0;
            // 
            // addApartmentButton
            // 
            addApartmentButton.Name = "addApartmentButton";
            addApartmentButton.Location = new Point(8, 8);
            addApartmentButton.Size = new Size(140, 28);
            addApartmentButton.TabIndex = 3;
            addApartmentButton.Text = "Добавить квартиру";
            addApartmentButton.UseVisualStyleBackColor = true;
            addApartmentButton.Click += addApartmentButton_Click;
            // 
            // apartmentSearchLabel
            // 
            apartmentSearchLabel.Name = "apartmentSearchLabel";
            apartmentSearchLabel.AutoSize = true;
            apartmentSearchLabel.Location = new Point(170, 14);
            apartmentSearchLabel.Text = "Поиск по адресу:";
            // 
            // apartmentSearchBox
            // 
            apartmentSearchBox.Name = "apartmentSearchBox";
            apartmentSearchBox.Location = new Point(275, 11);
            apartmentSearchBox.Size = new Size(240, 23);
            apartmentSearchBox.TabIndex = 4;
            apartmentSearchBox.TextChanged += apartmentSearchBox_TextChanged;
            // 
            // planButton
            // 
            planButton.Name = "planButton";
            planButton.Location = new Point(535, 8);
            planButton.Size = new Size(140, 28);
            planButton.TabIndex = 5;
            planButton.Text = "Картинка плана";
            planButton.UseVisualStyleBackColor = true;
            planButton.Click += planButton_Click;
            // 
            // contractsPage
            // 
            contractsPage.Controls.Add(contractsGrid);
            contractsPage.Controls.Add(contractsPanel);
            contractsPage.Name = "contractsPage";
            contractsPage.Location = new Point(4, 24);
            contractsPage.Size = new Size(1072, 572);
            contractsPage.Text = "Договоры";
            contractsPage.UseVisualStyleBackColor = true;
            // 
            // contractsGrid
            // 
            contractsGrid.AllowUserToAddRows = false;
            contractsGrid.AllowUserToDeleteRows = false;
            contractsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            contractsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            contractsGrid.BackgroundColor = SystemColors.Window;
            contractsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            contractsGrid.Columns.AddRange(new DataGridViewColumn[] { contractIdColumn, contractClientColumn, contractPeriodColumn, contractFineColumn, contractRateColumn, contractItemsColumn, contractTotalColumn, contractTermsColumn });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            contractsGrid.DefaultCellStyle = dataGridViewCellStyle3;
            contractsGrid.Dock = DockStyle.Fill;
            contractsGrid.MultiSelect = false;
            contractsGrid.Name = "contractsGrid";
            contractsGrid.ReadOnly = true;
            contractsGrid.RowHeadersVisible = false;
            contractsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            contractsGrid.Location = new Point(0, 44);
            contractsGrid.Size = new Size(1072, 528);
            contractsGrid.TabIndex = 1;
            // 
            // contractIdColumn
            // 
            contractIdColumn.Name = "contractIdColumn";
            contractIdColumn.FillWeight = 25F;
            contractIdColumn.HeaderText = "№";
            contractIdColumn.ReadOnly = true;
            // 
            // contractClientColumn
            // 
            contractClientColumn.Name = "contractClientColumn";
            contractClientColumn.FillWeight = 120F;
            contractClientColumn.HeaderText = "Клиент";
            contractClientColumn.ReadOnly = true;
            // 
            // contractPeriodColumn
            // 
            contractPeriodColumn.Name = "contractPeriodColumn";
            contractPeriodColumn.FillWeight = 100F;
            contractPeriodColumn.HeaderText = "Срок действия";
            contractPeriodColumn.ReadOnly = true;
            // 
            // contractFineColumn
            // 
            contractFineColumn.Name = "contractFineColumn";
            contractFineColumn.FillWeight = 60F;
            contractFineColumn.HeaderText = "Штраф, руб.";
            contractFineColumn.ReadOnly = true;
            // 
            // contractRateColumn
            // 
            contractRateColumn.Name = "contractRateColumn";
            contractRateColumn.FillWeight = 65F;
            contractRateColumn.HeaderText = "Страхование, %";
            contractRateColumn.ReadOnly = true;
            // 
            // contractItemsColumn
            // 
            contractItemsColumn.Name = "contractItemsColumn";
            contractItemsColumn.FillWeight = 200F;
            contractItemsColumn.HeaderText = "Квартиры и плата в месяц";
            contractItemsColumn.ReadOnly = true;
            // 
            // contractTotalColumn
            // 
            contractTotalColumn.Name = "contractTotalColumn";
            contractTotalColumn.FillWeight = 70F;
            contractTotalColumn.HeaderText = "Всего в месяц, руб.";
            contractTotalColumn.ReadOnly = true;
            // 
            // contractTermsColumn
            // 
            contractTermsColumn.Name = "contractTermsColumn";
            contractTermsColumn.FillWeight = 110F;
            contractTermsColumn.HeaderText = "Доп. условия";
            contractTermsColumn.ReadOnly = true;
            // 
            // contractsPanel
            // 
            contractsPanel.Controls.Add(addContractButton);
            contractsPanel.Name = "contractsPanel";
            contractsPanel.Dock = DockStyle.Top;
            contractsPanel.Location = new Point(0, 0);
            contractsPanel.Size = new Size(1072, 44);
            contractsPanel.TabIndex = 0;
            // 
            // addContractButton
            // 
            addContractButton.Name = "addContractButton";
            addContractButton.Location = new Point(8, 8);
            addContractButton.Size = new Size(140, 28);
            addContractButton.TabIndex = 6;
            addContractButton.Text = "Заключить договор";
            addContractButton.UseVisualStyleBackColor = true;
            addContractButton.Click += addContractButton_Click;
            // 
            // crewsPage
            // 
            crewsPage.Controls.Add(crewsGrid);
            crewsPage.Controls.Add(crewsPanel);
            crewsPage.Name = "crewsPage";
            crewsPage.Location = new Point(4, 24);
            crewsPage.Size = new Size(1072, 572);
            crewsPage.Text = "Экипажи";
            crewsPage.UseVisualStyleBackColor = true;
            // 
            // crewsGrid
            // 
            crewsGrid.AllowUserToAddRows = false;
            crewsGrid.AllowUserToDeleteRows = false;
            crewsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            crewsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            crewsGrid.BackgroundColor = SystemColors.Window;
            crewsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            crewsGrid.Columns.AddRange(new DataGridViewColumn[] { crewIdColumn, crewCommanderColumn });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            crewsGrid.DefaultCellStyle = dataGridViewCellStyle4;
            crewsGrid.Dock = DockStyle.Fill;
            crewsGrid.MultiSelect = false;
            crewsGrid.Name = "crewsGrid";
            crewsGrid.ReadOnly = true;
            crewsGrid.RowHeadersVisible = false;
            crewsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            crewsGrid.Location = new Point(0, 44);
            crewsGrid.Size = new Size(1072, 528);
            crewsGrid.TabIndex = 1;
            // 
            // crewIdColumn
            // 
            crewIdColumn.Name = "crewIdColumn";
            crewIdColumn.FillWeight = 25F;
            crewIdColumn.HeaderText = "№";
            crewIdColumn.ReadOnly = true;
            // 
            // crewCommanderColumn
            // 
            crewCommanderColumn.Name = "crewCommanderColumn";
            crewCommanderColumn.FillWeight = 300F;
            crewCommanderColumn.HeaderText = "Командир";
            crewCommanderColumn.ReadOnly = true;
            // 
            // crewsPanel
            // 
            crewsPanel.Controls.Add(addCrewButton);
            crewsPanel.Name = "crewsPanel";
            crewsPanel.Dock = DockStyle.Top;
            crewsPanel.Location = new Point(0, 0);
            crewsPanel.Size = new Size(1072, 44);
            crewsPanel.TabIndex = 0;
            // 
            // addCrewButton
            // 
            addCrewButton.Name = "addCrewButton";
            addCrewButton.Location = new Point(8, 8);
            addCrewButton.Size = new Size(140, 28);
            addCrewButton.TabIndex = 7;
            addCrewButton.Text = "Добавить экипаж";
            addCrewButton.UseVisualStyleBackColor = true;
            addCrewButton.Click += addCrewButton_Click;
            // 
            // calloutsPage
            // 
            calloutsPage.Controls.Add(calloutsGrid);
            calloutsPage.Controls.Add(calloutsPanel);
            calloutsPage.Controls.Add(totalsLabel);
            calloutsPage.Name = "calloutsPage";
            calloutsPage.Location = new Point(4, 24);
            calloutsPage.Size = new Size(1072, 572);
            calloutsPage.Text = "Выезды";
            calloutsPage.UseVisualStyleBackColor = true;
            // 
            // calloutsGrid
            // 
            calloutsGrid.AllowUserToAddRows = false;
            calloutsGrid.AllowUserToDeleteRows = false;
            calloutsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            calloutsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            calloutsGrid.BackgroundColor = SystemColors.Window;
            calloutsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            calloutsGrid.Columns.AddRange(new DataGridViewColumn[] { calloutIdColumn, calloutDateColumn, calloutApartmentColumn, calloutCrewColumn, calloutReasonColumn, calloutStolenColumn, calloutFaultColumn, calloutDetentionColumn, calloutFineColumn, calloutInsuranceColumn });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            calloutsGrid.DefaultCellStyle = dataGridViewCellStyle5;
            calloutsGrid.Dock = DockStyle.Fill;
            calloutsGrid.MultiSelect = false;
            calloutsGrid.Name = "calloutsGrid";
            calloutsGrid.ReadOnly = true;
            calloutsGrid.RowHeadersVisible = false;
            calloutsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            calloutsGrid.Location = new Point(0, 44);
            calloutsGrid.Size = new Size(1072, 528);
            calloutsGrid.TabIndex = 1;
            // 
            // calloutIdColumn
            // 
            calloutIdColumn.Name = "calloutIdColumn";
            calloutIdColumn.FillWeight = 25F;
            calloutIdColumn.HeaderText = "№";
            calloutIdColumn.ReadOnly = true;
            // 
            // calloutDateColumn
            // 
            calloutDateColumn.Name = "calloutDateColumn";
            calloutDateColumn.FillWeight = 75F;
            calloutDateColumn.HeaderText = "Дата и время";
            calloutDateColumn.ReadOnly = true;
            // 
            // calloutApartmentColumn
            // 
            calloutApartmentColumn.Name = "calloutApartmentColumn";
            calloutApartmentColumn.FillWeight = 110F;
            calloutApartmentColumn.HeaderText = "Квартира";
            calloutApartmentColumn.ReadOnly = true;
            // 
            // calloutCrewColumn
            // 
            calloutCrewColumn.Name = "calloutCrewColumn";
            calloutCrewColumn.FillWeight = 85F;
            calloutCrewColumn.HeaderText = "Экипаж";
            calloutCrewColumn.ReadOnly = true;
            // 
            // calloutReasonColumn
            // 
            calloutReasonColumn.Name = "calloutReasonColumn";
            calloutReasonColumn.FillWeight = 95F;
            calloutReasonColumn.HeaderText = "Причина";
            calloutReasonColumn.ReadOnly = true;
            // 
            // calloutStolenColumn
            // 
            calloutStolenColumn.Name = "calloutStolenColumn";
            calloutStolenColumn.FillWeight = 130F;
            calloutStolenColumn.HeaderText = "Похищено";
            calloutStolenColumn.ReadOnly = true;
            // 
            // calloutFaultColumn
            // 
            calloutFaultColumn.Name = "calloutFaultColumn";
            calloutFaultColumn.FillWeight = 50F;
            calloutFaultColumn.HeaderText = "Вина отдела";
            calloutFaultColumn.ReadOnly = true;
            // 
            // calloutDetentionColumn
            // 
            calloutDetentionColumn.Name = "calloutDetentionColumn";
            calloutDetentionColumn.FillWeight = 65F;
            calloutDetentionColumn.HeaderText = "Протокол";
            calloutDetentionColumn.ReadOnly = true;
            // 
            // calloutFineColumn
            // 
            calloutFineColumn.Name = "calloutFineColumn";
            calloutFineColumn.FillWeight = 60F;
            calloutFineColumn.HeaderText = "Штраф, руб.";
            calloutFineColumn.ReadOnly = true;
            // 
            // calloutInsuranceColumn
            // 
            calloutInsuranceColumn.Name = "calloutInsuranceColumn";
            calloutInsuranceColumn.FillWeight = 65F;
            calloutInsuranceColumn.HeaderText = "Выплата, руб.";
            calloutInsuranceColumn.ReadOnly = true;
            // 
            // calloutsPanel
            // 
            calloutsPanel.Controls.Add(addCalloutButton);
            calloutsPanel.Controls.Add(completeCalloutButton);
            calloutsPanel.Controls.Add(periodFromLabel);
            calloutsPanel.Controls.Add(periodFromPicker);
            calloutsPanel.Controls.Add(periodToLabel);
            calloutsPanel.Controls.Add(periodToPicker);
            calloutsPanel.Controls.Add(showPeriodButton);
            calloutsPanel.Controls.Add(showAllButton);
            calloutsPanel.Name = "calloutsPanel";
            calloutsPanel.Dock = DockStyle.Top;
            calloutsPanel.Location = new Point(0, 0);
            calloutsPanel.Size = new Size(1072, 44);
            calloutsPanel.TabIndex = 0;
            // 
            // addCalloutButton
            // 
            addCalloutButton.Name = "addCalloutButton";
            addCalloutButton.Location = new Point(8, 8);
            addCalloutButton.Size = new Size(160, 28);
            addCalloutButton.TabIndex = 8;
            addCalloutButton.Text = "Зарегистрировать выезд";
            addCalloutButton.UseVisualStyleBackColor = true;
            addCalloutButton.Click += addCalloutButton_Click;
            // 
            // completeCalloutButton
            // 
            completeCalloutButton.Name = "completeCalloutButton";
            completeCalloutButton.Location = new Point(174, 8);
            completeCalloutButton.Size = new Size(140, 28);
            completeCalloutButton.TabIndex = 9;
            completeCalloutButton.Text = "Оформить результат";
            completeCalloutButton.UseVisualStyleBackColor = true;
            completeCalloutButton.Click += completeCalloutButton_Click;
            // 
            // periodFromLabel
            // 
            periodFromLabel.Name = "periodFromLabel";
            periodFromLabel.AutoSize = true;
            periodFromLabel.Location = new Point(345, 14);
            periodFromLabel.Text = "Период с";
            // 
            // periodFromPicker
            // 
            periodFromPicker.Name = "periodFromPicker";
            periodFromPicker.Format = DateTimePickerFormat.Short;
            periodFromPicker.Location = new Point(405, 11);
            periodFromPicker.Size = new Size(100, 23);
            periodFromPicker.TabIndex = 10;
            // 
            // periodToLabel
            // 
            periodToLabel.Name = "periodToLabel";
            periodToLabel.AutoSize = true;
            periodToLabel.Location = new Point(512, 14);
            periodToLabel.Text = "по";
            // 
            // periodToPicker
            // 
            periodToPicker.Name = "periodToPicker";
            periodToPicker.Format = DateTimePickerFormat.Short;
            periodToPicker.Location = new Point(535, 11);
            periodToPicker.Size = new Size(100, 23);
            periodToPicker.TabIndex = 11;
            // 
            // showPeriodButton
            // 
            showPeriodButton.Name = "showPeriodButton";
            showPeriodButton.Location = new Point(645, 8);
            showPeriodButton.Size = new Size(90, 28);
            showPeriodButton.TabIndex = 12;
            showPeriodButton.Text = "Показать";
            showPeriodButton.UseVisualStyleBackColor = true;
            showPeriodButton.Click += showPeriodButton_Click;
            // 
            // showAllButton
            // 
            showAllButton.Name = "showAllButton";
            showAllButton.Location = new Point(741, 8);
            showAllButton.Size = new Size(95, 28);
            showAllButton.TabIndex = 13;
            showAllButton.Text = "Все выезды";
            showAllButton.UseVisualStyleBackColor = true;
            showAllButton.Click += showAllButton_Click;
            // 
            // totalsLabel
            // 
            totalsLabel.Name = "totalsLabel";
            totalsLabel.Dock = DockStyle.Bottom;
            totalsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            totalsLabel.Location = new Point(0, 542);
            totalsLabel.Padding = new Padding(8, 0, 0, 0);
            totalsLabel.Size = new Size(1072, 30);
            totalsLabel.Text = "Итого";
            totalsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 600);
            Controls.Add(tabControl);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отдел вневедомственной охраны";
            tabControl.ResumeLayout(false);
            clientsPage.ResumeLayout(false);
            clientsPanel.ResumeLayout(false);
            clientsPanel.PerformLayout();
            apartmentsPage.ResumeLayout(false);
            apartmentsPanel.ResumeLayout(false);
            apartmentsPanel.PerformLayout();
            contractsPage.ResumeLayout(false);
            contractsPanel.ResumeLayout(false);
            contractsPanel.PerformLayout();
            crewsPage.ResumeLayout(false);
            crewsPanel.ResumeLayout(false);
            crewsPanel.PerformLayout();
            calloutsPage.ResumeLayout(false);
            calloutsPanel.ResumeLayout(false);
            calloutsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)clientsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)apartmentsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)contractsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)crewsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)calloutsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage clientsPage;
        private DataGridView clientsGrid;
        private DataGridViewTextBoxColumn clientIdColumn;
        private DataGridViewTextBoxColumn clientNameColumn;
        private DataGridViewTextBoxColumn clientAddressColumn;
        private DataGridViewTextBoxColumn clientPhoneColumn;
        private DataGridViewTextBoxColumn clientPassportColumn;
        private Panel clientsPanel;
        private Button addClientButton;
        private Label clientSearchLabel;
        private TextBox clientSearchBox;
        private TabPage apartmentsPage;
        private DataGridView apartmentsGrid;
        private DataGridViewTextBoxColumn apartmentIdColumn;
        private DataGridViewTextBoxColumn apartmentAddressColumn;
        private DataGridViewTextBoxColumn apartmentFloorColumn;
        private DataGridViewTextBoxColumn apartmentHouseColumn;
        private DataGridViewTextBoxColumn apartmentDoorColumn;
        private DataGridViewTextBoxColumn apartmentBalconyColumn;
        private DataGridViewTextBoxColumn apartmentLockColumn;
        private DataGridViewTextBoxColumn apartmentPlanColumn;
        private DataGridViewTextBoxColumn apartmentContractColumn;
        private Panel apartmentsPanel;
        private Button addApartmentButton;
        private Label apartmentSearchLabel;
        private TextBox apartmentSearchBox;
        private Button planButton;
        private TabPage contractsPage;
        private DataGridView contractsGrid;
        private DataGridViewTextBoxColumn contractIdColumn;
        private DataGridViewTextBoxColumn contractClientColumn;
        private DataGridViewTextBoxColumn contractPeriodColumn;
        private DataGridViewTextBoxColumn contractFineColumn;
        private DataGridViewTextBoxColumn contractRateColumn;
        private DataGridViewTextBoxColumn contractItemsColumn;
        private DataGridViewTextBoxColumn contractTotalColumn;
        private DataGridViewTextBoxColumn contractTermsColumn;
        private Panel contractsPanel;
        private Button addContractButton;
        private TabPage crewsPage;
        private DataGridView crewsGrid;
        private DataGridViewTextBoxColumn crewIdColumn;
        private DataGridViewTextBoxColumn crewCommanderColumn;
        private Panel crewsPanel;
        private Button addCrewButton;
        private TabPage calloutsPage;
        private DataGridView calloutsGrid;
        private DataGridViewTextBoxColumn calloutIdColumn;
        private DataGridViewTextBoxColumn calloutDateColumn;
        private DataGridViewTextBoxColumn calloutApartmentColumn;
        private DataGridViewTextBoxColumn calloutCrewColumn;
        private DataGridViewTextBoxColumn calloutReasonColumn;
        private DataGridViewTextBoxColumn calloutStolenColumn;
        private DataGridViewTextBoxColumn calloutFaultColumn;
        private DataGridViewTextBoxColumn calloutDetentionColumn;
        private DataGridViewTextBoxColumn calloutFineColumn;
        private DataGridViewTextBoxColumn calloutInsuranceColumn;
        private Panel calloutsPanel;
        private Button addCalloutButton;
        private Button completeCalloutButton;
        private Label periodFromLabel;
        private DateTimePicker periodFromPicker;
        private Label periodToLabel;
        private DateTimePicker periodToPicker;
        private Button showPeriodButton;
        private Button showAllButton;
        private Label totalsLabel;
    }
}
