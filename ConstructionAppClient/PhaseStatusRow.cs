using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    public class PhaseStatusRow
    {
        public string Stage { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public int ActualPercent { get; set; }
        public int ExpectedPercent { get; set; }
        public string Status { get; set; }
    }
}
