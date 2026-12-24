using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
  public   class RO_DOChild
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid RO_Guid { get; set; }
       // [JsonConverter(typeof(NullToDefaultConverter<Guid>))]
        public Guid DO_Guid { get; set; }


        public int RO_Avbl_Qty { get; set; }
        public decimal RO_Avbl_Weight { get; set; }
        public int RO_Selected_Qty { get; set; }
        public decimal RO_Selected_Weight { get; set; }
        //public DateTime addedon { get; set; }
        public int addedby { get; set; }
        //  public int modifiedby { get; set; }
        //public DateTime  modifiedon { get; set; }
        public int ChildFlag { get; set; }

        public Guid InvoiceId { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public Guid delivaryorderid { get; set; }
        public string selectedQtyForDO { get; set; }
        public string selectedWeightForDO { get; set; }
        public string AvailableQty { get; set; }
        public string AvailableWeight { get; set; }
    }


    public class InvoiceViewModelForDO
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid RO_Guid { get; set; }
        public Guid DO_Guid { get; set; }
        public int RO_Avbl_Qty { get; set; }
        public decimal RO_Avbl_Weight { get; set; }
        public int RO_Selected_Qty { get; set; }
        public decimal RO_Selected_Weight { get; set; }
        public int ChildFlag { get; set; }
        public Guid InvoiceId { get; set; }
        public string IBInvoiceNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string GrossWeight { get; set; }
        public string NetWeight { get; set; }
        public Guid shipmentId { get; set; }
        public Guid ro_guid { get; set; }
        public string referenceno { get; set; }
        public string InvoiceDate { get; set; }
        public string vaultindate { get; set; }
        public string AvailableQty { get; set; }
        public string AvailableWeight { get; set; }
        public string ROQty { get; set; }
        public string ROWeight { get; set; }
        public string CommodityName { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public string mawbno { get; set; }
        public string ROno { get; set; }
        public int selectedQtyForDO { get; set; }
        [RegularExpression(@"^(0|-?\d{0,16}(\.\d{0,4})?)$", ErrorMessage = "Invalid Target Price; Maximum Four Decimal Points.")]
        public decimal selectedWeightForDO { get; set; }











        [Display(Name = "Shipper Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Consignee Name")]
        public string ConsigneeName { get; set; }
        [Display(Name = "Commodity")]
        public string Commodity { get; set; }


        [Display(Name = "Net Qty")]
        public int NetQty { get; set; }


        [Display(Name = "Branch")]
        public string branchname { get; set; }
        [Display(Name = "HAWB #")]
        public string hawbno { get; set; }
        public double DOWt { get; set; }
        public int DoQty { get; set; }
        [Display(Name = "RoRef No")]


        public string ROdate { get; set; }
        public string ROAction { get; set; }

        //Sagar - to add release weight and qty



        public double releaseQty { get; set; }
        public int releaseWeight { get; set; }
    }
}
