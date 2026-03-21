using RecruitHub.Core.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.Entities
{
    public class Company : BaseEntity
    {
        public string CompanyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Field { get; set; } = string.Empty;

        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
