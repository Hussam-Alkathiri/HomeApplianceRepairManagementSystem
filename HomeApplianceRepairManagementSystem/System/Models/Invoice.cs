using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeApplianceRepairManagementSystem.System.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }
        public double PartsCost { get; set; }
        public double ServiceCost { get; set; }
        public double Total => PartsCost + ServiceCost;
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
        public int OrderId { get; set; }

        // FK إلى RepairOrder
        [ForeignKey(nameof(RepairOrder))] 
        public int RepairOrderId { get; set; }
        public RepairOrder RepairOrder { get; set; }
    }
}
