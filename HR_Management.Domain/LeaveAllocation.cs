using HR_Management.Domain.Common;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR_Management.Domain
{
    public class LeaveAllocation: BaseDomainEntity
    {
        public int LeaveTypeId { get; set; }
        public int NumberOfDays { get; set; }
        public int Period { get; set; }



        [ForeignKey(nameof(LeaveTypeId))]
        public LeaveType LeaveType { get; set; }
    }
}