using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.Common.Entities
{
    public class Job : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;



        public Guid CompanyId { get; set; }
        public Company Company { get; set; }


    }
}
