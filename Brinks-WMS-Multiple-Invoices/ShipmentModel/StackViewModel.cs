using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class StackViewModel
    {
        public Guid Guid { get; set; }

        public string StackCode { get; set; }

        public string Description { get; set; }

        public string Remark { get; set; }

        public decimal Length { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }

        public decimal Maximum { get; set; }

        public string Position { get; set; }

        public Guid Position_Guid { get; set; }

        public string Area { get; set; }

        public Guid Area_Guid { get; set; }

        public string Vault { get; set; }

        public Guid Vault_Guid { get; set; }

        public string Site { get; set; }        

        public Guid Site_Guid { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
