using ConstructionAppServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    public class PhaseService
    {
        public readonly DatabaseManager dbmanager;
        public bool AssignDefaultPhases(int siteId)
        {
            if (siteId <= 0)
                throw new ArgumentException("Invalid site ID.");

            return dbmanager.AssignDefaultPhases(siteId);
        }
    }
}
