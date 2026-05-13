using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Validators
{
    public static class JobValidator
    {
        public static void ValidateCreate(JobCreateData data)
        {
            if (string.IsNullOrWhiteSpace(data.Title))
                throw new ArgumentException("Job title is required", nameof(data.Title));
            if (string.IsNullOrWhiteSpace(data.Location))
                throw new ArgumentException("Location is required", nameof(data.Location));
            if (data.CompanyId <= 0)
                throw new ArgumentException("Valid company is required", nameof(data.CompanyId));
        }

        public static void ValidateUpdate(JobUpdateData data)
        {
            if (data.Title != null && string.IsNullOrWhiteSpace(data.Title))
                throw new ArgumentException("Job title cannot be empty", nameof(data.Title));
            if (data.Location != null && string.IsNullOrWhiteSpace(data.Location))
                throw new ArgumentException("Location cannot be empty", nameof(data.Location));
        }
    }
}
