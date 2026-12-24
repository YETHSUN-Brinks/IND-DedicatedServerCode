using ShipmentBAL;
using ShipmentModel.ShipDetailModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WMS.Models
{
    public class Dynamicdropdown: ShipmentViewmodel
    {
        
        DataInfo _shipmentmodel = new DataInfo();
        
        public string Selectedshipmentcontrol { get; set; }
        public List<ShipmentModel.ShipDetailModel.Tblshipmentcontroller> Tblshipmentcontrollerss
        {
            get
            {


                return _shipmentmodel.GetNewshipmentcontroller().ToList();
            }

        }

        public string Selectedshipmentype { get; set; }
        public List<ShipmentModel.ShipDetailModel.Tblshipmentype> Tblshipmentypess
        {
            get
            {


                return _shipmentmodel.GetNewShipmentype().ToList();
            }

        }

        public string Selectedcarrier { get; set; }
        public List<ShipmentModel.ShipDetailModel.Tblcarrier> Tblcarrierss
        {
            get
            {


                return _shipmentmodel.GetNewcarrier().ToList();
            }

        }
        public string SelectedCommodityUOM { get; set; }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> TblCommodityUOMss
        {
            get
            {


                return _shipmentmodel.GetNewCommodityUOM().ToList();
            }

        }

        public string SelectedModeTransfers { get; set; }
        public List<ShipmentModel.ShipDetailModel.ModeTransfer> ModeTransferss
        {
            get
            {


                return _shipmentmodel.GetnewMode().ToList();
            }

        }
    }

    public class DynamicdropdownDOM : DomesticShipmentViewmodel
    {

        DataInfo _shipmentmodel = new DataInfo();

        public string Selectedshipmentcontrol { get; set; }
        public List<ShipmentModel.ShipDetailModel.Tblshipmentcontroller> Tblshipmentcontrollerss
        {
            get
            {


                return _shipmentmodel.GetNewshipmentcontroller().ToList();
            }

        }

        public string Selectedshipmentype { get; set; }
        public List<ShipmentModel.ShipDetailModel.Tblshipmentype> Tblshipmentypess
        {
            get
            {


                return _shipmentmodel.GetNewShipmentype().ToList();
            }

        }

        public string Selectedcarrier { get; set; }
        public List<ShipmentModel.ShipDetailModel.Tblcarrier> Tblcarrierss
        {
            get
            {


                return _shipmentmodel.GetNewcarrier().ToList();
            }

        }
        public string SelectedCommodityUOM { get; set; }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> TblCommodityUOMss
        {
            get
            {


                return _shipmentmodel.GetNewCommodityUOM().ToList();
            }

        }

        public string SelectedModeTransfers { get; set; }
        public List<ShipmentModel.ShipDetailModel.ModeTransfer> ModeTransferss
        {
            get
            {


                return _shipmentmodel.GetnewMode().ToList();
            }

        }
    }
}