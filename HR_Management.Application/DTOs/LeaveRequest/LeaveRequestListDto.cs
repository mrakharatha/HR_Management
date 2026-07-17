using HR_Management.Application.DTOs.Common;
using System;

namespace HR_Management.Application.DTOs.LeaveRequest
{
    public class LeaveRequestListDto:BaseDto
    {
        public bool? Approved { get; set; }
        public LeaveTypeDto LeaveType { get; set; }
        public DateTime DateRequested { get; set; }

    }
}