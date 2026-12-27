using System.ComponentModel;

namespace C968Project.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int InStock { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        public BindingList<Part> AssociatedParts { get; } = new BindingList<Part>();

        public void AddAssociatedPart(Part part)
        {
            if (part == null) return;
            if (!AssociatedParts.Contains(part))
            {
                AssociatedParts.Add(part);
            }
        }

        public bool RemoveAssociatedPart(int partId)
        {
            Part? match = LookupAssociatedPart(partId);
            return match != null && AssociatedParts.Remove(match);
        }

        public Part? LookupAssociatedPart(int partId)
        {
            foreach (Part p in AssociatedParts)
            {
                if (p.PartID == partId) return p;
            }
            return null;
        }

        public override string ToString()
            => $"ID: {ProductID, -5} {Name, -22} Inv: {InStock, -5}  Price: {Price, 10:C}";
    }
}