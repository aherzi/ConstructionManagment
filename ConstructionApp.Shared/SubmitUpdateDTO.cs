using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructionApp.Shared
{
    public class SubmitUpdateDTO
    {
        public int SiteID { get; set; }
        public int PhaseID { get; set; }
        public string Description { get; set; }
        public byte[] Photo { get; set; }
        public string PhotoName { get; set; }
    }
}
