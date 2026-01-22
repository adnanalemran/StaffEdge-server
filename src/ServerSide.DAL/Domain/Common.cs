using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Domain
{

    //For User
    public enum Role
    {
        Admin = 1,
        Employee = 2,
        unknown = 3,
        UnAuthorized = 4
    }
    public enum EmploymentType
    {
        FullTime = 1,
        PartTime=2,
        Contract=3,
        Intern =4,
    }
    public enum MaritalStatus
    {
        Single=1,
        Married=2,
        Divorced =3,
        Widowed =4,
        unknown = 5
    }

    // For Leave
    public enum LeaveStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}

