using System;

namespace Product.Domain.Entities
{
    public class ProductAudit
    {
        public long Id { get; set; }
        public Guid ProductId { get; set; }
        public string Action { get; set; }
        public string TableName { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }

        public ProductAudit()
        {
            TableName = "Products";
            ChangedAt = DateTime.UtcNow;
        }
    }
}
