using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Domain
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
        FullTime,
        PartTime,
        Contract,
        Intern
    }
    public enum MaritalStatus
    {
        Single,
        Married,
        Divorced,
        Widowed,
        unknown
    }
}
