using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConstructionApp.Shared;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;

namespace ConstructionAppClient
{
    public partial class OwnerDashboard : Form
    {
        private PhaseService phaseService;
        private PieChart pieChart;
        private FlowLayoutPanel approvedPhotosPanel;
        private SignalRClient notificationClient;
        private bool notificationRefreshRunning = false;

        private readonly string[] phaseNames =
        {
            "Planning",
            "Foundation",
            "Framing",
            "Electrical",
            "Plumbing",
            "Roofing",
            "Finishing"
        };

        private readonly Dictionary<string, ProgressBar> phaseBars =
            new Dictionary<string, ProgressBar>(
                StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, Label> phaseLabels =
            new Dictionary<string, Label>(
                StringComparer.OrdinalIgnoreCase);

        public OwnerDashboard(User user)
        {
            InitializeComponent();

            Text = "Owner Dashboard - " + user.username;

            pieChart = new PieChart
            {
                Dock = DockStyle.Fill
            };

            panelPie.Controls.Add(pieChart);

            CreatePhaseBars();
            CreateApprovedPhotosSection();

            // Phase editing is currently restricted to contractors.
            btnManagePhases.Visible = false;

            Load += DashboardForm_Load;
            btnRefresh.Click += btnRefresh_Click;

            FormClosed += (s, ev) =>
            {
                if (notificationClient != null)
                {
                    notificationClient.UnreadChanged -=
                        OnNotificationsChanged;
                }

                Application.Exit();
            };
        }

        private async Task LoadApprovedPhotosAsync(
            int siteId, List<Phase> phases)
        {
            List<ProgressUpdate> updates = await Task.Run(() =>
                ApiSession.Database.GetProgressUpdates(siteId));

            if (IsDisposed || Disposing)
                return;

            Site selectedSite = cmbSite.SelectedItem as Site;

            if (selectedSite == null ||
                selectedSite.SiteID != siteId)
                return;

            ClearApprovedPhotos();

            foreach (ProgressUpdate update in
                updates.OrderByDescending(u => u.DateSubmitted))
            {
                if (!string.Equals(update.Status, "Approved",
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                Phase phase = phases.FirstOrDefault(
                    p => p.PhaseID == update.PhaseID);

                Panel card = new Panel
                {
                    Width = 250,
                    Height = 340,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(5)
                };

                PictureBox picture = new PictureBox
                {
                    Location = new Point(10, 10),
                    Size = new Size(228, 150),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Gainsboro
                };

                string photoMessage = "";

                try
                {
                    if (File.Exists(update.PhotoPath))
                    {
                        using (Image original =
                            Image.FromFile(update.PhotoPath))
                        {
                            picture.Image = new Bitmap(original);
                        }

                        Image loadedImage = picture.Image;

                        picture.Disposed += (s, e) =>
                            loadedImage.Dispose();
                    }
                    else
                    {
                        photoMessage = "\nPhoto unavailable.";
                    }
                }
                catch
                {
                    photoMessage = "\nUnable to load photo.";
                }

                Label phaseLabel = new Label
                {
                    Text = phase?.PhaseName ?? "Unknown Phase",
                    Location = new Point(10, 170),
                    Size = new Size(228, 25),
                    Font = new Font("Segoe UI", 11, FontStyle.Bold)
                };

                Label descriptionLabel = new Label
                {
                    Text = update.Description + photoMessage,
                    Location = new Point(10, 200),
                    Size = new Size(228, 75),
                    Font = new Font("Segoe UI", 9)
                };

                Label dateLabel = new Label
                {
                    Text = "Submitted: " +
                        update.DateSubmitted.ToString("MM/dd/yyyy"),
                    Location = new Point(10, 280),
                    Size = new Size(228, 20),
                    ForeColor = Color.Gray
                };

                Label statusLabel = new Label
                {
                    Text = "APPROVED",
                    Location = new Point(10, 305),
                    Size = new Size(228, 25),
                    ForeColor = Color.SeaGreen,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };

                card.Controls.Add(picture);
                card.Controls.Add(phaseLabel);
                card.Controls.Add(descriptionLabel);
                card.Controls.Add(dateLabel);
                card.Controls.Add(statusLabel);

                approvedPhotosPanel.Controls.Add(card);
            }

            if (approvedPhotosPanel.Controls.Count == 0)
            {
                approvedPhotosPanel.Controls.Add(new Label
                {
                    Text = "No approved construction updates yet.",
                    AutoSize = true
                });
            }
        }

        private void ClearApprovedPhotos()
        {
            while (approvedPhotosPanel.Controls.Count > 0)
            {
                approvedPhotosPanel.Controls[0].Dispose();
            }
        }


        private void CreateApprovedPhotosSection()
        {
            AutoScroll = true;

            AutoScrollMinSize = new Size(880, 1100);

            Label photosTitle = new Label
            {
                Text = "Approved Construction Updates",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 645),
                AutoSize = true
            };

            approvedPhotosPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 685),
                Size = new Size(840, 390),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(10)
            };

            approvedPhotosPanel.Controls.Add(new Label
            {
                Text = "No approved construction updates yet.",
                AutoSize = true
            });

            Controls.Add(photosTitle);
            Controls.Add(approvedPhotosPanel);
        }


