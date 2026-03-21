using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.MetaDatas
{
    public class JobMetadata
    {

        public List<string> Skills { get; set; } = new();
        public List<string> Benefits { get; set; } = new();
        public SalaryRange Salary { get; set; } = new();
        public string JobType { get; set; } = "Full-time";

    }

    public class SalaryRange
    {
        public decimal Min { get; set; }
        public decimal Max { get; set; }
    }
}
