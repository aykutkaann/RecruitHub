using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.DTOs
{
    public record RegisterRequests(
     string Email,
     string Password,
     string FullName,
     string Role 
 );

    public record LoginRequests(string Email, string Password);

    public record AuthResponse(string Token, string Email, string FullName);
}
