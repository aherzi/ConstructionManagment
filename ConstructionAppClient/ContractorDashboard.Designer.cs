namespace ConstructionAppClient
{
    partial class ContractorDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblPortal = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnMySites = new System.Windows.Forms.Button();
            this.btnAssignWorkers = new System.Windows.Forms.Button();
            this.btnReviewUpdates = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tblSummary = new System.Windows.Forms.TableLayoutPanel();
            this.pnlActiveSites = new System.Windows.Forms.Panel();
            this.lblActiveSitesValue = new System.Windows.Forms.Label();
            this.lblActiveSites = new System.Windows.Forms.Label();
            this.pnlPendingReviews = new System.Windows.Forms.Panel();
            this.lblPendingReviewsValue = new System.Windows.Forms.Label();
            this.lblPendingReviews = new System.Windows.Forms.Label();
            this.pnlWorkers = new System.Windows.Forms.Panel();
            this.lblWorkersValue = new System.Windows.Forms.Label();
            this.lblWorkers = new System.Windows.Forms.Label();
            this.pnlCompletedPhases = new System.Windows.Forms.Panel();
            this.lblCompletedPhasesValue = new System.Windows.Forms.Label();
            this.lblCompletedPhases = new System.Windows.Forms.Label();
            this.lblContractorName = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSites = new System.Windows.Forms.Label();
            this.l = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CurrentPhase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSelectionHint = new System.Windows.Forms.Label();
            this.btnReviewPendingUpdates = new System.Windows.Forms.Button();
            this.pnlPages = new System.Windows.Forms.Panel();
            this.pnlAssignWorkers = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblAssignWorker = new System.Windows.Forms.Label();
            this.btnAssignWorker = new System.Windows.Forms.Button();
            this.cboxSite = new System.Windows.Forms.ComboBox();
            this.lblChooseWorker = new System.Windows.Forms.Label();
            this.cboxAssignWorker = new System.Windows.Forms.ComboBox();
            this.pnlMySites = new System.Windows.Forms.Panel();
            this.btnClearSites = new System.Windows.Forms.Button();
            this.lviewSites = new System.Windows.Forms.ListView();
            this.SiteName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SiteAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CompletitionDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnCreateSite = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblMySites = new System.Windows.Forms.Label();
            this.pnlReviewUpdates = new System.Windows.Forms.Panel();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnApprove = new System.Windows.Forms.Button();
            this.pnlUpdateDetails = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlUpdateList = new System.Windows.Forms.Panel();
            this.dgvPendingUpdates = new System.Windows.Forms.DataGridView();
            this.pnlSelectSite = new System.Windows.Forms.Panel();
            this.lblSelectSite = new System.Windows.Forms.Label();
            this.cboxSelectSite = new System.Windows.Forms.ComboBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tblSummary.SuspendLayout();
            this.pnlActiveSites.SuspendLayout();
            this.pnlPendingReviews.SuspendLayout();
            this.pnlWorkers.SuspendLayout();
            this.pnlCompletedPhases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlPages.SuspendLayout();
            this.pnlAssignWorkers.SuspendLayout();
            this.pnlMySites.SuspendLayout();
            this.pnlReviewUpdates.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.pnlUpdateDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlUpdateList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingUpdates)).BeginInit();
            this.pnlSelectSite.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.lblPortal);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1180, 72);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBrand.Location = new System.Drawing.Point(28, 21);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(370, 32);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "Construction Manager";
            // 
            // lblPortal
            // 
            this.lblPortal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPortal.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPortal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblPortal.Location = new System.Drawing.Point(928, 26);
            this.lblPortal.Name = "lblPortal";
            this.lblPortal.Size = new System.Drawing.Size(224, 25);
            this.lblPortal.TabIndex = 1;
            this.lblPortal.Text = "Contractor Portal";
            this.lblPortal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnMySites);
            this.pnlSidebar.Controls.Add(this.btnAssignWorkers);
            this.pnlSidebar.Controls.Add(this.btnReviewUpdates);
            this.pnlSidebar.Controls.Add(this.btnLogOut);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 72);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(244, 688);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnDashboard.Location = new System.Drawing.Point(16, 22);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(212, 46);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnMySites
            // 
            this.btnMySites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnMySites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMySites.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnMySites.FlatAppearance.BorderSize = 0;
            this.btnMySites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMySites.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMySites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnMySites.Location = new System.Drawing.Point(16, 78);
            this.btnMySites.Name = "btnMySites";
            this.btnMySites.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnMySites.Size = new System.Drawing.Size(212, 46);
            this.btnMySites.TabIndex = 1;
            this.btnMySites.Text = "My Sites";
            this.btnMySites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMySites.UseVisualStyleBackColor = false;
            this.btnMySites.Click += new System.EventHandler(this.btnMySites_Click);
            // 
            // btnAssignWorkers
            // 
            this.btnAssignWorkers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAssignWorkers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignWorkers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnAssignWorkers.FlatAppearance.BorderSize = 0;
            this.btnAssignWorkers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignWorkers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAssignWorkers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnAssignWorkers.Location = new System.Drawing.Point(16, 134);
            this.btnAssignWorkers.Name = "btnAssignWorkers";
            this.btnAssignWorkers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnAssignWorkers.Size = new System.Drawing.Size(212, 46);
            this.btnAssignWorkers.TabIndex = 2;
            this.btnAssignWorkers.Text = "Assign Workers";
            this.btnAssignWorkers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAssignWorkers.UseVisualStyleBackColor = false;
            this.btnAssignWorkers.Click += new System.EventHandler(this.btnAssignWorkers_Click);
            // 
            // btnReviewUpdates
            // 
            this.btnReviewUpdates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReviewUpdates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReviewUpdates.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnReviewUpdates.FlatAppearance.BorderSize = 0;
            this.btnReviewUpdates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReviewUpdates.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReviewUpdates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnReviewUpdates.Location = new System.Drawing.Point(16, 190);
            this.btnReviewUpdates.Name = "btnReviewUpdates";
            this.btnReviewUpdates.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnReviewUpdates.Size = new System.Drawing.Size(212, 46);
            this.btnReviewUpdates.TabIndex = 3;
            this.btnReviewUpdates.Text = "Review Updates";
            this.btnReviewUpdates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReviewUpdates.UseVisualStyleBackColor = false;
            this.btnReviewUpdates.Click += new System.EventHandler(this.btnReviewUpdates_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnLogOut.FlatAppearance.BorderSize = 0;
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnLogOut.Location = new System.Drawing.Point(16, 620);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnLogOut.Size = new System.Drawing.Size(212, 44);
            this.btnLogOut.TabIndex = 5;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlContent.Controls.Add(this.tblSummary);
            this.pnlContent.Controls.Add(this.lblContractorName);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.lblSites);
            this.pnlContent.Controls.Add(this.l);
            this.pnlContent.Controls.Add(this.dataGridView1);
            this.pnlContent.Controls.Add(this.lblSelectionHint);
            this.pnlContent.Controls.Add(this.btnReviewPendingUpdates);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(936, 688);
            this.pnlContent.TabIndex = 0;
            // 
            // tblSummary
            // 
            this.tblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblSummary.ColumnCount = 2;
            this.tblSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSummary.Controls.Add(this.pnlActiveSites, 0, 0);
            this.tblSummary.Controls.Add(this.pnlPendingReviews, 1, 0);
            this.tblSummary.Controls.Add(this.pnlWorkers, 0, 1);
            this.tblSummary.Controls.Add(this.pnlCompletedPhases, 1, 1);
            this.tblSummary.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tblSummary.Location = new System.Drawing.Point(22, 104);
            this.tblSummary.Name = "tblSummary";
            this.tblSummary.RowCount = 2;
            this.tblSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSummary.Size = new System.Drawing.Size(898, 192);
            this.tblSummary.TabIndex = 2;
            // 
            // pnlActiveSites
            // 
            this.pnlActiveSites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlActiveSites.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActiveSites.Controls.Add(this.lblActiveSitesValue);
            this.pnlActiveSites.Controls.Add(this.lblActiveSites);
            this.pnlActiveSites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveSites.Location = new System.Drawing.Point(6, 6);
            this.pnlActiveSites.Margin = new System.Windows.Forms.Padding(6);
            this.pnlActiveSites.Name = "pnlActiveSites";
            this.pnlActiveSites.Size = new System.Drawing.Size(437, 84);
            this.pnlActiveSites.TabIndex = 0;
            // 
            // lblActiveSitesValue
            // 
            this.lblActiveSitesValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActiveSitesValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblActiveSitesValue.Location = new System.Drawing.Point(14, 9);
            this.lblActiveSitesValue.Name = "lblActiveSitesValue";
            this.lblActiveSitesValue.Size = new System.Drawing.Size(371, 34);
            this.lblActiveSitesValue.TabIndex = 0;
            this.lblActiveSitesValue.Text = "—";
            // 
            // lblActiveSites
            // 
            this.lblActiveSites.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActiveSites.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblActiveSites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblActiveSites.Location = new System.Drawing.Point(16, 48);
            this.lblActiveSites.Name = "lblActiveSites";
            this.lblActiveSites.Size = new System.Drawing.Size(371, 22);
            this.lblActiveSites.TabIndex = 1;
            this.lblActiveSites.Text = "Active Sites";
            // 
            // pnlPendingReviews
            // 
            this.pnlPendingReviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPendingReviews.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPendingReviews.Controls.Add(this.lblPendingReviewsValue);
            this.pnlPendingReviews.Controls.Add(this.lblPendingReviews);
            this.pnlPendingReviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPendingReviews.Location = new System.Drawing.Point(455, 6);
            this.pnlPendingReviews.Margin = new System.Windows.Forms.Padding(6);
            this.pnlPendingReviews.Name = "pnlPendingReviews";
            this.pnlPendingReviews.Size = new System.Drawing.Size(437, 84);
            this.pnlPendingReviews.TabIndex = 1;
            // 
            // lblPendingReviewsValue
            // 
            this.lblPendingReviewsValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPendingReviewsValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPendingReviewsValue.Location = new System.Drawing.Point(14, 9);
            this.lblPendingReviewsValue.Name = "lblPendingReviewsValue";
            this.lblPendingReviewsValue.Size = new System.Drawing.Size(371, 34);
            this.lblPendingReviewsValue.TabIndex = 0;
            this.lblPendingReviewsValue.Text = "—";
            // 
            // lblPendingReviews
            // 
            this.lblPendingReviews.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPendingReviews.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPendingReviews.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblPendingReviews.Location = new System.Drawing.Point(16, 48);
            this.lblPendingReviews.Name = "lblPendingReviews";
            this.lblPendingReviews.Size = new System.Drawing.Size(371, 22);
            this.lblPendingReviews.TabIndex = 1;
            this.lblPendingReviews.Text = "Pending Reviews";
            // 
            // pnlWorkers
            // 
            this.pnlWorkers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlWorkers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWorkers.Controls.Add(this.lblWorkersValue);
            this.pnlWorkers.Controls.Add(this.lblWorkers);
            this.pnlWorkers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkers.Location = new System.Drawing.Point(6, 102);
            this.pnlWorkers.Margin = new System.Windows.Forms.Padding(6);
            this.pnlWorkers.Name = "pnlWorkers";
            this.pnlWorkers.Size = new System.Drawing.Size(437, 84);
            this.pnlWorkers.TabIndex = 2;
            // 
            // lblWorkersValue
            // 
            this.lblWorkersValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWorkersValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWorkersValue.Location = new System.Drawing.Point(14, 9);
            this.lblWorkersValue.Name = "lblWorkersValue";
            this.lblWorkersValue.Size = new System.Drawing.Size(371, 34);
            this.lblWorkersValue.TabIndex = 0;
            this.lblWorkersValue.Text = "—";
            // 
            // lblWorkers
            // 
            this.lblWorkers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWorkers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWorkers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblWorkers.Location = new System.Drawing.Point(16, 48);
            this.lblWorkers.Name = "lblWorkers";
            this.lblWorkers.Size = new System.Drawing.Size(371, 22);
            this.lblWorkers.TabIndex = 1;
            this.lblWorkers.Text = "Workers";
            // 
            // pnlCompletedPhases
            // 
            this.pnlCompletedPhases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCompletedPhases.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCompletedPhases.Controls.Add(this.lblCompletedPhasesValue);
            this.pnlCompletedPhases.Controls.Add(this.lblCompletedPhases);
            this.pnlCompletedPhases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCompletedPhases.Location = new System.Drawing.Point(455, 102);
            this.pnlCompletedPhases.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCompletedPhases.Name = "pnlCompletedPhases";
            this.pnlCompletedPhases.Size = new System.Drawing.Size(437, 84);
            this.pnlCompletedPhases.TabIndex = 3;
            // 
            // lblCompletedPhasesValue
            // 
            this.lblCompletedPhasesValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCompletedPhasesValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCompletedPhasesValue.Location = new System.Drawing.Point(14, 9);
            this.lblCompletedPhasesValue.Name = "lblCompletedPhasesValue";
            this.lblCompletedPhasesValue.Size = new System.Drawing.Size(371, 34);
            this.lblCompletedPhasesValue.TabIndex = 0;
            this.lblCompletedPhasesValue.Text = "—";
            // 
            // lblCompletedPhases
            // 
            this.lblCompletedPhases.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCompletedPhases.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCompletedPhases.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblCompletedPhases.Location = new System.Drawing.Point(16, 48);
            this.lblCompletedPhases.Name = "lblCompletedPhases";
            this.lblCompletedPhases.Size = new System.Drawing.Size(371, 22);
            this.lblCompletedPhases.TabIndex = 1;
            this.lblCompletedPhases.Text = "Completed Phases";
            // 
            // lblContractorName
            // 
            this.lblContractorName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContractorName.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblContractorName.Location = new System.Drawing.Point(35, 26);
            this.lblContractorName.Name = "lblContractorName";
            this.lblContractorName.Size = new System.Drawing.Size(427, 42);
            this.lblContractorName.TabIndex = 5;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 68);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(870, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Manage your sites, coordinate workers, and review progress.";
            // 
            // lblSites
            // 
            this.lblSites.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSites.Location = new System.Drawing.Point(28, 316);
            this.lblSites.Name = "lblSites";
            this.lblSites.Size = new System.Drawing.Size(610, 32);
            this.lblSites.TabIndex = 3;
            this.lblSites.Text = "My Construction Sites";
            // 
            // l
            // 
            this.l.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.l.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.l.Cursor = System.Windows.Forms.Cursors.Hand;
            this.l.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.l.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.l.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.l.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.l.Location = new System.Drawing.Point(881, 310);
            this.l.Name = "l";
            this.l.Size = new System.Drawing.Size(27, 38);
            this.l.TabIndex = 0;
            this.l.Text = "+ Create Site";
            this.l.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeight = 42;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.CurrentPhase,
            this.Column3,
            this.Column4});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.dataGridView1.Location = new System.Drawing.Point(28, 362);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 38;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(880, 206);
            this.dataGridView1.TabIndex = 1;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 12F;
            this.Column1.HeaderText = "Site ID";
            this.Column1.MinimumWidth = 70;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 30F;
            this.Column2.HeaderText = "Site Name";
            this.Column2.MinimumWidth = 70;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // CurrentPhase
            // 
            this.CurrentPhase.FillWeight = 26F;
            this.CurrentPhase.HeaderText = "Current Phase";
            this.CurrentPhase.MinimumWidth = 70;
            this.CurrentPhase.Name = "CurrentPhase";
            this.CurrentPhase.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.FillWeight = 16F;
            this.Column3.HeaderText = "Progress";
            this.Column3.MinimumWidth = 70;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.FillWeight = 20F;
            this.Column4.HeaderText = "Status";
            this.Column4.MinimumWidth = 70;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // lblSelectionHint
            // 
            this.lblSelectionHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectionHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectionHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.lblSelectionHint.Location = new System.Drawing.Point(28, 578);
            this.lblSelectionHint.Name = "lblSelectionHint";
            this.lblSelectionHint.Size = new System.Drawing.Size(880, 22);
            this.lblSelectionHint.TabIndex = 4;
            this.lblSelectionHint.Text = "Select a site to view its current phase, progress, and status.";
            // 
            // btnReviewPendingUpdates
            // 
            this.btnReviewPendingUpdates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReviewPendingUpdates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnReviewPendingUpdates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReviewPendingUpdates.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnReviewPendingUpdates.FlatAppearance.BorderSize = 0;
            this.btnReviewPendingUpdates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReviewPendingUpdates.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReviewPendingUpdates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReviewPendingUpdates.Location = new System.Drawing.Point(28, 614);
            this.btnReviewPendingUpdates.Name = "btnReviewPendingUpdates";
            this.btnReviewPendingUpdates.Size = new System.Drawing.Size(880, 46);
            this.btnReviewPendingUpdates.TabIndex = 2;
            this.btnReviewPendingUpdates.Text = "Review Pending Updates";
            this.btnReviewPendingUpdates.UseVisualStyleBackColor = false;
            this.btnReviewPendingUpdates.Click += new System.EventHandler(this.btnReviewUpdates_Click);
            // 
            // pnlPages
            // 
            this.pnlPages.Controls.Add(this.pnlMySites);
            this.pnlPages.Controls.Add(this.pnlAssignWorkers);
            this.pnlPages.Controls.Add(this.pnlContent);
            this.pnlPages.Controls.Add(this.pnlReviewUpdates);
            this.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPages.Location = new System.Drawing.Point(244, 72);
            this.pnlPages.Name = "pnlPages";
            this.pnlPages.Size = new System.Drawing.Size(936, 688);
            this.pnlPages.TabIndex = 0;
            // 
            // pnlAssignWorkers
            // 
            this.pnlAssignWorkers.Controls.Add(this.lblDescription);
            this.pnlAssignWorkers.Controls.Add(this.lblAssignWorker);
            this.pnlAssignWorkers.Controls.Add(this.btnAssignWorker);
            this.pnlAssignWorkers.Controls.Add(this.cboxSite);
            this.pnlAssignWorkers.Controls.Add(this.lblChooseWorker);
            this.pnlAssignWorkers.Controls.Add(this.cboxAssignWorker);
            this.pnlAssignWorkers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAssignWorkers.Location = new System.Drawing.Point(0, 0);
            this.pnlAssignWorkers.Name = "pnlAssignWorkers";
            this.pnlAssignWorkers.Size = new System.Drawing.Size(936, 688);
            this.pnlAssignWorkers.TabIndex = 6;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblDescription.Location = new System.Drawing.Point(6, 84);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(126, 28);
            this.lblDescription.TabIndex = 13;
            this.lblDescription.Text = "Select a site";
            // 
            // lblAssignWorker
            // 
            this.lblAssignWorker.AutoSize = true;
            this.lblAssignWorker.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblAssignWorker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblAssignWorker.Location = new System.Drawing.Point(1, 15);
            this.lblAssignWorker.Name = "lblAssignWorker";
            this.lblAssignWorker.Size = new System.Drawing.Size(330, 57);
            this.lblAssignWorker.TabIndex = 12;
            this.lblAssignWorker.Text = "Assign Workers";
            // 
            // btnAssignWorker
            // 
            this.btnAssignWorker.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnAssignWorker.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignWorker.FlatAppearance.BorderSize = 0;
            this.btnAssignWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignWorker.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAssignWorker.ForeColor = System.Drawing.Color.White;
            this.btnAssignWorker.Location = new System.Drawing.Point(81, 405);
            this.btnAssignWorker.Name = "btnAssignWorker";
            this.btnAssignWorker.Size = new System.Drawing.Size(696, 145);
            this.btnAssignWorker.TabIndex = 11;
            this.btnAssignWorker.Text = "Assign Worker";
            this.btnAssignWorker.UseVisualStyleBackColor = false;
            this.btnAssignWorker.Click += new System.EventHandler(this.btnAssignWorker_Click);
            // 
            // cboxSite
            // 
            this.cboxSite.BackColor = System.Drawing.Color.White;
            this.cboxSite.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboxSite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.cboxSite.FormattingEnabled = true;
            this.cboxSite.Location = new System.Drawing.Point(19, 130);
            this.cboxSite.Name = "cboxSite";
            this.cboxSite.Size = new System.Drawing.Size(186, 36);
            this.cboxSite.TabIndex = 10;
            // 
            // lblChooseWorker
            // 
            this.lblChooseWorker.AutoSize = true;
            this.lblChooseWorker.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChooseWorker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblChooseWorker.Location = new System.Drawing.Point(14, 188);
            this.lblChooseWorker.Name = "lblChooseWorker";
            this.lblChooseWorker.Size = new System.Drawing.Size(155, 28);
            this.lblChooseWorker.TabIndex = 9;
            this.lblChooseWorker.Text = "Choose Worker";
            // 
            // cboxAssignWorker
            // 
            this.cboxAssignWorker.BackColor = System.Drawing.Color.White;
            this.cboxAssignWorker.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboxAssignWorker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.cboxAssignWorker.FormattingEnabled = true;
            this.cboxAssignWorker.Location = new System.Drawing.Point(17, 223);
            this.cboxAssignWorker.Name = "cboxAssignWorker";
            this.cboxAssignWorker.Size = new System.Drawing.Size(186, 36);
            this.cboxAssignWorker.TabIndex = 8;
            // 
            // pnlMySites
            // 
            this.pnlMySites.Controls.Add(this.btnClearSites);
            this.pnlMySites.Controls.Add(this.lviewSites);
            this.pnlMySites.Controls.Add(this.btnCreateSite);
            this.pnlMySites.Controls.Add(this.label1);
            this.pnlMySites.Controls.Add(this.lblMySites);
            this.pnlMySites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMySites.Location = new System.Drawing.Point(0, 0);
            this.pnlMySites.Name = "pnlMySites";
            this.pnlMySites.Size = new System.Drawing.Size(936, 688);
            this.pnlMySites.TabIndex = 14;
            // 
            // btnClearSites
            //
            this.btnClearSites.Location = new System.Drawing.Point(480, 49);
            this.btnClearSites.Name = "btnClearSites";
            this.btnClearSites.Size = new System.Drawing.Size(209, 50);
            this.btnClearSites.TabIndex = 4;
            this.btnClearSites.Text = "Clear Sites";
            this.btnClearSites.UseVisualStyleBackColor = true;
            this.btnClearSites.Click += new System.EventHandler(this.btnClearSites_Click);
            //
            // lviewSites
            // 
            this.lviewSites.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.SiteName,
            this.SiteAddress,
            this.CompletitionDate});
            this.lviewSites.HideSelection = false;
            this.lviewSites.Location = new System.Drawing.Point(11, 134);
            this.lviewSites.Name = "lviewSites";
            this.lviewSites.Size = new System.Drawing.Size(864, 508);
            this.lviewSites.TabIndex = 3;
            this.lviewSites.UseCompatibleStateImageBehavior = false;
            this.lviewSites.View = System.Windows.Forms.View.Details;
            // 
            // SiteName
            // 
            this.SiteName.Text = "Site Name";
            this.SiteName.Width = 272;
            // 
            // SiteAddress
            // 
            this.SiteAddress.Text = "Site Address";
            this.SiteAddress.Width = 313;
            // 
            // CompletitionDate
            // 
            this.CompletitionDate.Text = "Estimated Completion Date";
            this.CompletitionDate.Width = 587;
            // 
            // btnCreateSite
            // 
            this.btnCreateSite.Location = new System.Drawing.Point(712, 49);
            this.btnCreateSite.Name = "btnCreateSite";
            this.btnCreateSite.Size = new System.Drawing.Size(209, 50);
            this.btnCreateSite.TabIndex = 2;
            this.btnCreateSite.Text = "+ Create Site";
            this.btnCreateSite.UseVisualStyleBackColor = true;
            this.btnCreateSite.Click += new System.EventHandler(this.btnCreateSite_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "Construction Sites";
            // 
            // lblMySites
            // 
            this.lblMySites.AutoSize = true;
            this.lblMySites.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMySites.Location = new System.Drawing.Point(11, 18);
            this.lblMySites.Name = "lblMySites";
            this.lblMySites.Size = new System.Drawing.Size(105, 32);
            this.lblMySites.TabIndex = 0;
            this.lblMySites.Text = "My Sites";
            // 
            // pnlReviewUpdates
            // 
            this.pnlReviewUpdates.Controls.Add(this.pnlActions);
            this.pnlReviewUpdates.Controls.Add(this.pnlUpdateDetails);
            this.pnlReviewUpdates.Controls.Add(this.pnlUpdateList);
            this.pnlReviewUpdates.Controls.Add(this.pnlSelectSite);
            this.pnlReviewUpdates.Controls.Add(this.lblTitle);
            this.pnlReviewUpdates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReviewUpdates.Location = new System.Drawing.Point(0, 0);
            this.pnlReviewUpdates.Name = "pnlReviewUpdates";
            this.pnlReviewUpdates.Size = new System.Drawing.Size(936, 688);
            this.pnlReviewUpdates.TabIndex = 4;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnReject);
            this.pnlActions.Controls.Add(this.btnApprove);
            this.pnlActions.Location = new System.Drawing.Point(16, 584);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(840, 100);
            this.pnlActions.TabIndex = 4;
            // 
            // btnReject
            // 
            this.btnReject.Location = new System.Drawing.Point(455, 16);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(261, 72);
            this.btnReject.TabIndex = 1;
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = true;
            // 
            // btnApprove
            // 
            this.btnApprove.Location = new System.Drawing.Point(65, 19);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(261, 72);
            this.btnApprove.TabIndex = 0;
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = true;
            // 
            // pnlUpdateDetails
            // 
            this.pnlUpdateDetails.Controls.Add(this.pictureBox1);
            this.pnlUpdateDetails.Location = new System.Drawing.Point(512, 164);
            this.pnlUpdateDetails.Name = "pnlUpdateDetails";
            this.pnlUpdateDetails.Size = new System.Drawing.Size(409, 413);
            this.pnlUpdateDetails.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 76);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(415, 258);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pnlUpdateList
            // 
            this.pnlUpdateList.Controls.Add(this.dgvPendingUpdates);
            this.pnlUpdateList.Location = new System.Drawing.Point(6, 159);
            this.pnlUpdateList.Name = "pnlUpdateList";
            this.pnlUpdateList.Size = new System.Drawing.Size(500, 418);
            this.pnlUpdateList.TabIndex = 2;
            // 
            // dgvPendingUpdates
            // 
            this.dgvPendingUpdates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingUpdates.Location = new System.Drawing.Point(0, 66);
            this.dgvPendingUpdates.Name = "dgvPendingUpdates";
            this.dgvPendingUpdates.RowHeadersWidth = 62;
            this.dgvPendingUpdates.RowTemplate.Height = 28;
            this.dgvPendingUpdates.Size = new System.Drawing.Size(495, 250);
            this.dgvPendingUpdates.TabIndex = 0;
            // 
            // pnlSelectSite
            // 
            this.pnlSelectSite.Controls.Add(this.lblSelectSite);
            this.pnlSelectSite.Controls.Add(this.cboxSelectSite);
            this.pnlSelectSite.Location = new System.Drawing.Point(6, 53);
            this.pnlSelectSite.Name = "pnlSelectSite";
            this.pnlSelectSite.Size = new System.Drawing.Size(500, 100);
            this.pnlSelectSite.TabIndex = 1;
            // 
            // lblSelectSite
            // 
            this.lblSelectSite.AutoSize = true;
            this.lblSelectSite.Location = new System.Drawing.Point(19, 31);
            this.lblSelectSite.Name = "lblSelectSite";
            this.lblSelectSite.Size = new System.Drawing.Size(102, 28);
            this.lblSelectSite.TabIndex = 1;
            this.lblSelectSite.Text = "Select Site";
            // 
            // cboxSelectSite
            // 
            this.cboxSelectSite.FormattingEnabled = true;
            this.cboxSelectSite.Location = new System.Drawing.Point(155, 28);
            this.cboxSelectSite.Name = "cboxSelectSite";
            this.cboxSelectSite.Size = new System.Drawing.Size(234, 36);
            this.cboxSelectSite.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(11, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(230, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Review Progress Updates";
            // 
            // ContractorDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1180, 760);
            this.Controls.Add(this.pnlPages);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.MinimumSize = new System.Drawing.Size(1040, 720);
            this.Name = "ContractorDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Construction Manager | Contractor Dashboard";
            this.Load += new System.EventHandler(this.ContractorDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.tblSummary.ResumeLayout(false);
            this.pnlActiveSites.ResumeLayout(false);
            this.pnlPendingReviews.ResumeLayout(false);
            this.pnlWorkers.ResumeLayout(false);
            this.pnlCompletedPhases.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlPages.ResumeLayout(false);
            this.pnlAssignWorkers.ResumeLayout(false);
            this.pnlAssignWorkers.PerformLayout();
            this.pnlMySites.ResumeLayout(false);
            this.pnlMySites.PerformLayout();
            this.pnlReviewUpdates.ResumeLayout(false);
            this.pnlReviewUpdates.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlUpdateDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlUpdateList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingUpdates)).EndInit();
            this.pnlSelectSite.ResumeLayout(false);
            this.pnlSelectSite.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblPortal;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnMySites;
        private System.Windows.Forms.Button btnAssignWorkers;
        private System.Windows.Forms.Button btnReviewUpdates;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlPages;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TableLayoutPanel tblSummary;
        private System.Windows.Forms.Panel pnlActiveSites;
        private System.Windows.Forms.Label lblActiveSitesValue;
        private System.Windows.Forms.Label lblActiveSites;
        private System.Windows.Forms.Panel pnlPendingReviews;
        private System.Windows.Forms.Label lblPendingReviewsValue;
        private System.Windows.Forms.Label lblPendingReviews;
        private System.Windows.Forms.Panel pnlWorkers;
        private System.Windows.Forms.Label lblWorkersValue;
        private System.Windows.Forms.Label lblWorkers;
        private System.Windows.Forms.Panel pnlCompletedPhases;
        private System.Windows.Forms.Label lblCompletedPhasesValue;
        private System.Windows.Forms.Label lblCompletedPhases;
        private System.Windows.Forms.Label lblSites;
        private System.Windows.Forms.Button l;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn CurrentPhase;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Label lblSelectionHint;
        private System.Windows.Forms.Button btnReviewPendingUpdates;
        private System.Windows.Forms.Label lblContractorName;
        private System.Windows.Forms.Panel pnlAssignWorkers;
        private System.Windows.Forms.Button btnAssignWorker;
        private System.Windows.Forms.ComboBox cboxSite;
        private System.Windows.Forms.Label lblChooseWorker;
        private System.Windows.Forms.ComboBox cboxAssignWorker;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblAssignWorker;
        private System.Windows.Forms.Panel pnlMySites;
        private System.Windows.Forms.Button btnClearSites;
        private System.Windows.Forms.Label lblMySites;
        private System.Windows.Forms.Button btnCreateSite;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView lviewSites;
        private System.Windows.Forms.Panel pnlReviewUpdates;
        private System.Windows.Forms.Panel pnlUpdateDetails;
        private System.Windows.Forms.Panel pnlUpdateList;
        private System.Windows.Forms.DataGridView dgvPendingUpdates;
        private System.Windows.Forms.Panel pnlSelectSite;
        private System.Windows.Forms.Label lblSelectSite;
        private System.Windows.Forms.ComboBox cboxSelectSite;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ColumnHeader SiteName;
        private System.Windows.Forms.ColumnHeader SiteAddress;
        private System.Windows.Forms.ColumnHeader CompletitionDate;
    }
}
