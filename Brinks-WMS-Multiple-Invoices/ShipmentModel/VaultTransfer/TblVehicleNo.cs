using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class TblVehicleNo
    {
        public int vehicleid { get; set; }
        public string vehicleno { get; set; }
    }

    public class TblTransferVault
    {
        public Guid Vault_Guid { get; set; }
        public Guid BrinksLocation_Guid { get; set; }
        public string Name { get; set; }
        public string VaultCode { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string Maximun { get; set; }
    }

    public class TblVaultStatus
    {
        // public Guid Guid { get; set; }
        public Guid ShipmentId { get; set; }
        public Guid HawbId { get; set; }

        public Nullable<DateTime> OpenDate { get; set; }
        public Nullable<DateTime> VaultDate { get; set; }
        public Nullable<DateTime> TransitDate { get; set; }
        public Nullable<DateTime> ArrivedDate { get; set; }
        public Nullable<DateTime> QualityCheck { get; set; }
        public Nullable<DateTime> VaultInDate { get; set; }
        public string VaultOut { get; set; }
        public string TruckNumber { get; set; }
        public string AirLineName { get; set; }
        public string AWBNumber { get; set; }
        public string invoicevalue { get; set; }
        public string DocketNo { get; set; }
        public string typeofvehicle { get; set; }
        public string vendorname { get; set; }
        public string BankRefNo { get; set; }

    }

    public class TblVaultTrackStatus
    {
        public Guid ShipmentId { get; set; }
        public Guid HawbId { get; set; }
        public int status { get; set; }
        public DateTime StatusDate { get; set; }
        public string StatusDatenew { get; set; }
        public int AddedBy { get; set; }
    }
}
