using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital2009
{
    public class MonthlySummaryDTO
    {
        public DateTime serviceDate { get; set; }
        public int fromReceiptNo { get; set; }
        public int toReceiptNo { get; set; }
        
        public decimal followup { get; set; }
        public decimal consultation { get; set; }
        public decimal totalAmount { get; set; }
        public decimal onlineAmount { get; set; }
        public decimal cashAmount { get; set; }
        public int totalReceipt { get; set; }
    }
}
