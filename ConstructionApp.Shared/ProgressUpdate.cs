using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructionApp.Shared
{
    public class ProgressUpdate
    {
        public int UpdateID { get; set; }
        public int SiteID { get; set; }
        public int PhaseID { get; set; }
        public int WorkerID { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }
        public DateTime DateSubmitted { get; set; }
        public string Status { get; set; }
        public Notification Notification { get; set; }
    }
}
