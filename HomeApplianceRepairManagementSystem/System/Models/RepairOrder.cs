using HomeApplianceRepairManagementSystem.System.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeApplianceRepairManagementSystem.System.Models
{
    public class RepairOrder
    {
        [Key] 
        public int RepairOrderId { get; set; }
        public string ApplianceType { get; set; }
        public string ProblemDescription { get; set; }
        public DateTime RequestDate { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public double? PartsCost { get; set; }
        public double? ServiceCost { get; set; }


        // علاقة One-to-One مع Invoice
        public Invoice Invoice { get; set; }


        //Customer
        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        // Techniciant
        [ForeignKey(nameof(Technician))]
        public int? TechnicianId { get; set; }
        public Technician Technician { get; set; }

        // علاقة One-to-Many مع SparePart
        public ICollection<SparePart> SpareParts { get; set; } = new List<SparePart>();


    }
}
