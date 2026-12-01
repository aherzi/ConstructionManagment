using ConstructionApp.Shared;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConstructionAppClient
{
    internal sealed class NotificationInbox : Form
    {
        private readonly SignalRClient notifications;
        private readonly int recipientId;
        private readonly DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false
        };
        private readonly Label status = new Label { Dock = DockStyle.Bottom, Height = 28 };

        public NotificationInbox(SignalRClient notifications)
        {
            this.notifications = notifications;
            recipientId = ApiSession.RequireUser().userid;
            Text = "Unread notifications";
            Size = new Size(800, 420);
            StartPosition = FormStartPosition.CenterParent;
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Message", HeaderText = "Message", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DateCreated", HeaderText = "Created (UTC)", Width = 160 });
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42 };
            var read = new Button { Text = "Mark selected as read", AutoSize = true };
            var refresh = new Button { Text = "Refresh", AutoSize = true };
            read.Click += async (s, e) =>
            {
                var selected = grid.CurrentRow?.DataBoundItem as Notification;
                if (selected == null) return;
                try
                {
                    await Task.Run(() => ApiSession.Database.MarkNotificationRead(selected.NotificationID, recipientId));
                    await ReloadAsync();
                }
                catch (Exception ex) { status.Text = ex.Message; }
            };
            refresh.Click += async (s, e) => await ReloadAsync();
            actions.Controls.Add(read);
            actions.Controls.Add(refresh);
            Controls.Add(grid);
            Controls.Add(status);
            Controls.Add(actions);
            notifications.UnreadChanged += OnUnreadChanged;
            FormClosed += (s, e) => notifications.UnreadChanged -= OnUnreadChanged;
            Shown += async (s, e) => await ReloadAsync();
            ShowUnread();
        }

        private async Task ReloadAsync()
        {
            try { await notifications.RefreshAsync(); }
            catch (Exception ex) { if (!IsDisposed) status.Text = "Could not load notifications: " + ex.Message; }
        }

        private void OnUnreadChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(new Action(() => { if (!IsDisposed) ShowUnread(); })); }
            catch (InvalidOperationException) { }
        }

        private void ShowUnread()
        {
            int? selectedId = (grid.CurrentRow?.DataBoundItem as Notification)?.NotificationID;
            grid.DataSource = new List<Notification>(notifications.Unread);
            foreach (DataGridViewRow row in grid.Rows)
                if ((row.DataBoundItem as Notification)?.NotificationID == selectedId) grid.CurrentCell = row.Cells[0];
            status.Text = notifications.IsConnected ? "Live notifications connected" : "Live notifications offline; unread messages are retrieved from the database.";
        }

        public static void Attach(Form form)
        {
            var client = ApiSession.Notifications;
            if (client == null) return;
            var button = new Button
            {
                Text = "Notifications (" + client.Unread.Count + ")", Size = new Size(155, 32),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(form.ClientSize.Width - 165, form.ClientSize.Height - 42)
            };
            button.Click += (s, e) => { using (var inbox = new NotificationInbox(client)) inbox.ShowDialog(form); };
            Action update = () =>
            {
                if (!form.IsHandleCreated || form.IsDisposed) return;
                try { form.BeginInvoke(new Action(() => { if (!button.IsDisposed) button.Text = "Notifications (" + client.Unread.Count + ")"; })); }
                catch (InvalidOperationException) { }
            };
            client.UnreadChanged += update;
            form.FormClosed += (s, e) => client.UnreadChanged -= update;
            form.Controls.Add(button);
            button.BringToFront();
        }
    }
}
