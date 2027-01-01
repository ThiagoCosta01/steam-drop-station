using System;
using System.Collections.Generic;
using System.Text;

namespace SteamDropStation.Domain.Enums
{
    public enum DropStatus
    {
        Pending,
        Running,
        Completed,
        Cancelled,
        Failed
    }
}
