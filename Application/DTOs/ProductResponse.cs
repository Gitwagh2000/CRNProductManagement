using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
        public class ProductResponse
        {
            public int Id { get; set; }

            public string ProductName { get; set; }

            public string? CreatedBy { get; set; }

            public DateTime CreatedOn { get; set; }

            public string? UpdatedBy { get; set; }

            public DateTime? UpdatedOn { get; set; }

            public bool IsActive { get; set; }
        }
}
