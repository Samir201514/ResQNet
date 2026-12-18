using System;
using System.Collections.Generic;
using System.Text;
namespace ResQNet.DAL.Enums
{
    public enum RequestStatus
    {
        Submitted = 1,
        Verified = 2,
        Assigned = 3,
        Allocated = 4,
        Fulfilled = 5,
        Rejected = 6
    }
}