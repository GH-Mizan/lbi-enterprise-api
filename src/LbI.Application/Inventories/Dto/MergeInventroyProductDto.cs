using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LbI.Inventories.Dto
{
    public class MergeInventroyProductDto
    {
        public DateTime Date { get; set; }
        public string InvoiceNumber { get; set; }
        public int SupplierId { get; set; }
        public int StockPointId { get; set; }
        public int PurchaseById { get; set; }
        public  int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Remarks { get; set; }
    }
}
