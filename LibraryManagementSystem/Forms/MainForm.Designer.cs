namespace LibraryManagementSystem.Forms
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
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaTopBooks = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series seriesTimesBorrowed = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title titleChartEmpty = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.components = new System.ComponentModel.Container();
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.mnuOverview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAddClassics = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAccountPasswords = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatalogBooks = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatalogMembers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTransactionsBorrow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportsOverdue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.lblOverview = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnOpenDesk = new System.Windows.Forms.Button();
            this.btnOpenReturns = new System.Windows.Forms.Button();
            this.pnlStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBooks = new System.Windows.Forms.Panel();
            this.lblBooksCaption = new System.Windows.Forms.LinkLabel();
            this.lblBooksValue = new System.Windows.Forms.Label();
            this.pnlMembers = new System.Windows.Forms.Panel();
            this.lblMembersCaption = new System.Windows.Forms.LinkLabel();
            this.lblMembersValue = new System.Windows.Forms.Label();
            this.pnlActive = new System.Windows.Forms.Panel();
            this.lblActiveCaption = new System.Windows.Forms.LinkLabel();
            this.lblActiveValue = new System.Windows.Forms.Label();
            this.pnlOverdue = new System.Windows.Forms.Panel();
            this.lblOverdueCaption = new System.Windows.Forms.LinkLabel();
            this.lblOverdueValue = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.TableLayoutPanel();
            this.grpTopBooks = new System.Windows.Forms.Panel();
            this.chartTopBooks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlLate = new System.Windows.Forms.Panel();
            this.lateRows = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLate1 = new System.Windows.Forms.Panel();
            this.lblLateFee1 = new System.Windows.Forms.Label();
            this.picLate1 = new System.Windows.Forms.PictureBox();
            this.pnlLateText1 = new System.Windows.Forms.Panel();
            this.lblLateTitle1 = new System.Windows.Forms.Label();
            this.lblLateDays1 = new System.Windows.Forms.Label();
            this.pnlLate2 = new System.Windows.Forms.Panel();
            this.lblLateFee2 = new System.Windows.Forms.Label();
            this.picLate2 = new System.Windows.Forms.PictureBox();
            this.pnlLateText2 = new System.Windows.Forms.Panel();
            this.lblLateTitle2 = new System.Windows.Forms.Label();
            this.lblLateDays2 = new System.Windows.Forms.Label();
            this.pnlLateHeading = new System.Windows.Forms.Panel();
            this.lblLateHeading = new System.Windows.Forms.Label();
            this.btnOpenOverdue = new System.Windows.Forms.Button();
            this.pnlStatsActions = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnResetData = new System.Windows.Forms.Button();
            this.statusStripMain = new System.Windows.Forms.StatusStrip();
            this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClock = new System.Windows.Forms.Timer (this.components);
            ((System.ComponentModel.ISupportInitialize)(this.chartTopBooks)).BeginInit();
            this.menuStripMain.SuspendLayout();
            this.pnlWelcome.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlBooks.SuspendLayout();
            this.pnlMembers.SuspendLayout();
            this.pnlActive.SuspendLayout();
            this.pnlOverdue.SuspendLayout();
            this.pnlChart.SuspendLayout();
            this.grpTopBooks.SuspendLayout();
            this.pnlLate.SuspendLayout();
            this.lateRows.SuspendLayout();
            this.pnlLate1.SuspendLayout();
            this.pnlLateText1.SuspendLayout();
            this.pnlLate2.SuspendLayout();
            this.pnlLateText2.SuspendLayout();
            this.pnlLateHeading.SuspendLayout();
            this.pnlStatsActions.SuspendLayout();
            this.statusStripMain.SuspendLayout();
            this.SuspendLayout();
            // menuStripMain
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(1120, 48);
            this.menuStripMain.Padding = new System.Windows.Forms.Padding(18, 7, 14, 7);
            this.menuStripMain.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.menuStripMain.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.menuStripMain.AutoSize = false;
            this.mnuOverview.Name = "mnuOverview";
            this.mnuOverview.Text = "&Overview";
            this.mnuOverview.Click += new System.EventHandler(this.mnuViewRefresh_Click);
            this.mnuAddClassics.Name = "mnuAddClassics";
            this.mnuAddClassics.Text = "Add classic collection...";
            this.mnuAddClassics.Click += new System.EventHandler(this.mnuAddClassics_Click);
            this.mnuAddClassics.Visible = false;
            // mnuFile
            //
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAccountPasswords,
            this.mnuAddClassics,
            this.mnuFileLogout,
            this.mnuFileSeparator,
            this.mnuFileExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            //
            // mnuAccountPasswords
            //
            this.mnuAccountPasswords.Name = "mnuAccountPasswords";
            this.mnuAccountPasswords.Size = new System.Drawing.Size(200, 22);
            this.mnuAccountPasswords.Text = "&Account passwords...";
            this.mnuAccountPasswords.Visible = false;
            this.mnuAccountPasswords.Click += new System.EventHandler(this.mnuAccountPasswords_Click);
            //
            // mnuFileLogout
            //
            this.mnuFileLogout.Name = "mnuFileLogout";
            this.mnuFileLogout.Size = new System.Drawing.Size(180, 22);
            this.mnuFileLogout.Text = "&Logout";
            this.mnuFileLogout.Click += new System.EventHandler(this.mnuFileLogout_Click);
            //
            // mnuFileSeparator
            //
            this.mnuFileSeparator.Name = "mnuFileSeparator";
            this.mnuFileSeparator.Size = new System.Drawing.Size(177, 6);
            //
            // mnuFileExit
            //
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(180, 22);
            this.mnuFileExit.Text = "E&xit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            //
            // mnuCatalogBooks
            //
            this.mnuCatalogBooks.Name = "mnuCatalogBooks";
            this.mnuCatalogBooks.Size = new System.Drawing.Size(180, 22);
            this.mnuCatalogBooks.Text = "&Books";
            this.mnuCatalogBooks.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B;
            this.mnuCatalogBooks.Click += new System.EventHandler(this.mnuCatalogBooks_Click);
            //
            // mnuCatalogMembers
            //
            this.mnuCatalogMembers.Name = "mnuCatalogMembers";
            this.mnuCatalogMembers.Size = new System.Drawing.Size(180, 22);
            this.mnuCatalogMembers.Text = "&Members";
            this.mnuCatalogMembers.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M;
            this.mnuCatalogMembers.Click += new System.EventHandler(this.mnuCatalogMembers_Click);
            //
            // mnuTransactionsBorrow
            //
            this.mnuTransactionsBorrow.Name = "mnuTransactionsBorrow";
            this.mnuTransactionsBorrow.Size = new System.Drawing.Size(180, 22);
            this.mnuTransactionsBorrow.Text = "Borrow && &return";
            this.mnuTransactionsBorrow.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L;
            this.mnuTransactionsBorrow.Click += new System.EventHandler(this.mnuTransactionsBorrow_Click);
            //
            // mnuReportsOverdue
            //
            this.mnuReportsOverdue.Name = "mnuReportsOverdue";
            this.mnuReportsOverdue.Size = new System.Drawing.Size(180, 22);
            this.mnuReportsOverdue.Text = "Re&ports";
            this.mnuReportsOverdue.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R;
            this.mnuReportsOverdue.Click += new System.EventHandler(this.mnuReportsOverdue_Click);
            //
            // mnuView
            //
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuViewRefresh});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(44, 20);
            this.mnuView.Text = "&View";
            //
            // mnuViewRefresh
            //
            this.mnuViewRefresh.Name = "mnuViewRefresh";
            this.mnuViewRefresh.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuViewRefresh.Size = new System.Drawing.Size(180, 22);
            this.mnuViewRefresh.Text = "&Refresh dashboard";
            this.mnuViewRefresh.Click += new System.EventHandler(this.mnuViewRefresh_Click);
            //
            // mnuHelp
            //
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHelpAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(44, 20);
            this.mnuHelp.Text = "&Help";
            //
            // mnuHelpAbout
            //
            this.mnuHelpAbout.Name = "mnuHelpAbout";
            this.mnuHelpAbout.Size = new System.Drawing.Size(180, 22);
            this.mnuHelpAbout.Text = "&About...";
            this.mnuHelpAbout.Click += new System.EventHandler(this.mnuHelpAbout_Click);
            //
            this.menuStripMain.Items.Add(this.mnuFile);
            this.mnuFile.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuOverview);
            this.mnuOverview.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuCatalogBooks);
            this.mnuCatalogBooks.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuCatalogMembers);
            this.mnuCatalogMembers.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuTransactionsBorrow);
            this.mnuTransactionsBorrow.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuReportsOverdue);
            this.mnuReportsOverdue.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuView);
            this.mnuView.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuStripMain.Items.Add(this.mnuHelp);
            this.mnuHelp.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.mnuFile.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.mnuFile.Text = " Library   /   &File";
            // pnlWelcome
            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Size = new System.Drawing.Size(1120, 206);
            this.pnlWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWelcome.BackColor = System.Drawing.Color.Black;
            this.pnlWelcome.TabIndex = 1;
            // lblOverview
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Location = new System.Drawing.Point(29, 28);
            this.lblOverview.Size = new System.Drawing.Size(465, 65);
            this.lblOverview.Text = "Library overview";
            this.lblOverview.BackColor = System.Drawing.Color.Transparent;
            this.lblOverview.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblOverview.TabIndex = 0;
            this.pnlWelcome.Controls.Add(this.lblOverview);
            this.lblOverview.Font = new System.Drawing.Font("Georgia", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOverview.AutoEllipsis = true;
            this.lblOverview.UseMnemonic = false;
            // lblWelcome
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Location = new System.Drawing.Point(34, 92);
            this.lblWelcome.Size = new System.Drawing.Size(430, 26);
            this.lblWelcome.Text = "Staff";
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblWelcome.TabIndex = 0;
            this.pnlWelcome.Controls.Add(this.lblWelcome);
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.AutoEllipsis = true;
            this.lblWelcome.UseMnemonic = false;
            // btnOpenDesk
            this.btnOpenDesk.Name = "btnOpenDesk";
            this.btnOpenDesk.Location = new System.Drawing.Point(36, 140);
            this.btnOpenDesk.Size = new System.Drawing.Size(175, 42);
            this.btnOpenDesk.Text = "Borrow a book";
            this.btnOpenDesk.TabIndex = 0;
            this.pnlWelcome.Controls.Add(this.btnOpenDesk);
            this.btnOpenDesk.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnOpenDesk.Click += new System.EventHandler(this.mnuTransactionsBorrow_Click);
            // btnOpenReturns
            this.btnOpenReturns.Name = "btnOpenReturns";
            this.btnOpenReturns.Location = new System.Drawing.Point(224, 140);
            this.btnOpenReturns.Size = new System.Drawing.Size(172, 42);
            this.btnOpenReturns.Text = "Return a book";
            this.btnOpenReturns.TabIndex = 1;
            this.pnlWelcome.Controls.Add(this.btnOpenReturns);
            this.btnOpenReturns.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnOpenReturns.Click += new System.EventHandler(this.btnOpenReturns_Click);
            // pnlStats
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(1120, 95);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Padding = new System.Windows.Forms.Padding(20, 5, 20, 5);
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(22, 28, 35);
            this.pnlStats.TabIndex = 2;
            this.pnlStats.ColumnCount = 4;
            this.pnlStats.RowCount = 1;
            this.pnlStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // pnlBooks
            this.pnlBooks.Name = "pnlBooks";
            this.pnlBooks.Size = new System.Drawing.Size(264, 79);
            this.pnlBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBooks.TabIndex = 0;
            this.pnlStats.Controls.Add(this.pnlBooks, 0, 0);
            // lblBooksCaption
            this.lblBooksCaption.Name = "lblBooksCaption";
            this.lblBooksCaption.Size = new System.Drawing.Size(144, 72);
            this.lblBooksCaption.Text = "Titles";
            this.lblBooksCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBooksCaption.TabIndex = 0;
            this.pnlBooks.Controls.Add(this.lblBooksCaption);
            this.lblBooksCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBooksCaption.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblBooksCaption.LinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblBooksCaption.ActiveLinkColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblBooksCaption.VisitedLinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblBooksCaption.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBooksCaption.TabStop = true;
            this.lblBooksCaption.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.mnuCatalogBooks_Click);
            // lblBooksValue
            this.lblBooksValue.Name = "lblBooksValue";
            this.lblBooksValue.Size = new System.Drawing.Size(90, 72);
            this.lblBooksValue.Text = "-";
            this.lblBooksValue.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblBooksValue.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblBooksValue.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblBooksValue.TabIndex = 0;
            this.pnlBooks.Controls.Add(this.lblBooksValue);
            this.lblBooksValue.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBooksValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblBooksValue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblBooksValue.Click += new System.EventHandler(this.mnuCatalogBooks_Click);
            // pnlMembers
            this.pnlMembers.Name = "pnlMembers";
            this.pnlMembers.Size = new System.Drawing.Size(264, 79);
            this.pnlMembers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMembers.TabIndex = 1;
            this.pnlStats.Controls.Add(this.pnlMembers, 1, 0);
            // lblMembersCaption
            this.lblMembersCaption.Name = "lblMembersCaption";
            this.lblMembersCaption.Size = new System.Drawing.Size(144, 72);
            this.lblMembersCaption.Text = "Members";
            this.lblMembersCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMembersCaption.TabIndex = 0;
            this.pnlMembers.Controls.Add(this.lblMembersCaption);
            this.lblMembersCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMembersCaption.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblMembersCaption.LinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblMembersCaption.ActiveLinkColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblMembersCaption.VisitedLinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblMembersCaption.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMembersCaption.TabStop = true;
            this.lblMembersCaption.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.mnuCatalogMembers_Click);
            // lblMembersValue
            this.lblMembersValue.Name = "lblMembersValue";
            this.lblMembersValue.Size = new System.Drawing.Size(90, 72);
            this.lblMembersValue.Text = "-";
            this.lblMembersValue.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblMembersValue.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblMembersValue.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblMembersValue.TabIndex = 0;
            this.pnlMembers.Controls.Add(this.lblMembersValue);
            this.lblMembersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMembersValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblMembersValue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMembersValue.Click += new System.EventHandler(this.mnuCatalogMembers_Click);
            // pnlActive
            this.pnlActive.Name = "pnlActive";
            this.pnlActive.Size = new System.Drawing.Size(264, 79);
            this.pnlActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActive.TabIndex = 2;
            this.pnlStats.Controls.Add(this.pnlActive, 2, 0);
            // lblActiveCaption
            this.lblActiveCaption.Name = "lblActiveCaption";
            this.lblActiveCaption.Size = new System.Drawing.Size(144, 72);
            this.lblActiveCaption.Text = "Active loans";
            this.lblActiveCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveCaption.TabIndex = 0;
            this.pnlActive.Controls.Add(this.lblActiveCaption);
            this.lblActiveCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblActiveCaption.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblActiveCaption.LinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblActiveCaption.ActiveLinkColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblActiveCaption.VisitedLinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblActiveCaption.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblActiveCaption.TabStop = true;
            this.lblActiveCaption.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.btnOpenReturns_Click);
            // lblActiveValue
            this.lblActiveValue.Name = "lblActiveValue";
            this.lblActiveValue.Size = new System.Drawing.Size(90, 72);
            this.lblActiveValue.Text = "-";
            this.lblActiveValue.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblActiveValue.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblActiveValue.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblActiveValue.TabIndex = 0;
            this.pnlActive.Controls.Add(this.lblActiveValue);
            this.lblActiveValue.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblActiveValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblActiveValue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblActiveValue.Click += new System.EventHandler(this.btnOpenReturns_Click);
            // pnlOverdue
            this.pnlOverdue.Name = "pnlOverdue";
            this.pnlOverdue.Size = new System.Drawing.Size(264, 79);
            this.pnlOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverdue.TabIndex = 3;
            this.pnlStats.Controls.Add(this.pnlOverdue, 3, 0);
            // lblOverdueCaption
            this.lblOverdueCaption.Name = "lblOverdueCaption";
            this.lblOverdueCaption.Size = new System.Drawing.Size(144, 72);
            this.lblOverdueCaption.Text = "Overdue";
            this.lblOverdueCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOverdueCaption.TabIndex = 0;
            this.pnlOverdue.Controls.Add(this.lblOverdueCaption);
            this.lblOverdueCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOverdueCaption.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblOverdueCaption.LinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblOverdueCaption.ActiveLinkColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblOverdueCaption.VisitedLinkColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblOverdueCaption.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOverdueCaption.TabStop = true;
            this.lblOverdueCaption.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.mnuReportsOverdue_Click);
            // lblOverdueValue
            this.lblOverdueValue.Name = "lblOverdueValue";
            this.lblOverdueValue.Size = new System.Drawing.Size(90, 72);
            this.lblOverdueValue.Text = "-";
            this.lblOverdueValue.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblOverdueValue.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblOverdueValue.ForeColor = System.Drawing.Color.FromArgb(255, 159, 132);
            this.lblOverdueValue.TabIndex = 0;
            this.pnlOverdue.Controls.Add(this.lblOverdueValue);
            this.lblOverdueValue.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOverdueValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblOverdueValue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblOverdueValue.Click += new System.EventHandler(this.mnuReportsOverdue_Click);
            // pnlChart
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(1120, 337);
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this.pnlChart.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.pnlChart.TabIndex = 3;
            this.pnlChart.ColumnCount = 2;
            this.pnlChart.RowCount = 1;
            this.pnlChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 47F));
            this.pnlChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53F));
            this.pnlChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // grpTopBooks
            this.grpTopBooks.Name = "grpTopBooks";
            this.grpTopBooks.Size = new System.Drawing.Size(508, 310);
            this.grpTopBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTopBooks.Padding = new System.Windows.Forms.Padding(6, 0, 12, 0);
            this.grpTopBooks.TabIndex = 0;
            this.pnlChart.Controls.Add(this.grpTopBooks, 0, 0);
            chartAreaTopBooks.AxisX.Interval = 1D;
            chartAreaTopBooks.AxisX.LineColor = System.Drawing.Color.Transparent;
            chartAreaTopBooks.AxisX.IsLabelAutoFit = false;
            chartAreaTopBooks.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            chartAreaTopBooks.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            chartAreaTopBooks.AxisX.MajorGrid.Enabled = false;
            chartAreaTopBooks.AxisX.MajorTickMark.Enabled = false;
            chartAreaTopBooks.AxisY.Interval = 1D;
            chartAreaTopBooks.AxisY.LineColor = System.Drawing.Color.Transparent;
            chartAreaTopBooks.AxisY.MajorTickMark.Enabled = false;
            chartAreaTopBooks.AxisY.LabelStyle.Enabled = false;
            chartAreaTopBooks.AxisY.Minimum = 0D;
            chartAreaTopBooks.AxisY.MajorGrid.Enabled = false;
            chartAreaTopBooks.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(54, 62, 71);
            chartAreaTopBooks.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            chartAreaTopBooks.Name = "chartAreaTopBooks";
            this.chartTopBooks.ChartAreas.Add(chartAreaTopBooks);
            this.chartTopBooks.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.chartTopBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTopBooks.Location = new System.Drawing.Point(0, 39);
            this.chartTopBooks.AccessibleName = "Most borrowed books";
            this.chartTopBooks.Name = "chartTopBooks";
            seriesTimesBorrowed.ChartArea = "chartAreaTopBooks";
            seriesTimesBorrowed.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            seriesTimesBorrowed.Color = System.Drawing.Color.FromArgb(244, 177, 90);
            seriesTimesBorrowed.CustomProperties = "PointWidth=0.26";
            seriesTimesBorrowed.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            seriesTimesBorrowed.LabelForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            seriesTimesBorrowed.IsValueShownAsLabel = true;
            seriesTimesBorrowed.Name = "seriesTimesBorrowed";
            this.chartTopBooks.Series.Add(seriesTimesBorrowed);
            this.chartTopBooks.Size = new System.Drawing.Size(994, 277);
            this.chartTopBooks.TabIndex = 0;
            // Switched on by code only when there is no loan at all, so an
            // empty chart is never left on screen without an explanation.
            titleChartEmpty.ForeColor = System.Drawing.Color.LightGray;
            titleChartEmpty.Name = "titleChartEmpty";
            titleChartEmpty.Text = "No book has been borrowed yet, so there is nothing to draw.";
            titleChartEmpty.Visible = false;
            this.chartTopBooks.Titles.Add(titleChartEmpty);
            //
            this.grpTopBooks.Controls.Add(this.chartTopBooks);
            // lblChartTitle
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Location = new System.Drawing.Point(6, 0);
            this.lblChartTitle.Size = new System.Drawing.Size(495, 48);
            this.lblChartTitle.Text = "Most borrowed";
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblChartTitle.TabIndex = 0;
            this.grpTopBooks.Controls.Add(this.lblChartTitle);
            this.lblChartTitle.Font = new System.Drawing.Font("Georgia", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChartTitle.AutoEllipsis = true;
            this.lblChartTitle.UseMnemonic = false;
            this.lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartTitle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            // pnlLate
            this.pnlLate.Name = "pnlLate";
            this.pnlLate.Size = new System.Drawing.Size(568, 310);
            this.pnlLate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLate.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.pnlLate.TabIndex = 1;
            this.pnlChart.Controls.Add(this.pnlLate, 1, 0);
            // lateRows
            this.lateRows.Name = "lateRows";
            this.lateRows.Size = new System.Drawing.Size(540, 262);
            this.lateRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lateRows.TabIndex = 1;
            this.pnlLate.Controls.Add(this.lateRows);
            this.lateRows.ColumnCount = 1;
            this.lateRows.RowCount = 2;
            this.lateRows.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lateRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.lateRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            // pnlLate1
            this.pnlLate1.Name = "pnlLate1";
            this.pnlLate1.Size = new System.Drawing.Size(534, 125);
            this.pnlLate1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLate1.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlLate1.TabIndex = 0;
            this.lateRows.Controls.Add(this.pnlLate1, 0, 0);
            // lblLateFee1
            this.lblLateFee1.Name = "lblLateFee1";
            this.lblLateFee1.Location = new System.Drawing.Point(450, 0);
            this.lblLateFee1.Size = new System.Drawing.Size(84, 110);
            this.lblLateFee1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblLateFee1.TabIndex = 0;
            this.pnlLate1.Controls.Add(this.pnlLateText1);
            this.pnlLate1.Controls.Add(this.lblLateFee1);
            this.lblLateFee1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateFee1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblLateFee1.AutoEllipsis = true;
            this.lblLateFee1.UseMnemonic = false;
            this.lblLateFee1.Dock = System.Windows.Forms.DockStyle.Right;
            // picLate1
            this.picLate1.Name = "picLate1";
            this.picLate1.Size = new System.Drawing.Size(76, 115);
            this.picLate1.Dock = System.Windows.Forms.DockStyle.Left;
            this.picLate1.TabIndex = 0;
            this.pnlLate1.Controls.Add(this.picLate1);
            this.picLate1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLate1.TabStop = false;
            // pnlLateText1
            this.pnlLateText1.Name = "pnlLateText1";
            this.pnlLateText1.Size = new System.Drawing.Size(370, 110);
            this.pnlLateText1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLateText1.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlLateText1.TabIndex = 0;
            // lblLateTitle1
            this.lblLateTitle1.Name = "lblLateTitle1";
            this.lblLateTitle1.Location = new System.Drawing.Point(14, 0);
            this.lblLateTitle1.Size = new System.Drawing.Size(350, 55);
            this.lblLateTitle1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblLateTitle1.TabIndex = 0;
            this.pnlLateText1.Controls.Add(this.lblLateTitle1);
            this.lblLateTitle1.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateTitle1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblLateTitle1.AutoEllipsis = true;
            this.lblLateTitle1.UseMnemonic = false;
            this.lblLateTitle1.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblLateDays1
            this.lblLateDays1.Name = "lblLateDays1";
            this.lblLateDays1.Location = new System.Drawing.Point(14, 55);
            this.lblLateDays1.Size = new System.Drawing.Size(350, 53);
            this.lblLateDays1.ForeColor = System.Drawing.Color.FromArgb(255, 159, 132);
            this.lblLateDays1.TabIndex = 0;
            this.pnlLateText1.Controls.Add(this.lblLateDays1);
            this.lblLateDays1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateDays1.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblLateDays1.AutoEllipsis = true;
            this.lblLateDays1.UseMnemonic = false;
            this.lblLateDays1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblLateDays1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            // pnlLate2
            this.pnlLate2.Name = "pnlLate2";
            this.pnlLate2.Size = new System.Drawing.Size(534, 125);
            this.pnlLate2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLate2.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlLate2.TabIndex = 0;
            this.lateRows.Controls.Add(this.pnlLate2, 0, 1);
            // lblLateFee2
            this.lblLateFee2.Name = "lblLateFee2";
            this.lblLateFee2.Location = new System.Drawing.Point(450, 0);
            this.lblLateFee2.Size = new System.Drawing.Size(84, 110);
            this.lblLateFee2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblLateFee2.TabIndex = 0;
            this.pnlLate2.Controls.Add(this.pnlLateText2);
            this.pnlLate2.Controls.Add(this.lblLateFee2);
            this.lblLateFee2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateFee2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblLateFee2.AutoEllipsis = true;
            this.lblLateFee2.UseMnemonic = false;
            this.lblLateFee2.Dock = System.Windows.Forms.DockStyle.Right;
            // picLate2
            this.picLate2.Name = "picLate2";
            this.picLate2.Size = new System.Drawing.Size(76, 115);
            this.picLate2.Dock = System.Windows.Forms.DockStyle.Left;
            this.picLate2.TabIndex = 0;
            this.pnlLate2.Controls.Add(this.picLate2);
            this.picLate2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLate2.TabStop = false;
            // pnlLateText2
            this.pnlLateText2.Name = "pnlLateText2";
            this.pnlLateText2.Size = new System.Drawing.Size(370, 110);
            this.pnlLateText2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLateText2.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlLateText2.TabIndex = 0;
            // lblLateTitle2
            this.lblLateTitle2.Name = "lblLateTitle2";
            this.lblLateTitle2.Location = new System.Drawing.Point(14, 0);
            this.lblLateTitle2.Size = new System.Drawing.Size(350, 55);
            this.lblLateTitle2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblLateTitle2.TabIndex = 0;
            this.pnlLateText2.Controls.Add(this.lblLateTitle2);
            this.lblLateTitle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateTitle2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblLateTitle2.AutoEllipsis = true;
            this.lblLateTitle2.UseMnemonic = false;
            this.lblLateTitle2.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblLateDays2
            this.lblLateDays2.Name = "lblLateDays2";
            this.lblLateDays2.Location = new System.Drawing.Point(14, 55);
            this.lblLateDays2.Size = new System.Drawing.Size(350, 53);
            this.lblLateDays2.ForeColor = System.Drawing.Color.FromArgb(255, 159, 132);
            this.lblLateDays2.TabIndex = 0;
            this.pnlLateText2.Controls.Add(this.lblLateDays2);
            this.lblLateDays2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateDays2.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblLateDays2.AutoEllipsis = true;
            this.lblLateDays2.UseMnemonic = false;
            this.lblLateDays2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblLateDays2.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            // pnlLateHeading
            this.pnlLateHeading.Name = "pnlLateHeading";
            this.pnlLateHeading.Size = new System.Drawing.Size(540, 48);
            this.pnlLateHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLateHeading.TabIndex = 0;
            this.pnlLate.Controls.Add(this.pnlLateHeading);
            // lblLateHeading
            this.lblLateHeading.Name = "lblLateHeading";
            this.lblLateHeading.Location = new System.Drawing.Point(0, 0);
            this.lblLateHeading.Size = new System.Drawing.Size(238, 48);
            this.lblLateHeading.Text = "Overdue loans";
            this.lblLateHeading.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblLateHeading.TabIndex = 0;
            this.pnlLateHeading.Controls.Add(this.lblLateHeading);
            this.lblLateHeading.Font = new System.Drawing.Font("Georgia", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLateHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLateHeading.AutoEllipsis = true;
            this.lblLateHeading.UseMnemonic = false;
            // btnOpenOverdue
            this.btnOpenOverdue.Name = "btnOpenOverdue";
            this.btnOpenOverdue.Location = new System.Drawing.Point(417, 5);
            this.btnOpenOverdue.Size = new System.Drawing.Size(122, 38);
            this.btnOpenOverdue.Text = "View report";
            this.btnOpenOverdue.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnOpenOverdue.TabIndex = 0;
            this.pnlLateHeading.Controls.Add(this.btnOpenOverdue);
            this.btnOpenOverdue.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnOpenOverdue.Click += new System.EventHandler(this.mnuReportsOverdue_Click);
            // pnlStatsActions
            this.pnlStatsActions.Name = "pnlStatsActions";
            this.pnlStatsActions.Size = new System.Drawing.Size(1120, 49);
            this.pnlStatsActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatsActions.BackColor = System.Drawing.Color.FromArgb(22, 28, 35);
            this.pnlStatsActions.TabIndex = 4;
            // btnRefresh
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Location = new System.Drawing.Point(22, 7);
            this.btnRefresh.Size = new System.Drawing.Size(100, 35);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.TabIndex = 0;
            this.pnlStatsActions.Controls.Add(this.btnRefresh);
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // btnResetData
            this.btnResetData.Name = "btnResetData";
            this.btnResetData.Location = new System.Drawing.Point(940, 7);
            this.btnResetData.Size = new System.Drawing.Size(156, 35);
            this.btnResetData.Text = "Reset sample data";
            this.btnResetData.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnResetData.TabIndex = 1;
            this.pnlStatsActions.Controls.Add(this.btnResetData);
            this.btnResetData.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnResetData.Click += new System.EventHandler(this.btnResetData_Click);
            this.btnResetData.ForeColor = System.Drawing.Color.Firebrick;
            this.btnResetData.Visible = false;
            // statusStripMain
            this.statusStripMain.Name = "statusStripMain";
            this.statusStripMain.Location = new System.Drawing.Point(144, 7);
            this.statusStripMain.Size = new System.Drawing.Size(775, 35);
            this.statusStripMain.Dock = System.Windows.Forms.DockStyle.None;
            this.statusStripMain.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.statusStripMain.BackColor = System.Drawing.Color.FromArgb(22, 28, 35);
            this.statusStripMain.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.statusStripMain.TabIndex = 0;
            this.pnlStatsActions.Controls.Add(this.statusStripMain);
            this.statusStripMain.AutoSize = false;
            this.statusStripMain.SizingGrip = false;
            this.statusStripMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblStatusUser.Name = "lblStatusUser";
            this.statusStripMain.Items.Add(this.lblStatusUser);
            this.lblStatusClock.Name = "lblStatusClock";
            this.statusStripMain.Items.Add(this.lblStatusClock);
            this.lblStatusUser.Spring = true;
            this.lblStatusUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // timerClock
            //
            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlWelcome);
            this.Controls.Add(this.pnlStatsActions);
            this.Controls.Add(this.menuStripMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStripMain;
            this.MinimumSize = new System.Drawing.Size(960, 660);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Management System";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.statusStripMain.ResumeLayout(false);
            this.pnlStatsActions.ResumeLayout(false);
            this.pnlLateHeading.ResumeLayout(false);
            this.pnlLateText2.ResumeLayout(false);
            this.pnlLate2.ResumeLayout(false);
            this.pnlLateText1.ResumeLayout(false);
            this.pnlLate1.ResumeLayout(false);
            this.lateRows.ResumeLayout(false);
            this.pnlLate.ResumeLayout(false);
            this.grpTopBooks.ResumeLayout(false);
            this.pnlChart.ResumeLayout(false);
            this.pnlOverdue.ResumeLayout(false);
            this.pnlActive.ResumeLayout(false);
            this.pnlMembers.ResumeLayout(false);
            this.pnlBooks.ResumeLayout(false);
            this.pnlStats.ResumeLayout(false);
            this.pnlWelcome.ResumeLayout(false);
            this.menuStripMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartTopBooks)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem mnuOverview;
        private System.Windows.Forms.ToolStripMenuItem mnuAddClassics;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuAccountPasswords;
        private System.Windows.Forms.ToolStripMenuItem mnuFileLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuCatalogBooks;
        private System.Windows.Forms.ToolStripMenuItem mnuCatalogMembers;
        private System.Windows.Forms.ToolStripMenuItem mnuTransactionsBorrow;
        private System.Windows.Forms.ToolStripMenuItem mnuReportsOverdue;
        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuViewRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuHelpAbout;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator;
        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnOpenDesk;
        private System.Windows.Forms.Button btnOpenReturns;
        private System.Windows.Forms.TableLayoutPanel pnlStats;
        private System.Windows.Forms.Panel pnlBooks;
        private System.Windows.Forms.LinkLabel lblBooksCaption;
        private System.Windows.Forms.Label lblBooksValue;
        private System.Windows.Forms.Panel pnlMembers;
        private System.Windows.Forms.LinkLabel lblMembersCaption;
        private System.Windows.Forms.Label lblMembersValue;
        private System.Windows.Forms.Panel pnlActive;
        private System.Windows.Forms.LinkLabel lblActiveCaption;
        private System.Windows.Forms.Label lblActiveValue;
        private System.Windows.Forms.Panel pnlOverdue;
        private System.Windows.Forms.LinkLabel lblOverdueCaption;
        private System.Windows.Forms.Label lblOverdueValue;
        private System.Windows.Forms.TableLayoutPanel pnlChart;
        private System.Windows.Forms.Panel grpTopBooks;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopBooks;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Panel pnlLate;
        private System.Windows.Forms.TableLayoutPanel lateRows;
        private System.Windows.Forms.Panel pnlLate1;
        private System.Windows.Forms.Label lblLateFee1;
        private System.Windows.Forms.PictureBox picLate1;
        private System.Windows.Forms.Panel pnlLateText1;
        private System.Windows.Forms.Label lblLateTitle1;
        private System.Windows.Forms.Label lblLateDays1;
        private System.Windows.Forms.Panel pnlLate2;
        private System.Windows.Forms.Label lblLateFee2;
        private System.Windows.Forms.PictureBox picLate2;
        private System.Windows.Forms.Panel pnlLateText2;
        private System.Windows.Forms.Label lblLateTitle2;
        private System.Windows.Forms.Label lblLateDays2;
        private System.Windows.Forms.Panel pnlLateHeading;
        private System.Windows.Forms.Label lblLateHeading;
        private System.Windows.Forms.Button btnOpenOverdue;
        private System.Windows.Forms.Panel pnlStatsActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnResetData;
        private System.Windows.Forms.StatusStrip statusStripMain;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusClock;
        private System.Windows.Forms.Timer timerClock;
    }
}
