using ConstructionApp.Shared;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ConstructionAppClient
{
    public partial class WorkerDashboard : Form
    {
        private readonly User signedInWorker;
        private readonly SignalRClient signalRClient;
        private string selectedFilePath;
        private bool loadingSites;
        private static readonly HttpClient httpClient = ApiSession.HttpClient;
        public WorkerDashboard()
        {
            InitializeComponent();
            lblAssignments.Text = "My Sites";
            Column1.DataPropertyName = nameof(AssignedSite.SiteId);
            Column2.DataPropertyName = nameof(AssignedSite.SiteName);
            CurrentPhase.HeaderText = "Address";
            CurrentPhase.DataPropertyName = nameof(AssignedSite.Address);
            Column3.HeaderText = "Date Assigned";
            Column3.DataPropertyName = nameof(AssignedSite.DateAssigned);
            Column3.DefaultCellStyle.Format = "d";
            Column4.HeaderText = "Assignment Status";
            Column4.DataPropertyName = nameof(AssignedSite.AssignmentStatus);
            dataGridView1.AutoGenerateColumns = false;
            ShowPanel(pnlContent);
            btnDashboard.Click += async (sender, e) =>
            {
                ShowPanel(pnlContent);
                if (signedInWorker != null) await LoadSitesAsync();
            };
            btnSubmitUpdates.Click += async (sender, e) => await ShowSubmitUpdates();
            btnMyUpdates.Click += (sender, e) => ShowPanel(pnlMyUpdates);
            btnSubmitProgressUpdate.Click += async (sender, e) => await ShowSubmitUpdates();
            btnUpdateStatus.Click += (sender, e) => ShowPanel(pnlMyUpdates);

        }

        public WorkerDashboard(User worker, SignalRClient client) : this()
        {
            signedInWorker = worker ?? throw new ArgumentNullException(nameof(worker));
            signalRClient = client ?? throw new ArgumentNullException(nameof(client));
            lblTitle.Text = "Welcome, " + worker.username;
            Shown += async (sender, e) => await LoadSitesAsync();
        }

        private void ShowPanel(Panel selectedPanel)
        {
            pnlContent.Visible = selectedPanel == pnlContent;
            pnlSubmitUpdates.Visible = selectedPanel == pnlSubmitUpdates;
            pnlMyUpdates.Visible = selectedPanel == pnlMyUpdates;
            selectedPanel.BringToFront();
            Color selectedColor = Color.FromArgb(242, 242, 242);
            btnDashboard.BackColor = selectedPanel == pnlContent ? selectedColor : Color.White;
            btnSubmitUpdates.BackColor = selectedPanel == pnlSubmitUpdates ? selectedColor : Color.White;
            btnMyUpdates.BackColor = selectedPanel == pnlMyUpdates ? selectedColor : Color.White;
        }

        private async Task ShowSubmitUpdates()
        {
            var selectedSite = dataGridView1.CurrentRow?.DataBoundItem as AssignedSite;
            if (selectedSite != null)
            {
                cboxUpdateSite.SelectedValue = selectedSite.SiteId;
                ShowPanel(pnlSubmitUpdates);
                cboxPhases.DataSource = null;
                cboxPhases.Enabled = false;
                try
                {
                    var phases = await signalRClient.GetPhasesBySiteAsync(selectedSite.SiteId);
                    if (IsDisposed) return;

                    cboxPhases.DisplayMember = nameof(Phase.PhaseName);
                    cboxPhases.ValueMember = nameof(Phase.PhaseID);
                    cboxPhases.DataSource = phases;
                    cboxPhases.SelectedIndex = -1;
                    cboxPhases.Enabled = phases.Count > 0;

                    if (phases.Count == 0)
                        MessageBox.Show("No construction phases are assigned to this site yet.");
                }
                catch (Exception ex)
                {
                    if (!IsDisposed)
                        MessageBox.Show("Could not load construction phases: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Select a Site on the Dashboard");
            }
        }

        private async Task LoadSitesAsync()
        {
            if (loadingSites) return;
            loadingSites = true;
            btnDashboard.Enabled = false;
            lblSelectionHint.Text = "Loading your assigned sites...";
            try
            {
                var sites = await signalRClient.GetAssignedSitesAsync(signedInWorker);
                if (IsDisposed) return;
                dataGridView1.DataSource = sites;
                int? previousSiteId = (cboxUpdateSite.SelectedItem as AssignedSite)?.SiteId;
                cboxUpdateSite.DataSource = new List<AssignedSite>(sites);
                cboxUpdateSite.Enabled = sites.Count > 0;
                cboxUpdateSite.SelectedIndex = -1;
                if (previousSiteId.HasValue && sites.Any(site => site.SiteId == previousSiteId.Value))
                    cboxUpdateSite.SelectedValue = previousSiteId.Value;
                lblAssignedSitesValue.Text = sites.Count.ToString();
                lblSelectionHint.Text = sites.Count == 0
                    ? "Your contractor has not assigned you to any sites yet."
                    : "All your assigned sites are shown. Click Dashboard to refresh.";
            }
            catch (Exception)
            {
                if (IsDisposed) return;
                dataGridView1.DataSource = null;
                cboxUpdateSite.DataSource = null;
                cboxUpdateSite.Enabled = false;
                lblAssignedSitesValue.Text = "\u2014";
                lblSelectionHint.Text = "Unable to load your sites. Check the server connection and click Dashboard to retry.";
            }
            finally
            {
                loadingSites = false;
                if (!IsDisposed) btnDashboard.Enabled = true;
            }
        }

        private async void btnLogOut_Click(object sender, EventArgs e)
        {
            try
            {
                await ApiSession.SignOutAsync();
                if (signalRClient != null) await signalRClient.DisconnectAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not sign out: " + ex.Message);
                return;
            }
            LoginForm loginform = new LoginForm();
            loginform.Show();
            this.Close();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Images (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog1.FileName;
                pboxPhoto.ImageLocation = selectedFilePath;
            }

        }

        private async void btnSubmitUpdate_Click(object sender, EventArgs e)
        {
            if (cboxUpdateSite.SelectedItem == null || cboxPhases.SelectedItem == null)
            {
                MessageBox.Show("Select an assigned site and construction phase.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUpdateDescription.Text) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Enter a description and select a photo.");
                return;
            }
            if (new FileInfo(selectedFilePath).Length > 10 * 1024 * 1024)
            {
                MessageBox.Show("The photo must be no larger than 10 MB.");
                return;
            }
            btnSubmitUpdate.Enabled = false;
            try
            {
                var dto = new SubmitUpdateDTO
                {
                    SiteID = Convert.ToInt32(cboxUpdateSite.SelectedValue),
                    PhaseID = Convert.ToInt32(cboxPhases.SelectedValue),
                    Description = txtUpdateDescription.Text.Trim(),
                    Photo = File.ReadAllBytes(selectedFilePath),
                    PhotoName = Path.GetFileName(selectedFilePath)
                };
                await new ProgressUpdateApiClient(httpClient).SubmitUpdateAsync(dto);
                if (!IsDisposed) MessageBox.Show("Update submitted successfully!");
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show(ex.Message);
            }
            finally
            {
                if (!IsDisposed) btnSubmitUpdate.Enabled = true;
            }
        }
    }
}
