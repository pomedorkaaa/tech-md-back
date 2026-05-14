using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Core.Company
{
    public static class CompanyValidator
    {
        public static void ValidateCreate(CompanyCreateData data)
        {
            if (string.IsNullOrWhiteSpace(data.Name))
                throw new ArgumentException("Company name is required", nameof(data.Name));
            if (string.IsNullOrWhiteSpace(data.Location))
                throw new ArgumentException("Location is required", nameof(data.Location));
        }

        public static void ValidateUpdate(CompanyUpdateData data)
        {
            if (data.Name != null && string.IsNullOrWhiteSpace(data.Name))
                throw new ArgumentException("Company name cannot be empty", nameof(data.Name));
            if (data.Location != null && string.IsNullOrWhiteSpace(data.Location))
                throw new ArgumentException("Location cannot be empty", nameof(data.Location));
        }
    }
}
