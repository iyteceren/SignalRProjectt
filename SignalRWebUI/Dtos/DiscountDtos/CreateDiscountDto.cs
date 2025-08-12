using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRWebUI.Dtos.DiscountDtos
{
    public class CreateDiscountDto
    {
        //public int ContactID { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public string Mail { get; set; }
        public string FooterDescription { get; set; }
        public string Description { get; set; }
        public string Amount { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
    }
}
