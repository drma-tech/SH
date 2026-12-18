using SH.Common.Core.Types;

namespace SH.Common.Models.Job
{
    public class WelcomeModel(string id, DateTimeOffset runAt) : JobDocument(new JobIdentity(JobType.GoPublic, id), runAt)
    {
        public string? Email { get; set; }

        protected override object?[] EqualityValues => [Id];
    }
}