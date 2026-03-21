using RecruitHub.Core.MetaDatas;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.DTOs
{
    public record CreateJobRequest( string Title, string Description, 
        string Requirements, Guid CompanyId, JobMetadata Metadata);
    
}
