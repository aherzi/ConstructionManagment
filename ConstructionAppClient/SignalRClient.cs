using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConstructionApp.Shared;



namespace ConstructionAppClient
{
    using Microsoft.AspNetCore.SignalR.Client;
    using System.Diagnostics.Eventing.Reader;
    using System.Windows.Forms;
    

    public class SignalRClient
    {
        private HubConnection connection;


        public SignalRClient()
        {
            connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7071/NotificationHub", options => options.Cookies = ApiSession.Cookies)
                .WithAutomaticReconnect()
                .Build();
            connection.On<string>("ReceiveNotification", RecieveNotification);
        }


        private void RecieveNotification(string message)
        {
            MessageBox.Show(message);
        }
        public Task DisconnectAsync() => connection.StopAsync();
        public async Task ConnectAsync()

        {
            try {
                Console.WriteLine("Before: " + connection.State);

              
                await connection.StartAsync();
                Console.WriteLine("After: " + connection.State);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                throw;
            }
        }

        public async Task<bool> RegisterAsync(User user)
        {
            if(connection.State != HubConnectionState.Connected)
        {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }

            return await connection.InvokeAsync<bool>(
                "RegisterUser", user);
        }
        public async Task<bool> VerifyAsync(User user)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }
            return await connection.InvokeAsync<bool>("VerifyUser", user);

        }
        public async Task<Contractor> GetContractorAsync(User user)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException("SignalR connection is not active.");
            }
            return await connection.InvokeAsync<Contractor>("GetContractor", user);
        }

        public async Task<int> GetRole(User user)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }
            return await connection.InvokeAsync<int>("GetRole", user);
        }
        public async Task<List<Site>> GetAllSitesAsync()
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }

            return await connection.InvokeAsync<List<Site>>(
                "GetAllSites");
        }

        public async Task<List<Phase>> GetPhasesBySiteAsync(int siteId)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }

            return await connection.InvokeAsync<List<Phase>>(
                "GetPhasesBySite", siteId);
        }

        public async Task<bool> AddPhaseAsync(Phase phase)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }

            return await connection.InvokeAsync<bool>(
                "AddPhase", phase);
        }

        public async Task<bool> UpdatePhaseAsync(Phase phase)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }

            return await connection.InvokeAsync<bool>(
                "UpdatePhase", phase);
        }

        public async Task<bool> AssignWorkerToSiteAsync(User user,
            int siteId, int workerId)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException(
                    "SignalR connection is not active.");
            }

           return await connection.InvokeAsync<bool>(
                "AssignWorkerToSite", user,siteId, workerId);
        }

        public async Task<List<AssignedSite>> GetAssignedSitesAsync(User user)
        {
            if (connection.State != HubConnectionState.Connected)
            {
                throw new InvalidOperationException("SignalR connection is not active. Please sign in again.");
            }
            return await connection.InvokeAsync<List<AssignedSite>>("GetAssignedSites", user);
        }
    }
    }

    

