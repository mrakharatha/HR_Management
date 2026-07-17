using HR_Management.Domain;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using HR_Management.Application.DTOs.Common;

namespace HR_Management.Application.DTOs.LeaveRequest
{
    public class LeaveRequestDto:BaseDto
    {
        public int LeaveTypeId { get; set; }
        public string RequestComments { get; set; }
        public bool? Approved { get; set; }
        public bool Cancelled { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime DateRequested { get; set; }
        public DateTime DateActioned { get; set; }




        public LeaveTypeDto LeaveType { get; set; }
    }
}