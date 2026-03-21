using NpgsqlTypes;
using RecruitHub.Core.Common;
using RecruitHub.Core.MetaDatas;
using System;
using System.Collections.Generic;
using System.Text;


namespace RecruitHub.Core.Entities
{
    public class Job : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;



        public Guid CompanyId { get; set; }
        public Company Company { get; set; }


        public JobMetadata Metadata { get; set; } = new();

        // Full-text search vector - PostgreSQL generates this automatically
        public NpgsqlTsVector SearchVector { get; set; } = null!;

    }
}
