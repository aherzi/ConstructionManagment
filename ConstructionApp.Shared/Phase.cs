using System;
using System.Collections.Generic;
using System.Text;


namespace ConstructionApp.Shared
{
    public class Phase
    {
        public int PhaseID { get; set; }
        public string PhaseName { get; set; }
        public Site site { get; set; }
        public Stage stage { get; set; }
        public String status { get; set; }

        public string Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public DateTime? EstimatedCompletionDate { get; set; }
        public decimal PercentComplete { get; set; }
        public enum Stage
        {
            Plannning,
            Foundation,
            Framing,
            Roofing,
            Electrical,
            Plumbing,
            Finishing
        }
        
    }
}
