using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Core.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; private set; }
        public DateTimeOffset CreatedAt { get;  set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get;  set; } 

    }
}