        private void CreatePhaseBars()
        {
            panelBar.Controls.Clear();

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 7,
                Padding = new Padding(10)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 15));

            for (int i = 0; i < phaseNames.Length; i++)
            {
                string phaseName = phaseNames[i];

                layout.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100f / 7));

                Label nameLabel = new Label
                {
                    Text = phaseName,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                ProgressBar progressBar = new ProgressBar
                {
                    Minimum = 0,
                    Maximum = 100,
                    Value = 0,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(5, 7, 5, 7),
                    Style = ProgressBarStyle.Continuous
                };

                Label percentLabel = new Label
                {
                    Text = "0%",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                phaseBars.Add(phaseName, progressBar);
                phaseLabels.Add(phaseName, percentLabel);

                layout.Controls.Add(nameLabel, 0, i);
                layout.Controls.Add(progressBar, 1, i);
                layout.Controls.Add(percentLabel, 2, i);
            }

            panelBar.Controls.Add(layout);
        }

        private async void DashboardForm_Load(
            object sender, EventArgs e)
        {
            try
            {
                phaseService = new PhaseService();

                List<Site> sites =
                    await phaseService.GetAllSitesAsync();

                cmbSite.DisplayMember = "SiteName";
                cmbSite.ValueMember = "SiteID";
                cmbSite.DataSource = sites;

                cmbSite.SelectedIndexChanged +=
                    cmbSite_SelectedIndexChanged;

                await LoadDashboard();

                notificationClient = ApiSession.Notifications;

                if (notificationClient != null)
                {
                    notificationClient.UnreadChanged +=
                        OnNotificationsChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void cmbSite_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            try
            {
                await LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            try
            {
                await LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void OnNotificationsChanged()
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnNotificationsChanged));
                return;
            }

            RefreshFromNotificationAsync();
        }

        private async void RefreshFromNotificationAsync()
        {
            if (notificationRefreshRunning ||
                IsDisposed || Disposing)
                return;

            notificationRefreshRunning = true;

            try
            {
                await LoadDashboard();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Dashboard refresh failed: " + ex.Message);
            }
            finally
            {
                notificationRefreshRunning = false;
            }
        }



        private async Task LoadDashboard()
        {
            Site site = cmbSite.SelectedItem as Site;

            ClearApprovedPhotos();

            if (site == null)
            {
                ShowPhases(new List<Phase>());

                approvedPhotosPanel.Controls.Add(new Label
                {
                    Text = "Please select a construction site.",
                    AutoSize = true
                });

                return;
            }

            List<Phase> phases =
                await phaseService.GetPhasesBySiteAsync(
                    site.SiteID);

            if (IsDisposed || Disposing)
                return;

            Site currentSite = cmbSite.SelectedItem as Site;

            if (currentSite == null ||
                currentSite.SiteID != site.SiteID)
            {
                return;
            }

            ShowPhases(phases);

            await LoadApprovedPhotosAsync(site.SiteID, phases);
        }

        private static decimal ClampPercent(decimal value)
        {
            return Math.Max(0m, Math.Min(100m, value));
        }

        private static int? ExpectedPercent(Phase p)
        {
            if (!p.StartDate.HasValue ||
                !p.EstimatedCompletionDate.HasValue)
            {
                return null;
            }

            DateTime today = DateTime.Today;
            DateTime start = p.StartDate.Value.Date;
            DateTime end =
                p.EstimatedCompletionDate.Value.Date;

            if (end < start)
                return null;

            if (today < start)
                return 0;

            if (today >= end)
                return 100;

            double total = (end - start).TotalDays;
            double elapsed = (today - start).TotalDays;

            return (int)Math.Round(elapsed / total * 100);
        }

        private static string StatusFor(
            Phase p, int? expected)
        {
            if (p.PercentComplete >= 100)
                return "Complete";

            if (!expected.HasValue)
                return "Not scheduled";

            if (DateTime.Today < p.StartDate.Value.Date &&
                p.PercentComplete == 0)
            {
                return "Not started";
            }

            if (p.PercentComplete < expected.Value - 10)
                return "Delayed";

            return "On track";
        }

        private void ShowPhases(List<Phase> phases)
        {
            List<Phase> rows = new List<Phase>();
            decimal totalProgress = 0m;

            foreach (string phaseName in phaseNames)
            {
                Phase phase = phases.FirstOrDefault(p =>
                    string.Equals(
                        p.PhaseName,
                        phaseName,
                        StringComparison.OrdinalIgnoreCase));

                decimal actual = phase == null
                    ? 0m
                    : ClampPercent(phase.PercentComplete);

                totalProgress += actual;

                phaseBars[phaseName].Value =
                    (int)Math.Round(actual);

                phaseLabels[phaseName].Text =
                    actual.ToString("0.#") + "%";

                rows.Add(new Phase
                {
                    PhaseName = phaseName,

                    StartDate = phase?.StartDate,

                    EstimatedCompletionDate =
                        phase?.EstimatedCompletionDate,

                    PercentComplete = actual,

                    status = phase == null
                        ? "Not scheduled"
                        : StatusFor(
                            phase, ExpectedPercent(phase))
                });
            }

            gridStatus.DataSource = rows.Select(r => new
            {
                Phase = r.PhaseName,
                Start = r.StartDate,
                EstimatedEnd = r.EstimatedCompletionDate,
                Completion = r.PercentComplete.ToString("0.#") + "%",
                Status = r.status
            }).ToList();

            double overall =
                (double)(totalProgress / phaseNames.Length);

            lblOverall.Text =
                "Overall completion: " +
                Math.Round(overall) + "%";

            if (cmbSite.SelectedItem == null)
            {
                lblStatus.Text = "Status: No assigned sites";
                lblStatus.ForeColor = Color.Gray;
            }
            else if (phases.Count == 0)
            {
                lblStatus.Text = "Status: No phases yet";
                lblStatus.ForeColor = Color.Gray;
            }
            else if (rows.Any(r => r.status == "Delayed"))
            {
                lblStatus.Text = "Status: DELAYED";
                lblStatus.ForeColor = Color.Firebrick;
            }
            else if (rows.All(r => r.status == "Complete"))
            {
                lblStatus.Text = "Status: COMPLETE";
                lblStatus.ForeColor = Color.SeaGreen;
            }
            else if (rows.Any(r =>
                r.status == "Not scheduled"))
            {
                lblStatus.Text = "Status: Schedule incomplete";
                lblStatus.ForeColor = Color.Gray;
            }
            else if (rows.All(r => r.status == "Not started"))
            {
                lblStatus.Text = "Status: NOT STARTED";
                lblStatus.ForeColor = Color.Gray;
            }
            else
            {
                lblStatus.Text = "Status: ON TRACK";
                lblStatus.ForeColor = Color.SeaGreen;
            }

            pieChart.Series = new ISeries[]
            {
                new PieSeries<double>
                {
                    Values = new double[] { overall },
                    Name = "Complete",
                    InnerRadius = 60,
                    Fill = new SolidColorPaint(
                        SKColors.SeaGreen)
                },

                new PieSeries<double>
                {
                    Values = new double[] { 100 - overall },
                    Name = "Remaining",
                    InnerRadius = 60,
                    Fill = new SolidColorPaint(
                        SKColors.LightGray)
                }
            };
        }
    }
}