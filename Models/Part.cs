using System;

namespace C968Project.Models
{
    public abstract class Part
    {
        /*
        */
        public int PartID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int InStock { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        public abstract string SourceLabel { get; }
        public abstract string SourceValue { get; }

        public override string ToString()
            => $"ID: {PartID,-5}  {Name,-22} Inv: {InStock,-5} Price: {Price,10:C} {SourceLabel}: {SourceValue}";
    }
}