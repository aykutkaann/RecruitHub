using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.DTOs
{
    public record CreateCompanyRequest
    (
         string CompanyName ,
         string Address ,
         string Field 
    );
}
