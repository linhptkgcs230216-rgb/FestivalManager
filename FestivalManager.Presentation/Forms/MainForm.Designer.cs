#nullable enable
namespace FestivalManager.Presentation.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        headerPanel = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        splitMain = new SplitContainer();
        editorPanel = new Panel();
        inputTitleLabel = new Label();
        commonGroup = new GroupBox();
        idLabel = new Label();
        txtPersonId = new TextBox();
        btnLoad = new Button();
        nameLabel = new Label();
        txtName = new TextBox();
        telephoneLabel = new Label();
        txtTelephone = new TextBox();
        emailLabel = new Label();
        txtEmail = new TextBox();
        roleLabel = new Label();
        cboRole = new ComboBox();
        grpPerformer = new GroupBox();
        feeLabel = new Label();
        txtFee = new TextBox();
        genresLabel = new Label();
        txtGenres = new TextBox();
        grpCrew = new GroupBox();
        rateLabel = new Label();
        txtRate = new TextBox();
        employmentLabel = new Label();
        cboEmployment = new ComboBox();
        hoursLabel = new Label();
        txtHours = new TextBox();
        grpVendor = new GroupBox();
        categoriesLabel = new Label();
        txtCategories = new TextBox();
        btnAdd = new Button();
        btnEdit = new Button();
        btnClear = new Button();
        resultsPanel = new Panel();
        resultsTable = new TableLayoutPanel();
        resultsTitleLabel = new Label();
        toolbarPanel = new Panel();
        filterLabel = new Label();
        cboFilter = new ComboBox();
        searchLabel = new Label();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        btnExit = new Button();
        grdPeople = new DataGridView();
        lblStatus = new Label();
        headerPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        editorPanel.SuspendLayout();
        commonGroup.SuspendLayout();
        grpPerformer.SuspendLayout();
        grpCrew.SuspendLayout();
        grpVendor.SuspendLayout();
        resultsPanel.SuspendLayout();
        resultsTable.SuspendLayout();
        toolbarPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grdPeople).BeginInit();
        SuspendLayout();
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.FromArgb(34, 67, 82);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1280, 76);
        headerPanel.TabIndex = 1;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(20, 10);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(259, 41);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Festival Manager";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 9F);
        subtitleLabel.ForeColor = Color.FromArgb(221, 232, 237);
        subtitleLabel.Location = new Point(23, 51);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(107, 20);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "People records";
        // 
        // splitMain
        // 
        splitMain.BackColor = Color.FromArgb(220, 226, 235);
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 76);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.Controls.Add(editorPanel);
        splitMain.Panel1MinSize = 430;
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(resultsPanel);
        splitMain.Panel2MinSize = 550;
        splitMain.Size = new Size(1280, 744);
        splitMain.SplitterDistance = 450;
        splitMain.SplitterWidth = 6;
        splitMain.TabIndex = 0;
        // 
        // editorPanel
        // 
        editorPanel.AutoScroll = true;
        editorPanel.BackColor = Color.FromArgb(245, 247, 250);
        editorPanel.Controls.Add(inputTitleLabel);
        editorPanel.Controls.Add(commonGroup);
        editorPanel.Controls.Add(grpPerformer);
        editorPanel.Controls.Add(grpCrew);
        editorPanel.Controls.Add(grpVendor);
        editorPanel.Controls.Add(btnAdd);
        editorPanel.Controls.Add(btnEdit);
        editorPanel.Controls.Add(btnClear);
        editorPanel.Dock = DockStyle.Fill;
        editorPanel.Location = new Point(0, 0);
        editorPanel.Name = "editorPanel";
        editorPanel.Padding = new Padding(14);
        editorPanel.Size = new Size(450, 744);
        editorPanel.TabIndex = 0;
        // 
        // inputTitleLabel
        // 
        inputTitleLabel.AutoSize = true;
        inputTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        inputTitleLabel.ForeColor = Color.FromArgb(34, 67, 82);
        inputTitleLabel.Location = new Point(16, 16);
        inputTitleLabel.Name = "inputTitleLabel";
        inputTitleLabel.Size = new Size(226, 35);
        inputTitleLabel.TabIndex = 0;
        inputTitleLabel.Text = "Input information";
        // 
        // commonGroup
        // 
        commonGroup.Controls.Add(idLabel);
        commonGroup.Controls.Add(txtPersonId);
        commonGroup.Controls.Add(btnLoad);
        commonGroup.Controls.Add(nameLabel);
        commonGroup.Controls.Add(txtName);
        commonGroup.Controls.Add(telephoneLabel);
        commonGroup.Controls.Add(txtTelephone);
        commonGroup.Controls.Add(emailLabel);
        commonGroup.Controls.Add(txtEmail);
        commonGroup.Controls.Add(roleLabel);
        commonGroup.Controls.Add(cboRole);
        commonGroup.Location = new Point(14, 52);
        commonGroup.Name = "commonGroup";
        commonGroup.Size = new Size(390, 250);
        commonGroup.TabIndex = 1;
        commonGroup.TabStop = false;
        commonGroup.Text = "Person details";
        // 
        // idLabel
        // 
        idLabel.Location = new Point(16, 30);
        idLabel.Name = "idLabel";
        idLabel.Size = new Size(100, 24);
        idLabel.TabIndex = 0;
        idLabel.Text = "Person ID";
        // 
        // txtPersonId
        // 
        txtPersonId.BackColor = Color.White;
        txtPersonId.Location = new Point(122, 30);
        txtPersonId.Name = "txtPersonId";
        txtPersonId.PlaceholderText = "Enter ID";
        txtPersonId.Size = new Size(174, 27);
        txtPersonId.TabIndex = 1;
        // 
        // btnLoad
        // 
        btnLoad.Location = new Point(304, 29);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(63, 29);
        btnLoad.TabIndex = 2;
        btnLoad.Text = "Load";
        // 
        // nameLabel
        // 
        nameLabel.Location = new Point(16, 68);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(100, 24);
        nameLabel.TabIndex = 3;
        nameLabel.Text = "Name";
        // 
        // txtName
        // 
        txtName.Location = new Point(122, 68);
        txtName.Name = "txtName";
        txtName.Size = new Size(245, 27);
        txtName.TabIndex = 4;
        // 
        // telephoneLabel
        // 
        telephoneLabel.Location = new Point(16, 106);
        telephoneLabel.Name = "telephoneLabel";
        telephoneLabel.Size = new Size(100, 24);
        telephoneLabel.TabIndex = 5;
        telephoneLabel.Text = "Telephone";
        // 
        // txtTelephone
        // 
        txtTelephone.Location = new Point(122, 106);
        txtTelephone.MaxLength = 16;
        txtTelephone.Name = "txtTelephone";
        txtTelephone.PlaceholderText = "0912345678 or +84912345678";
        txtTelephone.Size = new Size(245, 27);
        txtTelephone.TabIndex = 6;
        // 
        // emailLabel
        // 
        emailLabel.Location = new Point(16, 144);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(100, 24);
        emailLabel.TabIndex = 7;
        emailLabel.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(122, 144);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "name@gre.ac.uk";
        txtEmail.Size = new Size(245, 27);
        txtEmail.TabIndex = 8;
        // 
        // roleLabel
        // 
        roleLabel.Location = new Point(16, 182);
        roleLabel.Name = "roleLabel";
        roleLabel.Size = new Size(100, 24);
        roleLabel.TabIndex = 9;
        roleLabel.Text = "Role";
        // 
        // cboRole
        // 
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRole.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
        cboRole.Location = new Point(122, 182);
        cboRole.Name = "cboRole";
        cboRole.Size = new Size(245, 28);
        cboRole.TabIndex = 10;
        // 
        // grpPerformer
        // 
        grpPerformer.Controls.Add(feeLabel);
        grpPerformer.Controls.Add(txtFee);
        grpPerformer.Controls.Add(genresLabel);
        grpPerformer.Controls.Add(txtGenres);
        grpPerformer.Location = new Point(14, 312);
        grpPerformer.Name = "grpPerformer";
        grpPerformer.Size = new Size(390, 116);
        grpPerformer.TabIndex = 2;
        grpPerformer.TabStop = false;
        grpPerformer.Text = "Performer details";
        // 
        // feeLabel
        // 
        feeLabel.Location = new Point(16, 28);
        feeLabel.Name = "feeLabel";
        feeLabel.Size = new Size(100, 24);
        feeLabel.TabIndex = 0;
        feeLabel.Text = "Fee";
        // 
        // txtFee
        // 
        txtFee.Location = new Point(122, 28);
        txtFee.Name = "txtFee";
        txtFee.Size = new Size(245, 27);
        txtFee.TabIndex = 1;
        // 
        // genresLabel
        // 
        genresLabel.Location = new Point(16, 66);
        genresLabel.Name = "genresLabel";
        genresLabel.Size = new Size(100, 24);
        genresLabel.TabIndex = 2;
        genresLabel.Text = "Genres (2)";
        // 
        // txtGenres
        // 
        txtGenres.Location = new Point(122, 66);
        txtGenres.Name = "txtGenres";
        txtGenres.Size = new Size(245, 27);
        txtGenres.TabIndex = 3;
        // 
        // grpCrew
        // 
        grpCrew.Controls.Add(rateLabel);
        grpCrew.Controls.Add(txtRate);
        grpCrew.Controls.Add(employmentLabel);
        grpCrew.Controls.Add(cboEmployment);
        grpCrew.Controls.Add(hoursLabel);
        grpCrew.Controls.Add(txtHours);
        grpCrew.Location = new Point(14, 312);
        grpCrew.Name = "grpCrew";
        grpCrew.Size = new Size(390, 154);
        grpCrew.TabIndex = 3;
        grpCrew.TabStop = false;
        grpCrew.Text = "Crew details";
        grpCrew.Visible = false;
        // 
        // rateLabel
        // 
        rateLabel.Location = new Point(16, 24);
        rateLabel.Name = "rateLabel";
        rateLabel.Size = new Size(100, 24);
        rateLabel.TabIndex = 0;
        rateLabel.Text = "Hourly rate";
        // 
        // txtRate
        // 
        txtRate.Location = new Point(122, 24);
        txtRate.Name = "txtRate";
        txtRate.Size = new Size(245, 27);
        txtRate.TabIndex = 1;
        // 
        // employmentLabel
        // 
        employmentLabel.Location = new Point(16, 60);
        employmentLabel.Name = "employmentLabel";
        employmentLabel.Size = new Size(100, 24);
        employmentLabel.TabIndex = 2;
        employmentLabel.Text = "Employment";
        // 
        // cboEmployment
        // 
        cboEmployment.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmployment.Items.AddRange(new object[] { "FullTime", "PartTime" });
        cboEmployment.Location = new Point(122, 60);
        cboEmployment.Name = "cboEmployment";
        cboEmployment.Size = new Size(245, 28);
        cboEmployment.TabIndex = 3;
        // 
        // hoursLabel
        // 
        hoursLabel.Location = new Point(16, 96);
        hoursLabel.Name = "hoursLabel";
        hoursLabel.Size = new Size(100, 24);
        hoursLabel.TabIndex = 4;
        hoursLabel.Text = "Weekly hours";
        // 
        // txtHours
        // 
        txtHours.Location = new Point(122, 96);
        txtHours.Name = "txtHours";
        txtHours.Size = new Size(245, 27);
        txtHours.TabIndex = 5;
        // 
        // grpVendor
        // 
        grpVendor.Controls.Add(categoriesLabel);
        grpVendor.Controls.Add(txtCategories);
        grpVendor.Location = new Point(14, 312);
        grpVendor.Name = "grpVendor";
        grpVendor.Size = new Size(390, 78);
        grpVendor.TabIndex = 4;
        grpVendor.TabStop = false;
        grpVendor.Text = "Vendor details";
        grpVendor.Visible = false;
        // 
        // categoriesLabel
        // 
        categoriesLabel.Location = new Point(16, 28);
        categoriesLabel.Name = "categoriesLabel";
        categoriesLabel.Size = new Size(100, 24);
        categoriesLabel.TabIndex = 0;
        categoriesLabel.Text = "Categories";
        // 
        // txtCategories
        // 
        txtCategories.Location = new Point(122, 28);
        txtCategories.Name = "txtCategories";
        txtCategories.Size = new Size(245, 27);
        txtCategories.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(14, 480);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(82, 34);
        btnAdd.TabIndex = 5;
        btnAdd.Text = "Add";
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(104, 480);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(82, 34);
        btnEdit.TabIndex = 6;
        btnEdit.Text = "Update";
        // 
        // btnClear
        // 
        btnClear.Location = new Point(194, 480);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(82, 34);
        btnClear.TabIndex = 7;
        btnClear.Text = "Clear";
        // 
        // resultsPanel
        // 
        resultsPanel.BackColor = Color.White;
        resultsPanel.Controls.Add(resultsTable);
        resultsPanel.Dock = DockStyle.Fill;
        resultsPanel.Location = new Point(0, 0);
        resultsPanel.Name = "resultsPanel";
        resultsPanel.Padding = new Padding(16);
        resultsPanel.Size = new Size(824, 744);
        resultsPanel.TabIndex = 0;
        // 
        // resultsTable
        // 
        resultsTable.BackColor = Color.White;
        resultsTable.ColumnCount = 1;
        resultsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        resultsTable.Controls.Add(resultsTitleLabel, 0, 0);
        resultsTable.Controls.Add(toolbarPanel, 0, 1);
        resultsTable.Controls.Add(grdPeople, 0, 2);
        resultsTable.Controls.Add(lblStatus, 0, 3);
        resultsTable.Dock = DockStyle.Fill;
        resultsTable.Location = new Point(16, 16);
        resultsTable.Name = "resultsTable";
        resultsTable.RowCount = 4;
        resultsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        resultsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        resultsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        resultsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        resultsTable.Size = new Size(792, 712);
        resultsTable.TabIndex = 0;
        // 
        // resultsTitleLabel
        // 
        resultsTitleLabel.Dock = DockStyle.Fill;
        resultsTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        resultsTitleLabel.ForeColor = Color.FromArgb(34, 67, 82);
        resultsTitleLabel.Location = new Point(3, 0);
        resultsTitleLabel.Name = "resultsTitleLabel";
        resultsTitleLabel.Size = new Size(786, 42);
        resultsTitleLabel.TabIndex = 0;
        resultsTitleLabel.Text = "Results";
        resultsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // toolbarPanel
        // 
        toolbarPanel.Controls.Add(filterLabel);
        toolbarPanel.Controls.Add(cboFilter);
        toolbarPanel.Controls.Add(searchLabel);
        toolbarPanel.Controls.Add(txtSearch);
        toolbarPanel.Controls.Add(btnSearch);
        toolbarPanel.Controls.Add(btnDelete);
        toolbarPanel.Controls.Add(btnRefresh);
        toolbarPanel.Controls.Add(btnExit);
        toolbarPanel.Dock = DockStyle.Fill;
        toolbarPanel.Location = new Point(3, 45);
        toolbarPanel.Name = "toolbarPanel";
        toolbarPanel.Size = new Size(786, 48);
        toolbarPanel.TabIndex = 1;
        // 
        // filterLabel
        // 
        filterLabel.Location = new Point(0, 10);
        filterLabel.Name = "filterLabel";
        filterLabel.Size = new Size(40, 24);
        filterLabel.TabIndex = 0;
        filterLabel.Text = "Role";
        // 
        // cboFilter
        // 
        cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFilter.Items.AddRange(new object[] { "All roles", "Performer", "Crew", "Vendor" });
        cboFilter.Location = new Point(46, 7);
        cboFilter.Name = "cboFilter";
        cboFilter.Size = new Size(130, 28);
        cboFilter.TabIndex = 1;
        // 
        // searchLabel
        // 
        searchLabel.Location = new Point(190, 10);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(55, 24);
        searchLabel.TabIndex = 2;
        searchLabel.Text = "Search";
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(250, 7);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(190, 27);
        txtSearch.TabIndex = 3;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(446, 5);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(82, 32);
        btnSearch.TabIndex = 4;
        btnSearch.Text = "Search";
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(538, 5);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(82, 32);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Delete";
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(630, 5);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(82, 32);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "Refresh";
        // 
        // btnExit
        // 
        btnExit.Location = new Point(708, 5);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(82, 32);
        btnExit.TabIndex = 7;
        btnExit.Text = "Close";
        // 
        // grdPeople
        // 
        grdPeople.AllowUserToAddRows = false;
        grdPeople.AllowUserToDeleteRows = false;
        grdPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grdPeople.BackgroundColor = Color.White;
        grdPeople.ColumnHeadersHeight = 32;
        grdPeople.Dock = DockStyle.Fill;
        grdPeople.EnableHeadersVisualStyles = false;
        grdPeople.GridColor = Color.FromArgb(220, 226, 235);
        grdPeople.Location = new Point(3, 99);
        grdPeople.MultiSelect = false;
        grdPeople.Name = "grdPeople";
        grdPeople.ReadOnly = true;
        grdPeople.RowHeadersVisible = false;
        grdPeople.RowHeadersWidth = 51;
        grdPeople.RowTemplate.Height = 32;
        grdPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grdPeople.Size = new Size(786, 580);
        grdPeople.TabIndex = 2;
        // 
        // lblStatus
        // 
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Location = new Point(3, 682);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(786, 30);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "0 records";
        // 
        // MainForm
        // 
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1280, 820);
        Controls.Add(splitMain);
        Controls.Add(headerPanel);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1120, 740);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Festival Manager";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        editorPanel.ResumeLayout(false);
        editorPanel.PerformLayout();
        commonGroup.ResumeLayout(false);
        commonGroup.PerformLayout();
        grpPerformer.ResumeLayout(false);
        grpPerformer.PerformLayout();
        grpCrew.ResumeLayout(false);
        grpCrew.PerformLayout();
        grpVendor.ResumeLayout(false);
        grpVendor.PerformLayout();
        resultsPanel.ResumeLayout(false);
        resultsTable.ResumeLayout(false);
        toolbarPanel.ResumeLayout(false);
        toolbarPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grdPeople).EndInit();
        ResumeLayout(false);
    }

    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private SplitContainer splitMain = null!;
    private Panel editorPanel = null!;
    private Label inputTitleLabel = null!;
    private GroupBox commonGroup = null!;
    private Label idLabel = null!;
    private TextBox txtPersonId = null!;
    private Button btnLoad = null!;
    private Label nameLabel = null!;
    private TextBox txtName = null!;
    private Label telephoneLabel = null!;
    private TextBox txtTelephone = null!;
    private Label emailLabel = null!;
    private TextBox txtEmail = null!;
    private Label roleLabel = null!;
    private ComboBox cboRole = null!;
    private GroupBox grpPerformer = null!;
    private Label feeLabel = null!;
    private TextBox txtFee = null!;
    private Label genresLabel = null!;
    private TextBox txtGenres = null!;
    private GroupBox grpCrew = null!;
    private Label rateLabel = null!;
    private TextBox txtRate = null!;
    private Label employmentLabel = null!;
    private ComboBox cboEmployment = null!;
    private Label hoursLabel = null!;
    private TextBox txtHours = null!;
    private GroupBox grpVendor = null!;
    private Label categoriesLabel = null!;
    private TextBox txtCategories = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnClear = null!;
    private Panel resultsPanel = null!;
    private TableLayoutPanel resultsTable = null!;
    private Label resultsTitleLabel = null!;
    private Panel toolbarPanel = null!;
    private Label filterLabel = null!;
    private ComboBox cboFilter = null!;
    private Label searchLabel = null!;
    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
    private Button btnExit = null!;
    private DataGridView grdPeople = null!;
    private DataGridViewTextBoxColumn idColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn telephoneColumn = null!;
    private DataGridViewTextBoxColumn emailColumn = null!;
    private DataGridViewTextBoxColumn roleColumn = null!;
    private DataGridViewTextBoxColumn detailsColumn = null!;
    private Label lblStatus = null!;
}
