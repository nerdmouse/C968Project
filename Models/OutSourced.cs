namespace C968Project.Models
{
    public class OutSourced : Part
    {
        public string CompanyName { get; set; } = string.Empty;

        public override string SourceLabel => "Company Name";
        public override string SourceValue => CompanyName;
    }
}