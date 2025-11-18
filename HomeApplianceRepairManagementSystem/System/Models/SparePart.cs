using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeApplianceRepairManagementSystem.System.Models
{
    public class SparePart
    {
        [Key]
        public int SparePartId { get; set; }
        public int OrderId { get; set; }

        public string PartName { get; set; }
        public double UnitPrice { get; set; }
        public int Quantity { get; set; }

        public double Total => UnitPrice * Quantity;

        //  RepairOrder
        [ForeignKey(nameof(RepairOrder))]
        public int RepairOrderId { get; set; }
        public RepairOrder RepairOrder { get; set; }
    }
}

