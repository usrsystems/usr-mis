using System;
using System.ComponentModel.DataAnnotations;

namespace USR.Business.Model
{
    public class WorkProcess
    {
        public WorkProcess()
        {
            DateCreated = DateTime.Now;
        }

        [Key]
        public int Id { get; set; }

        public WorkProcessType Type { get; set; }

        public double PercentComplete { get; set; }

        public bool IsRunning { get; set; }

        public bool IsComplete { get; set; }

        public string Status { get; set; }

        public string Error { get; set; }

        public DateTime DateCreated { get; set; }

        public bool CancelRequested { get; set; }
    }
}