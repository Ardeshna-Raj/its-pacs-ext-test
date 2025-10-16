using EtriccAbstractions.Domains.Group.Models;
using EtriccAbstractions.Domains.Location.Models;
using EtriccAbstractions.Domains.Vehicle.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using TiliaLightAbstractions.Configuration.GroupLocationSelectionMode;

namespace CancenAndRestartTransports.Templates.GroupLocationSelectionMode
{
    public class RandomCustomGroupLocationSelection : ITransportFlowGroupLocationSelectionMode
    {
        public string Name => "CustomRandom";

        public string Description => "Selects a random location";

        public JobType JobType => JobType.Pick;

        public string DetermineFinalLocationId(IGroup group, IEnumerable<ILocation> locations)
        {
            return locations.OrderBy(i => Guid.NewGuid().ToString()).LastOrDefault()?.Id;
        }
    }
}
