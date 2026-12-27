namespace C968Project.Models
{
    public class InHouse : Part
    {
        public int MachineID { get; set; }

        public override string SourceLabel => "Machine ID";
        public override string SourceValue => MachineID.ToString();
    }
}