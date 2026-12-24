using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ShipmentDAL;
using ShipmentDAL.Interface;
using ShipmentDAL.Repository;
using ShipmentModel;
using ShipmentModel.Delivery;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.VaultTransfer;

namespace ShipmentBAL
{
   public class DataInfo
    {
       public DataAccess _dbConn;
        public DataRepository _Data;
        public DataInfo()
        {
            _dbConn = new DataAccess();
            _Data = new DataRepository(_dbConn);
        }  
        public List<commodityType> getCommodityType()
        {
            var result = _Data.getCommodityType();
            return result;
        }
        public List<ShipmentModel.CommodityGroupViewModel> GetCommodityGroupNew()
        {
            return _Data.GetCommodityGroup();
        }
        public List<Carrier> getCarriear()
        {
            var result = _Data.getCarriear();
            return result;
        }
        public List<OrigineSite_Viewmodel> GetOrigineSiteList()
        {
            var result = _Data.GetOrigineSite_List();
            return result;
        }
        public List<DischargePortViewmodel> GetPortDischargeList()
        {
            var result = _Data.GetPortDischarge_List();
            return result;
        }
        public List<string> getPermission(int GroupID, string PageName)
        {
            var result = _Data.getPermission(GroupID, PageName);
            return result;
        }

        public List<ServiceType> TransportType()
        {
            var result = _Data.TransportType();
            return result;
        }
        public List<CommodityViewModel> GetCommodity()
        {
            var result = _Data.GetCommodity();
            return result;
        }
        //Added by Priyanka 02-03-2023
        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetRealeseOrderType()
        {
            var result = _Data.GetRealeseOrderType();
            return result;
        }
        public DataSet GetCustomerList(string CustomerName, Guid CountryGuid, Guid Customer_Group_Guid)
        {
            var result = _Data.GetCustomerList(CustomerName, CountryGuid, Customer_Group_Guid);
            return result;
        }
        public DataSet GetCustomerListDOM(string CustomerName, Guid CountryGuid, Guid Customer_Group_Guid)
        {
            var result = _Data.GetCustomerListDOM(CustomerName, CountryGuid, Customer_Group_Guid);
            return result;
        }
        public DataSet GetCustomerEidtList(Guid ConsigneeGuid)
        {
            var result = _Data.GetCustomerEidtList(ConsigneeGuid);
            return result;
        }

        public List<Customer_ViewModel> GetCustomerList(string CustomerName, Guid Customer_Group_Guid, string CustomerCity)
        {
            var result = _Data.GetCustomerList(CustomerName, Customer_Group_Guid, CustomerCity);
            return result;
        }

        public List<UserModel> Login(string UserName, string Password, string ddlCountry)
        {
            var _result = _Data.Login(UserName, Password, ddlCountry);
            return _result;
        }
        public List<Menu> dynamicMenu(int UserID)
        {
            var _result = _Data.dynamicMenu(UserID);
            return _result;
        }
        public string PopulateMenuDataTable(int UserID)
        {
            var _result = _Data.PopulateMenuDataTable(UserID);
            return _result;
        }
        public List<ServiceType> getServiceType()
        {
            var result = _Data.getServiceType();
            return result;
        }
        public List<Commodity> getCommodity()
        {
            var result = _Data.getCommodity();
            return result;
        }
        public List<Customer> getCustomer()
        {
            var result = _Data.getCustomer();
            return result;
        }
        public List<Customer_ViewModel> GetCustomerList(string Guid)
        {
            var result = _Data.GetCustomerList(Guid);
            return result;
        }
        public List<ViewShipRemarks> GetShip_Remarks(Guid Shipmentid)
        {
            var result = _Data.GetShip_Remarks(Shipmentid);
            return result;
        }
        
        public DataSet CreateDataSet<T>(List<T> list)
        {
            //list is nothing or has nothing, return nothing (or add exception handling)
            if (list == null || list.Count == 0) { return null; }

            //get the type of the first obj in the list
            var obj = list[0].GetType();

            //now grab all properties
            var properties = obj.GetProperties();

            //make sure the obj has properties, return nothing (or add exception handling)
            if (properties.Length == 0) { return null; }

            //it does so create the dataset and table
            var dataSet = new DataSet();
            var dataTable = new DataTable();

            //now build the columns from the properties
            var columns = new DataColumn[properties.Length];
            for (int i = 0; i < properties.Length; i++)
            {
                columns[i] = new DataColumn(properties[i].Name, properties[i].PropertyType);
            }

            //add columns to table
            dataTable.Columns.AddRange(columns);

            //now add the list values to the table
            foreach (var item in list)
            {
                //create a new row from table
                var dataRow = dataTable.NewRow();

                //now we have to iterate thru each property of the item and retrieve it's value for the corresponding row's cell
                var itemProperties = item.GetType().GetProperties();

                for (int i = 0; i < itemProperties.Length; i++)
                {
                    dataRow[i] = itemProperties[i].GetValue(item, null);
                }

                //now add the populated row to the table
                dataTable.Rows.Add(dataRow);
            }

            //add table to dataset
            dataSet.Tables.Add(dataTable);

            //return dataset
            return dataSet;
        }
        public DataTable CreateDataTable<T>(List<T> list)
        {
            //list is nothing or has nothing, return nothing (or add exception handling)
            if (list == null || list.Count == 0) { return null; }

            //get the type of the first obj in the list
            var obj = list[0].GetType();

            //now grab all properties
            var properties = obj.GetProperties();

            //make sure the obj has properties, return nothing (or add exception handling)
            if (properties.Length == 0) { return null; }

            //it does so create the dataset and table
            var dataSet = new DataSet();
            var dataTable = new DataTable();

            //now build the columns from the properties
            var columns = new DataColumn[properties.Length];
            for (int i = 0; i < properties.Length; i++)
            {
                columns[i] = new DataColumn(properties[i].Name, properties[i].PropertyType);
            }

            //add columns to table
            dataTable.Columns.AddRange(columns);

            //now add the list values to the table
            foreach (var item in list)
            {
                //create a new row from table
                var dataRow = dataTable.NewRow();

                //now we have to iterate thru each property of the item and retrieve it's value for the corresponding row's cell
                var itemProperties = item.GetType().GetProperties();

                for (int i = 0; i < itemProperties.Length; i++)
                {
                    dataRow[i] = itemProperties[i].GetValue(item, null);
                }

                //now add the populated row to the table
                dataTable.Rows.Add(dataRow);
            }

            
            //return dataTable
            return dataTable;
        }
        //insert packinglist added by rupali
        public int insetPackingListData(DataTable dt,int username, string shipmentid)
        {
            var result = _Data.insertPackingListData(dt,username, shipmentid);
            return result;
        }
        public int insetPackingListDataDOM(DataTable dt, int username, string shipmentid)
        {
            var result = _Data.insertPackingListDataDOM(dt, username, shipmentid);
            return result;
        }
        public Dictionary<string, string> UpdateShipmentDomestic(string shipperid, int branchid, string mawbno, string invoiceno, string mawbdate, string pickupdate, decimal netweight, int contentqty, string customevalue, decimal grossweight, string noofpackages, string commoditygroup_Guid, string routeno_pickup, string custodian1name_domestic, string vehicleno, string sealno, string liablitycoverdby, string billofentry, string invoicetype, string remarks, Guid shipper_customer_Guid, Guid NetWeightUOMGuid, Guid GrossWeightUOMGuid, Guid BillToCustomer, string shipperaddress, string primarypickup, string primarypickupbranchid, string gstno, string shipid, int statusid, string Docketno, string billEntryDate, string ispackinglistrequired, string wetrequired, bool isThisRoundTrip, string primaryGuid, string executiondate, DataTable multipleInvoicedt)
        {
            var res = new Dictionary<string, string>();
            res = _Data.UpdateShipmentDomestic(shipperid, branchid, mawbno, invoiceno, mawbdate, pickupdate, netweight, contentqty, customevalue, grossweight, noofpackages, commoditygroup_Guid, routeno_pickup, custodian1name_domestic, vehicleno, sealno, liablitycoverdby, billofentry, invoicetype, remarks, shipper_customer_Guid, NetWeightUOMGuid, GrossWeightUOMGuid, BillToCustomer, shipperaddress, primarypickup, primarypickupbranchid, gstno, shipid, statusid, Docketno, billEntryDate, ispackinglistrequired, wetrequired, isThisRoundTrip, primaryGuid, executiondate, multipleInvoicedt);

            return res;
        }
        public Dictionary<string, string> InsertShipmentDomestic(string shipperid, int branchid, string mawbno, string invoiceno, string mawbdate, string pickupdate, decimal netweight, int contentqty, string customevalue, decimal grossweight, string noofpackages, string commoditygroup_Guid, string routeno_pickup, string custodian1name_domestic, string vehicleno, string sealno, string liablitycoverdby, string billofentry, string invoicetype, string remarks, Guid shipper_customer_Guid, Guid NetWeightUOMGuid, Guid GrossWeightUOMGuid, Guid BillToCustomer, string shipperaddress, string primarypickup, string primarypickupbranchid, string gstno, int statusid, string Docketno, string ispackinglistrequired, string wetrequired, bool isThisRoundTrip, string primaryGuid, string executiondate, string billEntryDate, DataTable multipleInvoicedt)
        {
            var res = new Dictionary<string, string>();
            res = _Data.InsertShipmentDomestic(shipperid, branchid, mawbno, invoiceno, mawbdate, pickupdate, netweight, contentqty, customevalue, grossweight, noofpackages, commoditygroup_Guid, routeno_pickup, custodian1name_domestic, vehicleno, sealno, liablitycoverdby, billofentry, invoicetype, remarks, shipper_customer_Guid, NetWeightUOMGuid, GrossWeightUOMGuid, BillToCustomer, shipperaddress, primarypickup, primarypickupbranchid, gstno, statusid, Docketno, ispackinglistrequired, wetrequired, isThisRoundTrip, primaryGuid, executiondate, billEntryDate, multipleInvoicedt);

            return res;
        }
        public Dictionary<string, string> Insert_SaveDarftShipmentDomestic(string shipperid, int branchid, string mawbno, string invoiceno, string mawbdate, string pickupdate, decimal netweight, int contentqty, string customevalue, decimal grossweight, string noofpackages, string commoditygroup_Guid, string routeno_pickup, string custodian1name_domestic, string vehicleno, string sealno, string liablitycoverdby, string billofentry, string invoicetype, string remarks, Guid shipper_customer_Guid, Guid NetWeightUOMGuid, Guid GrossWeightUOMGuid, Guid BillToCustomer, string shipperaddress, string primarypickup, string primarypickupbranchid, string gstno, string Docketno, string billEntryDate, string ispackinglistrequired, string wetrequired, bool isThisRoundTrip, string primaryGuid, string executiondate, DataTable multipleInvoicedt, DataTable dt_pack, int statusid)
        {
            var res = new Dictionary<string, string>();
            res = _Data.Insert_SaveDarftShipmentDomestic(shipperid, branchid, mawbno, invoiceno, mawbdate, pickupdate, netweight, contentqty, customevalue, grossweight, noofpackages, commoditygroup_Guid, routeno_pickup, custodian1name_domestic, vehicleno, sealno, liablitycoverdby, billofentry, invoicetype, remarks, shipper_customer_Guid, NetWeightUOMGuid, GrossWeightUOMGuid, BillToCustomer, shipperaddress, primarypickup, primarypickupbranchid, gstno, Docketno, billEntryDate, ispackinglistrequired, wetrequired, isThisRoundTrip, primaryGuid, executiondate, multipleInvoicedt, dt_pack, statusid);

            return res;
        }
        public List<DomesticMultipleInvoiceviewmodel> getMultipleInvoiceShipmentDataOBDOM(Guid Shipmentid)
        {
            var result = _Data.getMultipleInvoiceShipmentDataOBDOM(Shipmentid);
            return result;
        }
        public List<DomesticMultipleInvoiceviewmodel> getInvoiceListDataDOM(string shipmentId)
        {
            var result = _Data.getInvoiceListDataDOM(shipmentId);
            return result;
        }
        public List<ShipmentRichemontMultipleInvoiceviewmodel> getRichemontInvoiceListDataDOM(string shipmentId)
        {
            var result = _Data.getRichemontInvoiceListDataDOM(shipmentId);
            return result;
        }
        public List<DomesticMultipleInvoiceviewmodel> getMultipleInvoiceShipmentDataDOM(Guid Shipmentid)
        {
            var result = _Data.getMultipleInvoiceShipmentDataDOM(Shipmentid);
            return result;
        }
        public List<ShipmentCreationListModel> Search_ShipmetStatusDomestic(string statusearch, string mawbno, Guid Shipper, Guid Consignee, string Branch, string Fromdate, string Todate, string datetype, string RoundTrip)
        {
            var result = _Data.Search_ShipmetStatusDomestic(statusearch, mawbno, Shipper, Consignee, Branch, Fromdate, Todate, datetype, RoundTrip);
            return result;
        }
        public List<ShipmentCreationListModel> Search_ShipmetStatusDomestic(string statusearch, string mawbno, Guid Consignee, string Branch, string FromDate, string Todate, string datetype, string RoundTrip)
        {
            var result = _Data.Search_ShipmetStatusDomestic(statusearch, mawbno, Consignee, Branch, FromDate, Todate, datetype, RoundTrip);
            return result;
        }
        //fetch packinglist added by rupali


        //insert packinglist added by vishal
        public int insetOutBoundPackingListData(DataTable dt, int username, string shipmentid, string inboundshipmentid,string out_bound_type)
        {
            var result = _Data.insertOutBoundPackingListData(dt, username, shipmentid, inboundshipmentid, out_bound_type);
            return result;
        }
        //added by priyanka
        public List<DeliveryOutModel> GetDeliveryOutData(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate)
        {
            var result = _Data.GetDeliveryOutData(statusearch, mawbno, Shipper, Consignee, Branch, DeliveredFromDate,DeliveredTodate);
            return result;
        }
        public List<Pakcingviewmodel> getPackingListData(string shipmentId)
        {
            var result = _Data.getPackingListData(shipmentId);
            return result;
        }
        public DataSet GetShipmentDetailForEDIT(string shipmentId)
        {
            var result = _Data.getShipmentDetailForEDIT(shipmentId);
            return result;
        }
        public DataSet GetShipmentDetailForEDITDOM(string shipmentId)
        {
            var result = _Data.getShipmentDetailForEDITDOM(shipmentId);
            return result;
        }
        public ShipmentCreationListModel GetShipmentDetailForView(string shipmentId)
        {
            var result = _Data.getShipmentDetailForView(shipmentId);
            return result;
        }
        public List<ShipmentCreationListModel> getshipmentDetails()
        {
            var result = _Data.getshipmentDetails();
            return result;
        }


        //Ashish Code 19-03-2018

        //public List<ShipmentModel.ShipDetailModel.CommodityGroup> GetCommodityGroup()
        //{
        //    var result = _Data.GetCommodityGroup();
        //    return result;
        //}
        public List<ShipmentModel.ShipDetailModel.Tblflight> GetFlightList()
        {
            var result = _Data.GetFlight_List();
            return result;
        }

        public DataSet Get_ShipmentMultipledropdown()
        {
            DataSet ds = _Data.Get_ShipmentMultipledropdown();
            return ds;
        }


        //public DataSet Get_CommodityTypeByGroupID(string CommodityGrID)
        //{
        //    var result = _Data.Get_CommodityTypeByGroupID(CommodityGrID);
        //    return result;
        //}
        public string InsertShipment(DataTable dte, DataTable comdt, DataTable fdt, DataTable multipleInvoicedt)
        {
            var result = _Data.InsertShipment(dte, comdt, fdt, multipleInvoicedt);
            return result;
        }

        public string UpdateShipment(DataTable dte, DataTable comdt, DataTable fdt, string shipment_id, DataTable multipleInvoicedt)
        {
            var result = _Data.UpdateShipment(dte, comdt, fdt, shipment_id, multipleInvoicedt);
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetCommodityGroup()
        {
            var result = _Data.GetNewCommodityGroup();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetRichemontCommodityGroup()
        {
            var result = _Data.GetRichemontCommodityGroup();
            return result;
        }
        public DataSet GetPrimaryPickupDOM(string Customer_Group_Guid, string branch)
        {
            var result = _Data.GetPrimaryPickupDOM(Customer_Group_Guid, branch);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType(string commoditygroup_Guid)
        {
            var result = _Data.GetNewCommodityType(commoditygroup_Guid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.Tblshipmentype> GetNewShipmentype()
        {
            var result = _Data.GetNewShipmentype();
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.Tblshipmentcontroller> GetNewshipmentcontroller()
        {
            var result = _Data.GetNewshipmentcontroller();
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetNewCommodityUOM()
        {
            var result = _Data.GetNewCommodityUOM();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.Tblcarrier> GetNewcarrier()
        {
            var result = _Data.GetNewcarrier();
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.TblServiceType> GetShipmentype()
        {
            var result = _Data.GetNewServicelist();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.ModeTransfer> GetnewMode()
        {
            var result = _Data.GetNewModetransfer();
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetUnitList()
        {
            var result = _Data.GetUnitList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> GetCustomerCodeList()
        {
            var result = _Data.GetCustomerCodeList();
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.Tblcarrier> GetCountryList()
        {
            var result = _Data.GetCountryList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetBarList()
        {
            var result = _Data.GetBarList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetCurrencyList()
        {
            var result = _Data.GetCurrencyList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetCommodityType(string commoditygroup_Guid)
        {
            var result = _Data.GetCommodityType(commoditygroup_Guid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNEW_CommodityDefault()
        {
            var result = _Data.GetNEW_CommodityDefault();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblStatus> GetStatuslist(int parentid)
        {
            var result = _Data.GetStatuslist(parentid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipmentOrigin> GetShipmentOrigin()
        {
            var result = _Data.GetShipmentOrigin();
            return result;
        }

        public List<ShipmentCreationListModel> Search_ShipmetStatus(string statusearch, string mawbno, Guid Shipper, Guid Consignee, string Branch, bool? isFTWZ = null)
        {
            var result = _Data.Search_ShipmetStatus(statusearch, mawbno, Shipper, Consignee, Branch, isFTWZ);
            return result;
        }

        public string ShipmentCancel(string shipment_id,string CancelRemarks, int cancelby)
        {
            var result = _Data.ShipmentCancel(shipment_id, CancelRemarks, cancelby);
            return result;
        }

        public string ShipmentOutboundCancel(string shipment_id,string CancelRemarks, int cancelby)
        {
            var result = _Data.ShipmentOutboundCancel(shipment_id, CancelRemarks, cancelby);
            return result;
        }
        public string Shipmentapproved(string shipment_id,int approvedby)
        {
            var result = _Data.Shipmentapproved(shipment_id,approvedby);
            return result;
        }
        public string Shipmentapproved_DOM(string shipment_id, int approvedby)
        {
            var result = _Data.Shipmentapproved(shipment_id, approvedby);
            return result;
        }
        public string Shipmentroleback(string shipment_id, int fromstatusid, int tostatusid,int rollbackdby)
        {
            var result = _Data.Shipmentroleback(shipment_id,fromstatusid,tostatusid, rollbackdby);
            return result;
        }

        #region-------Priyanka code ---------
        public string InsertShipmentHAW(DataTable dt, Guid shipperid, Guid HAWID)
        {
            var result = _Data.InsertShipmentHAW(dt, shipperid, HAWID);
            return result;
        }

        public List<ShipmentModel.HAWBDetails> getHAWListData(string shipmentId)
        {
            var result = _Data.getHAWListData(shipmentId);
            return result;
        }

        #endregion

      
        public List<ImportShipmentPackingListExcelData> importExcelData(DataTable dt,string filepath,string filename,int uploadedby)
        {
            var result = _Data.importExcelData(dt,filepath,filename,uploadedby);
            return result;
        }
        public List<ImportShipmentPackingListExcelData> importExcelDataDOM(DataTable dt, string filepath, string filename, int uploadedby)
        {
            var result = _Data.importExcelDataDOM(dt, filepath, filename, uploadedby);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.Tblflight> FlightList_ShipmentID(string shipmentID)
        {
            var result = _Data.FlightList_ShipmentID(shipmentID);
            return result;
        }
        public string ShipmentDocumentLog(Guid shipmentid_Guid, int UserID)
        {
            var result = _Data.ShipmentDocumentLog(shipmentid_Guid, UserID);
            return result.ToString();
        }
        public string Insert_Ship_document(TblShipmentDocument filelist)
        {
            var result = _Data.Insert_Ship_document(filelist);
            return result.ToString();
        }



        public string Insert_SaveDarftShipment(DataTable dtshipment, DataTable multipleInvoicedt, DataTable fdt, DataTable dthwab, DataTable dt_pack, string shipperid, string HAWID, int statusid, decimal? weightdifference, string weightdifferenceremark)
        {
            var result = _Data.Insert_SaveDarftShipment(dtshipment, multipleInvoicedt, fdt, dthwab, dt_pack, shipperid, HAWID, statusid, weightdifference, weightdifferenceremark);
            return result.ToString();
        }
        public string Insert_SaveDarftOutBoundShipment(DataTable dtshipment, DataTable comdt, DataTable fdt, DataTable dthwab, DataTable dt_pack, string shipperid, string HAWID, int statusid, Guid shipmentid, Guid FTWZGuid, string out_bound_type, string packing_list, string country_Guid,Guid tolocation_Guid, int branchid, Guid original_shipment_Guid, Guid parent_shipment_Guid, string shipmentCode, string shipmentMode, Guid outboundshipment_Guid, DataTable multipleInboundDatatable,DataTable ShipmentInvoicelistDatatable, decimal? weightdifference, string weightdifferenceremark)

        {
            var result = _Data.Insert_SaveDarftOutBoundShipment(dtshipment, comdt, fdt, dthwab, dt_pack, shipperid, HAWID, statusid, shipmentid, FTWZGuid, out_bound_type, packing_list, country_Guid, tolocation_Guid, branchid, original_shipment_Guid, parent_shipment_Guid, shipmentCode, shipmentMode, outboundshipment_Guid, multipleInboundDatatable, ShipmentInvoicelistDatatable, weightdifference, weightdifferenceremark);

            return result.ToString();
        }
       
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatus(string shipmentID)
        {
            var result = _Data.ShipStatus(shipmentID);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatus_DOM(string shipmentID)
        {
            var result = _Data.ShipStatus_DOM(shipmentID);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatusInBound(string shipmentID)
        {
            var result = _Data.ShipStatusInBound(shipmentID);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatusOutBound(string shipmentID)
        {
            var result = _Data.ShipStatusOutBound(shipmentID);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatusDeliveredOutBound(string shipmentID)
        {
            var result = _Data.ShipStatusDeliveredOutBound(shipmentID);
            return result;
        }

        public string InsertTrackingStatus(DataTable dt, Guid shipperid, int statusid, int userId, string Remark, string VaultOut, string OBTruckNumber, string OBAWBNumber, string ModeOfTransport, string TruckNumber, string AilrLinename, string AWBNumber, string typeofvehicle, string vendorname, string DocketNumber, string Bankrefno)
        {
            var result = _Data.InsertTrackingStatus(dt, shipperid, statusid, userId, Remark, VaultOut, OBTruckNumber, OBAWBNumber, ModeOfTransport, TruckNumber, AilrLinename, AWBNumber, typeofvehicle, vendorname, DocketNumber, Bankrefno);
            return result;
        }
        public string RollBackTrackingStatus( Guid shipperid , int statusid, int UserID, string remark)
        {
            var result = _Data.RollBackTrackingStatus(shipperid, statusid, UserID, remark);
            return result;
        }

        public string CompleteRollbackstatus(Guid shipperid, int statusid, int UserID, string remark)
        {
            var result = _Data.CompleteRollbackstatus(shipperid, statusid, UserID, remark);
            return result;
        }


        public string RollBackTrackingStatusOB(Guid shipperid, int statusid, int UserID, string remark)
        {
            var result = _Data.RollBackTrackingStatusOB(shipperid, statusid, UserID, remark);
            return result;
        }
        public string CompleteShipmentRollBackTrackingStatusOB(Guid shipperid, int statusid, int UserID, string remark)
        {
            var result = _Data.CompleteShipmentRollBackTrackingStatusOB(shipperid, statusid, UserID, remark);
            return result;
        }
        public object SearchOwnerShipDetails(OwnerShipSearch obj)
        {
            throw new NotImplementedException();
        }
        public List<BranchList_ViewModel> GetBranchList()
        {
            var result = _Data.GetBranchList();
            return result;
        }

        public List<BranchList_ViewModel> GetBranchDataList(string branchId)
        {
            var result = _Data.GetBranchDataList(branchId);
            return result;
        }

        public List<BranchList_ViewModel> GetBranch(string branchId)
        {
            var result = _Data.GetBranch(branchId);
            return result;
        }
        //ended Ashish code
        public DataSet GetReleaseManagementSearchData(ShipmentModel.ReleaseManagementSearch obj)
        {
            var result = _Data.GetReleaseManagementSearch(obj);
            return result;
        }
        public List<BranchList_ViewModel> GetOBBranchDataList()
        {
            var result = _Data.GetOBBranchDataList();
            return result;
        }

        public DataTable CreateEmptyDataTable<T>(List<T> list)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in list)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
        public List<ShipmentModel.ShipDetailModel.FTWZModel> GetFTWZList()
        {
            var result = _Data.GetFTWZList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.FPDModel> GetFPDList()
        {
            var result = _Data.GetFPDList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.ShipmentListForOutbound> GetShipmentListForOutbound()
        {
            var result = _Data.GetShipmentListForOutbound();
            return result;
        }

        public int checkOutboundShipmentCreatedForMAWB(Guid shipmentid)
        {
            var result = _Data.checkOutboundShipmentCreatedForMAWB(shipmentid);
            return result;
        }

        ///////////////// Multiple invoice changes
        public List<MultipleInvoiceviewmodel> getMultipleInvoiceShipmentData(Guid Shipmentid)
        {
            var result = _Data.getMultipleInvoiceShipmentData(Shipmentid);
            return result;
        }
        public List<MultipleInvoiceviewmodel> getMultipleInvoiceShipmentDataOB(Guid Shipmentid)
        {
            var result = _Data.getMultipleInvoiceShipmentDataOB(Shipmentid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetInvoiceListOfShipment(Guid shipmentid)
        {
            var result = _Data.GetInvoiceListOfShipment(shipmentid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetCommodityListOfShipmentInvoice(string packinglistInvoice_Guid, string shipmentid)
        {
            var result = _Data.GetCommodityListOfShipmentInvoice(packinglistInvoice_Guid, shipmentid);
            return result;
        }
        public List<MultipleInvoiceviewmodel> getInvoiceListData(string shipmentId)
        {
            var result = _Data.getInvoiceListData(shipmentId);
            return result;
        }
        public List<MultipleInboundForOutboundViewModel> ChildInboundShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid)
        {
            var result = _Data.ChildInboundShipmentRead(InboundShipmentGuid, OutboundShipmentGuid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.FinnessViewModel> GetFinnessList()
        {
            var result = _Data.GetFinnessList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.BranchViewModel> GetBranchIdsList()
        {
            var result = _Data.GetBranchIdsList();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.FinnessViewModel> GetFinnessList(string CommodityGroupGuid, string CommodityTypeGuid)
        {
            var result = _Data.GetFinnessListByCommodityGroup(CommodityGroupGuid, CommodityTypeGuid);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.BranchAccess> GetBranchwiseAccessToTracking(string shipmentID)
        {
            var result = _Data.GetBranchwiseAccessToTracking(shipmentID);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.BranchAccess> GetBranchwiseAccessToTrackingRichemont(string shipmentID)
        {
            var result = _Data.GetBranchwiseAccessToTrackingRichemont(shipmentID);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.BranchAccess> GetBranchwiseAccessToTrackingOB(string shipmentID)
        {
            var result = _Data.GetBranchwiseAccessToTrackingOB(shipmentID);
            return result;
        }
        public string DeleteSelectedPackingListBarsFromShipment(DataTable packingListBarList, string shipmentid)
        {
            var result = _Data.DeleteSelectedPackingListBarsFromShipment(packingListBarList, shipmentid);
            return result;
        }
        public string DeleteAllPackingListBarsFromShipment(string shipmentid)
        {
            var result = _Data.DeleteAllPackingListBarsFromShipment(shipmentid);
            return result;
        }
        public int InsetVaultTransferPackingListData(DataTable dt, int username, string shipmentid, string inboundshipmentid)
        {
            var result = _Data.InsetVaultTransferPackingListData(dt, username, shipmentid, inboundshipmentid);
            return result;
        }
        public DataSet GetDirectDeliveryShipDoc(string shipmentId)
        {
            var result = _Data.GetDirectDeliveryShipDoc(shipmentId);
            return result;
        }

        public Dictionary<string, string> EodDataCancel(int headerid, int cancelledby)
        {
            var result = _Data.EodDataCancel(headerid, cancelledby);
            return result;
        }
        public List<ShipmentModel.Inventrydata> GeneratedViewEOD(int headerid)
        {
            var result = _Data.GeneratedViewEOD(headerid);
            return result;
        }
        public List<BranchList_ViewModel> GetBranchDetailEOD(string branchId)
        {
            var result = _Data.GetBranchDetailEOD(branchId);
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.TblShipStatusExp> ShipStatusExport(string shipmentID)
        {
            var result = _Data.ShipStatusExport(shipmentID);
            return result;
        }
        public Dictionary<string, string> ApprovedDealIn_ETF(Guid DealId, Guid ETFShipmentId, int qty, string Weight, int StatusId, string ActnBtn)
        {
            var result = _Data.DealInShipmentApproved(DealId, ETFShipmentId, qty, Weight, StatusId, ActnBtn);
            return result;
        }
        public Dictionary<string, string> CancelDealIn_ETF(Guid DealId, Guid ETFShipmentId, int StatusId, string ActnBtn, int reasonid, string remarks)
        {
            var result = _Data.DealInShipmentCancel(DealId, ETFShipmentId, StatusId, ActnBtn, reasonid, remarks);
            return result;
        }
        public List<DealInGridData> GetSerachDealIn(DealInSearch obj)
        {
            var result = _Data.GetDealInSearchDeatails_etf(obj);
            return result;
        }
        public List<ShipmentModel.TblCust> GetTblCust()
        {
            var result = _Data.GetCustList();
            return result;
        }
        public List<ShipmentModel.TblQrMutualFund> GetTblQRMutualFund()
        {
            var result = _Data.GetQRMutualFund();
            return result;
        }
        public List<ShipmentModel.TblAuthorize> GetTblAuParty()
        {
            var result = _Data.GetAuPartyList();
            return result;
        }
        public List<ShipmentModel.TblCommodity> GetTblCommodity(int branchid, string custodianId, string MumutualfundId)
        {
            var result = _Data.GetCommodityList(branchid, custodianId, MumutualfundId);
            return result;
        }
        public Dictionary<string, string> DeleteDealInDoc(long documentid)
        {
            var result = _Data.uspDeleteDealInDoc_ETF(documentid);
            return result;
        }
        public Dictionary<string, string> Insert_DealIn_ETF(Guid DealInId_Edit, Guid EtfShipId, string DealInDate, string DealInReferenceNo, Guid AuthorizePartyGuid, int qty, string weight, int StatusId, string ActionBtn, string Remarks, string DoNumber)
        {
            var result = _Data.InsertDealIn_CommonButton_ETF(DealInId_Edit, EtfShipId, DealInDate, DealInReferenceNo, AuthorizePartyGuid, qty, weight, StatusId, ActionBtn, Remarks, DoNumber);
            return result;
        }
        public Dictionary<string, string> InserDealInBar(Guid DealInId, Guid ETFShipId, DataTable dt)
        {
            var result = _Data.uspInsertBarDealIn_ETF(DealInId, ETFShipId, dt);
            return result;
        }
        public Dictionary<string, string> InsertDealInDocument(DealInDeocumentETF filelist)
        {
            var result = _Data.UploadDealInDocument(filelist);
            return result;
        }
        public Dictionary<string, string> InsertForDraftSubApproDealIn(Guid DealInId_Edit, Guid EtfShipId, string DealInDate, string DealInReferenceNo, Guid AuthorizePartyGuid, int qty, string weight, int StatusId, string Action, string Remarks, string DoNumber)
        {
            var result = _Data.InsertDealInForDraftSubApprovedButton(DealInId_Edit, EtfShipId, AuthorizePartyGuid, DealInDate, DealInReferenceNo, qty, weight, StatusId, Action, Remarks, DoNumber);
            return result;
        }
        public List<ShipmentModel.TblBranch> GetTblbranchQRETF()
        {
            var result = _Data.GetbranchlistQRetf();
            return result;
        }
        public List<ShipmentModel.TblCommodity> GetTblCommodityqretf(int branchid, string custodianId, string MumutualfundId)
        {
            var result = _Data.GetCommodityList(branchid, custodianId, MumutualfundId);
            return result;
        }
        public List<ShipmentModel.tblCustDetails> GetTblCustodians(int branchId)
        {
            var result = _Data.GetCustodianList(branchId);
            return result;
        }
        public List<ShipmentModel.TblMutualFundQRETF> GetTblMutualFund(Guid CustodianId, int barnchId, Guid Commodityid)
        {
            var result = _Data.GetMutualFundList(CustodianId, barnchId, Commodityid);
            return result;
        }
        public DataSet GetDealInETFEditDeatails(string DealId, Guid ETFShipmentID)
        {
            var result = _Data.getDealInForEDITETF(DealId, ETFShipmentID);
            return result;
        }
        public List<BranchList_ViewModel> GetBranchDetailDealInETF(string branchId)
        {
            var result = _Data.GetBranchDetaiForEtfDeal_In(branchId);
            return result;
        }
        public Dictionary<string, string> InsertPaletData(Guid ETFshipmentId, Guid RackId, string NewBoxNumber, int MaxCapacity, string ManualBoxNo)
        {
            var result = _Data.uspInsertPallet_AddPallet_ETF(ETFshipmentId, RackId, NewBoxNumber, MaxCapacity, ManualBoxNo);
            return result;
        }
        public ShipmentModel.OpenrackDetailResult OpenrackDet(Guid ETFShipmentId)
        {
            var result = _Data.uspGetOpenRackDetail_AddPallet_ETF(ETFShipmentId);
            return new ShipmentModel.OpenrackDetailResult
            {
                ListOpenrackETFDetail = result.ListOpenrackETFDetail,
                NewBoxNumber = result.NewBoxNumber
            };
        }
        public Dictionary<string, string> InsertRackData(Guid ETFshipmentId, string ClickFrom, Guid RackId, string RackNo, string BinShelfNo, int RackMaxCapacity, int BoxMaxCapacity, int BoxNumber, string ManualBoxNo)
        {
            var result = _Data.uspInsertNewRack_AddRack_ETF(ETFshipmentId, ClickFrom, RackId, RackNo, BinShelfNo, RackMaxCapacity, BoxMaxCapacity, BoxNumber, ManualBoxNo);
            return result;
        }
        public ShipmentModel.AddRackGridDetails RackAddDetails(Guid ETFShipmentId, string ClickFrom)
        {
            var result = _Data.uspGetOpenRackDetail_AddRack_ETF(ETFShipmentId, ClickFrom);
            return new ShipmentModel.AddRackGridDetails
            {
                ListOpenrackETFDetail = result.ListOpenrackETFDetail,
                NewBoxNumber = result.NewBoxNumber,
                RetStatus = result.RetStatus,
                RetMessage = result.RetMessage
            };
        }
        public List<PalletBoxDetails> GetPalletGrid(RackPalletShipIdParameter obj)
        {
            var result = _Data.GetPalletGridDetails(obj);
            return result;
        }
        public List<RackBoxDetails> GetRackGrid(RackPalletShipIdParameter obj)
        {
            var result = _Data.GetRackGridDetails(obj);
            return result;
        }
        public Dictionary<string, string> RackAvailabilityStatus(Guid ETFShipmentId)
        {
            var result = _Data.uspCheckPalletAvailabilityStatus_ETF(ETFShipmentId);
            return result;
        }
        public ETFValidationResponse ValidateBarDealIn(string add_Edit, Guid DealInId, Guid ETFShipmentId, DataTable dt)
        {
            return _Data.ValidateBarDealInETF(add_Edit, DealInId, ETFShipmentId, dt);
        }
        public List<ShipmentModel.TblMutualFund> GetTblMutualFund()
        {
            var result = _Data.GetMutualFundList();
            return result;
        }
        public List<PalletBoxModel> GetPalletBoxETFDetail(Guid MutualFund, int branchId)
        {
            var result = _Data.ETFPalletBoxDetails(MutualFund, branchId);
            return result;
        }
        public List<RackModelcs> GetrackETFDetail(Guid MutualFund, int branchId)
        {
            var result = _Data.ETFRackDetails(MutualFund, branchId);
            return result;
        }
        public List<ShipmentDealOutModel> GetDealInDataETF(ShipmentDealOutModel obj)
        {
            var result = _Data.GetDealInDetailsETF(obj);
            return result;
        }
        public List<ShipmentModel.TblCustodian> GetTblCustodians()
        {
            var result = _Data.GetCustodianList();
            return result;
        }
        public Dictionary<string, string> DealOutCancel(string shipmentdealoutid, string dealoutID, string qty, string weight, int approvedby)
        {
            var result = _Data.DealOutCancel(shipmentdealoutid, dealoutID, qty, weight, approvedby);
            return result;
        }
        public Dictionary<string, string> DealOutapproved(string shipmentdealoutid, string dealoutID, string qty, string weight, int approvedby)
        {
            var result = _Data.DealOutapproved(shipmentdealoutid, dealoutID, qty, weight, approvedby);
            return result;
        }
        public Dictionary<string, string> DeleteDealOutDoc(long documentid)
        {
            var result = _Data.uspDeleteDealOutDoc_ETF(documentid);
            return result;
        }
        public DataSet GetShipmentDetailForEDITDealOut(string shipmentId)
        {
            var result = _Data.getShipmentDetailForEDITDealOut(shipmentId);
            return result;
        }
        //Shipmen
        public List<ShipmentDealPackinglistModel> GetShipmentDealOutPackinglist(string shipmentId, string Quantity, string dealoutid, string AddEdit)
        {
            var result = _Data.GetShipmentDealOutPackinglist(shipmentId, Quantity, dealoutid, AddEdit);
            return result;
        }
        public Dictionary<string, string> Update_SaveDarftShipmentDealOut(string shipmentdealoutid, Guid commodity, Guid Custodian, Guid SubCommodity, string DealDate, string branch, string Dealqty, string Deatweight, string Dealrefno, string remarks, string statusid, string clickButton, Guid Authrizeparty, string VTRefNo)
        {
            var res = new Dictionary<string, string>();
            res = _Data.Update_SaveDarftShipmentDealOut(shipmentdealoutid, commodity, Custodian, SubCommodity, DealDate, branch, Dealqty, Deatweight, Dealrefno, remarks, statusid, clickButton, Authrizeparty, VTRefNo);
            return res;
        }
        public Dictionary<string, string> Insert_SaveDarftShipmentDealOut(string shipmentdealoutid, Guid commodity, Guid Custodian, Guid SubCommodity, string DealDate, string branch, string Dealqty, string Deatweight, string Dealrefno, string remarks, string statusid, string clickButton, Guid Authrizeparty, string VTRefNo)
        {
            var res = new Dictionary<string, string>();
            res = _Data.Insert_SaveDarftShipmentDealOut(shipmentdealoutid, commodity, Custodian, SubCommodity, DealDate, branch, Dealqty, Deatweight, Dealrefno, remarks, statusid, clickButton, Authrizeparty, VTRefNo);
            return res;
        }
        public List<DealOut_PackingList> ValidateBarDeal_Out(Guid ETFShipmentId, DataTable dt)
        {
            var result = _Data.ValidateBar_DealOut_ETF(ETFShipmentId, dt);
            return result;
        }
        public Dictionary<string, string> insetPackingListDealoutData(DataTable dt, string Etfshipmentid, string shipmentid, int username, string rdoPackingListUpld)
        {
            var result = new Dictionary<string, string>();
            result = _Data.insertPackingListDealoutData(dt, Etfshipmentid, shipmentid, username, rdoPackingListUpld);
            return result;
        }
        public Dictionary<string, string> UploadDealDocsDealOut(string shipmentdealoutId, string path, string documentname, string FileName, int addedby)
        {
            var result = new Dictionary<string, string>();
            result = _Data.UploadDealDocsDealOut(shipmentdealoutId, path, documentname, FileName, addedby);
            return result;
        }
        public List<ShipmentModel.TblMutualFund> GetMutualFundList_Dealout(string branchId, Guid custodianId, Guid commodityId)
        {
            var result = _Data.GetMutualFundList_Dealout(branchId, custodianId, commodityId);
            return result;
        }
        public DataSet GetCustomerListClubbedMovementDOM(string CustomerName)
        {
            var result = _Data.uspGetCustomerGroupMaster_DOM(CustomerName);
            return result;
        }
        public List<TblSubCommodity> ListSub_Commodity_ETF(int branchid, string custodianId, string MumutualfundId, string commodityGroup_Guid)
        {
            var result = _Data.GetSub_CommodityList(branchid, custodianId, MumutualfundId, commodityGroup_Guid);
            return result;
        }
        public List<ShipmentModel.OpenBoxdetail> GetBoxDetail(string ETFShipmentID)
        {
            var result = _Data.uspGetOpenBoxDetail_ETF(ETFShipmentID);
            return result;
        }
        public List<ShipmentModel.RejectReason> GetReason()
        {
            var result = _Data.uspGetReasonForDeletedDealIn_ETF();
            return result;
        }
        public Dictionary<string, string> DeleteDealInRecord(Guid DealId, int Reason, string Reamrks)
        {
            var result = _Data.uspdeletedealin_etf(DealId, Reason, Reamrks);
            return result;
        }
        public List<ShipmentModel.RejectReason> GetCancelReason()
        {
            var result = _Data.uspGetReasonForCancelDealIn_ETF();
            return result;
        }
        public Dictionary<string, string> RejectDealIn_ETF(Guid DealId, Guid ETFShipmentId, int StatusId, string ActnBtn, int reasonid, string remarks)
        {
            var result = _Data.uspRejectDealInRequest_ETF(DealId, ETFShipmentId, StatusId, ActnBtn, reasonid, remarks);
            return result;
        }
        public List<ShipmentModel.RejectReason> GetRejectReason()
        {
            var result = _Data.uspGetReasonForRejectDealIn_ETF();
            return result;
        }
        public string GetReportType(string custodianid, string InventoryDate, string ReportType)
        {
            var result = _Data.uspGetReportNameForConsigneeShipperReport(custodianid, InventoryDate, ReportType);
            return result;
        }
        public List<ShipmentModel.SendReportMFGrdBind> GetMFSendReport(string custodianid)
        {
            var result = _Data.GetMFMaster(custodianid);
            return result;
        }
        public Dictionary<string, string> InsertStockHoldingReport(DataTable dt)
        {
            var result = new Dictionary<string, string>();
            result = _Data.uspInsertStockHoldingReportRequest_Automailer_ETF(dt);
            return result;
        }
        public List<ShipmentModel.SendRptGrd> GetGrdDetail(string custodianid, string MutualFund_Guid)
        {
            var result = _Data.uspGetStockHoldingReporAutomailer_AuditTrail_ETF(custodianid, MutualFund_Guid);
            return result;
        }
        public List<ClubbedShipmentListingGrid> GetSerachClubbedMovement(ClubMovementSearchDOM obj)
        {
            var result = _Data.uspGetClubMovementForMainListing_DOM(obj);
            return result;
        }
        public DataSet GetShipmentDataClubShip(long clubmovementheaderid)
        {
            var result = _Data.uspGetShipmentDataByClubMovementHeader_DOM(clubmovementheaderid);
            return result;
        }
        public List<ClubShipGrid> GetClubMovement(long clubmovementheaderid)
        {
            var result = _Data.GetClubShipMovement(clubmovementheaderid);
            return result;
        }
        public List<ClubShipGrid> GetSerachClubShip(ClubShipSearch obj)
        {
            var result = _Data.GetClubShipSearch(obj);
            return result;
        }
        public Dictionary<string, string> InsertClbShipment(long clubmovementheaderid_edit, DataTable dt, int branchid, Guid billingcustomerid, Guid customer_group_guid, string movementdate, string remarks, string add_edit)
        {
            var result = new Dictionary<string, string>();
            result = _Data.uspInsertUpdateClubMovement_DOM(clubmovementheaderid_edit, dt, branchid, billingcustomerid, customer_group_guid, movementdate, remarks, add_edit);
            return result;
        }
        public Dictionary<string, string> DeleteClub(long clubmovementdetailid, long clubmovementheaderid)
        {
            var result = _Data.uspDeleteClubMovementShipment_DOM(clubmovementdetailid, clubmovementheaderid);
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> GetBillToCustomerCodeList()
        {
            var result = _Data.GetBillToCustomerCodeList();
            return result;
        }
        public DataTable GetRichemontBillingCustomers()
        {
            return _dbConn.GetRichemontBillingCustomers();
        }
        public List<ShipmentCreationListModel> SearchShipmentRichemont(string statusSearch, string mawbNo, string branchIds, string fromDate, string toDate, string dateType, string branchname, string customername, string docketno)
        {
            int? statusId = string.IsNullOrEmpty(statusSearch) ? (int?)null : Convert.ToInt32(statusSearch);

            int dateTypeInt = string.IsNullOrEmpty(dateType) ? 0 : Convert.ToInt32(dateType);

            return _Data.SearchShipmentRichemont(Guid.Empty, branchIds, statusId, mawbNo, dateTypeInt, fromDate, toDate, branchname, customername, docketno);
        }
        public List<ShipmentModel.Delivery.DeliveryOutDocument> GetShipmentTrackingDetails(string parentShipmentGuid)
        {
            if (string.IsNullOrWhiteSpace(parentShipmentGuid))
                return new List<ShipmentModel.Delivery.DeliveryOutDocument>();

            return _Data.GetShipmentDetailsForTracking(parentShipmentGuid);
        }

        public (string retStatus, string retMessage) SaveShipmentTracking(TrackingShipmentVM model)
        {
            return _Data.SaveRichemontShipmentTracking(model);
        }
        public DataTable GetInTransitDetails(Guid shipmentId)
        {
            return _Data.GetInTransitDetails(shipmentId);
        }
        public DataSet GetShipmentRichemontDetailForEDITDOM(string shipmentId)
        {
            var result = _Data.getShipmentRichemontDetailForEDITDOM(shipmentId);
            return result;
        }
        public (string retStatus, string retMessage, Guid shipmentGuid) SaveRichemontShipment(ShipmentVM model)
        {
            if (model.branchid <= 0)
                return ("Failed", "Branch is mandatory", Guid.Empty);

            if (model.InvoiceDate == null)
                return ("Failed", "Invoice Date is mandatory", Guid.Empty);

            if (model.InvoiceTable == null || model.InvoiceTable.Count == 0)
                return ("Failed", "Invoice details are required", Guid.Empty);

            if (!string.IsNullOrWhiteSpace(model.pickupdate))
            {
                if (!DateTime.TryParseExact(model.pickupdate, "dd-MM-yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var pickup))
                    return ("Failed", "Invalid Invoice Date format", Guid.Empty);

                model.pickupdate = pickup.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
            }

            if (!string.IsNullOrWhiteSpace(model.InvoiceDate))
            {
                if (!DateTime.TryParseExact(model.InvoiceDate, "dd-MM-yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var invoiceDt))
                    return ("Failed", "Invalid Invoice Date format", Guid.Empty);

                model.InvoiceDate =
                    invoiceDt.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
            }


            return _Data.SaveRichemontShipment(model);
        }
        public DataTable ValidateInvoiceExcel(List<InvoiceUploadVM> excelData)
        {
            var validRows = excelData
                .Where(x => string.IsNullOrEmpty(x.ErrorMessage))
                .ToList();

            if (!validRows.Any())
                throw new Exception("No valid rows to process.");

            var dt = ToDataTable(validRows);
            var table = ToRichemontInvoiceTVP();
            return _Data.ValidateExcelInvoices(dt, table);
        }
        public static DataTable ToRichemontInvoiceTVP()
        {
            var dt = new DataTable();
            dt.Locale = CultureInfo.InvariantCulture;

            dt.Columns.Add("shipmentinvoiceid", typeof(Guid));
            dt.Columns.Add("InvoiceNo", typeof(string));
            dt.Columns.Add("invoicedate", typeof(string));
            dt.Columns.Add("InvoiceValue", typeof(double));
            dt.Columns.Add("Commodity", typeof(string));
            dt.Columns.Add("NetWeight", typeof(double));
            dt.Columns.Add("contentqty", typeof(int));
            dt.Columns.Add("noofqty", typeof(int));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("MergeBoxNo", typeof(string));
            dt.Columns.Add("Brand", typeof(string));
            dt.Columns.Add("ConsigneeName", typeof(string));
            dt.Columns.Add("DeliveryCustomer", typeof(string));
            dt.Columns.Add("DeliveryAddress", typeof(string));
            dt.Columns.Add("TypeOfDelivery", typeof(string));
            dt.Columns.Add("DeliveryBranch", typeof(string));
            dt.Columns.Add("VaultInBranch", typeof(string));
            dt.Columns.Add("Remarks", typeof(string));
            dt.Columns.Add("commoditytypeid", typeof(Guid));
            dt.Columns.Add("BranchID", typeof(int));
            dt.Columns.Add("shipmentInvocecommodityid", typeof(Guid));
            dt.Columns.Add("action", typeof(string));

            var row = dt.NewRow();

            row["shipmentinvoiceid"] = Guid.NewGuid();
            row["invoicedate"] = DateTime.Now.ToString("yyyy-MM-dd");
            row["InvoiceValue"] = 0.0;
            row["NetWeight"] = 0.0;
            row["contentqty"] = 0;
            row["noofqty"] = 0;
            row["commoditytypeid"] = Guid.NewGuid();
            row["shipmentInvocecommodityid"] = Guid.NewGuid();
            row["action"] = "ADD";
            row["InvoiceNo"] = DBNull.Value;
            row["Commodity"] = DBNull.Value;
            row["Quantity"] = DBNull.Value;
            row["MergeBoxNo"] = DBNull.Value;
            row["Brand"] = DBNull.Value;
            row["ConsigneeName"] = DBNull.Value;
            row["DeliveryCustomer"] = DBNull.Value;
            row["DeliveryAddress"] = DBNull.Value;
            row["TypeOfDelivery"] = DBNull.Value;
            row["DeliveryBranch"] = DBNull.Value;
            row["VaultInBranch"] = DBNull.Value;
            row["Remarks"] = DBNull.Value;
            row["BranchID"] = DBNull.Value;

            dt.Rows.Add(row);
            return dt;
        }
        public static DataTable ToDataTable(List<InvoiceUploadVM> data)
        {
            var dt = new DataTable();
            dt.Locale = CultureInfo.InvariantCulture;

            dt.Columns.Add("shipmentinvoiceid", typeof(Guid));
            dt.Columns.Add("Shipment_Guid", typeof(Guid));
            dt.Columns.Add("InvoiceNo", typeof(string));
            dt.Columns.Add("invoicedate", typeof(string));
            dt.Columns.Add("InvoiceValue", typeof(decimal));
            dt.Columns.Add("Commodity", typeof(string));
            dt.Columns.Add("NetWeight", typeof(double));
            dt.Columns.Add("contentqty", typeof(int));
            dt.Columns.Add("noofqty", typeof(int));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("MergeBoxNo", typeof(string));
            dt.Columns.Add("Brand", typeof(string));
            dt.Columns.Add("ConsigneeName", typeof(string));
            dt.Columns.Add("DeliveryCustomer", typeof(string));
            dt.Columns.Add("DeliveryAddress", typeof(string));
            dt.Columns.Add("TypeOfDelivery", typeof(string));
            dt.Columns.Add("DeliveryBranch", typeof(string));
            dt.Columns.Add("VaultInBranch", typeof(string));
            dt.Columns.Add("Remarks", typeof(string));
            dt.Columns.Add("CommodityID", typeof(Guid));
            dt.Columns.Add("BranchID", typeof(int));
            dt.Columns.Add("shipmentInvocecommodityid", typeof(Guid));
            dt.Columns.Add("action", typeof(string));

            foreach (var x in data)
            {
                var row = dt.NewRow();

                row["shipmentinvoiceid"] = Guid.NewGuid();
                row["Shipment_Guid"] = DBNull.Value;
                row["InvoiceNo"] = x.InvoiceNo;
                row["invoicedate"] = DateTime.Now;
                row["InvoiceValue"] = x.InvoiceValue;
                row["Commodity"] = x.Commodity;
                row["NetWeight"] = x.NetWeight;
                row["contentqty"] = x.Quantity;
                row["noofqty"] = x.Quantity;
                row["Quantity"] = x.Quantity;
                row["MergeBoxNo"] = x.MergeBoxNo;
                row["Brand"] = x.Brand;
                row["ConsigneeName"] = x.NameOfConsignee;
                row["DeliveryCustomer"] = x.DeliveryCustomer;
                row["DeliveryAddress"] = x.DeliveryAddress;
                row["TypeOfDelivery"] = x.TypeOfDelivery;
                row["DeliveryBranch"] = x.DeliveryBranch;
                row["VaultInBranch"] = x.VaultInBranch;
                row["Remarks"] = x.Remarks;
                row["CommodityID"] = x.CommodityID;
                row["BranchID"] = (object)x.BranchID ?? DBNull.Value;
                row["shipmentInvocecommodityid"] = Guid.NewGuid();
                row["action"] = "ADD";

                dt.Rows.Add(row);
            }

            return dt;
        }
        public SPResult GetSilverData_HeaderETF(string DealId)
        {
            return _Data.GetHeaderSilverETF(DealId);
        }
        public DataSet GetBarConfirmETFSilver(string DealId)
        {
            var result = _Data.uspGetBarDetailOnConfirmScreen_AssignPallet_Silver_ETF(DealId);
            return result;
        }
        public Dictionary<string, string> Insert_SilverBar_DealIn_ETF(Guid dealInId, Guid ETFShipId, string action, DataTable dt)
        {
            var result = _Data.uspInsertAssignPalletDataTempTable_Silver_ETF(dealInId, ETFShipId, action, dt);
            return result;
        }
        public Dictionary<string, string> Reject_ETFSilver(Guid DealId, string Reject_Approve, string Rejected_Remarks)
        {
            var result = _Data.uspConfirmReject_AssignPallet_Silver_ETF(DealId, Reject_Approve, Rejected_Remarks);
            return result;
        }
        public ETFValidationResponseSilver ValidateSilverBar_ETF(Guid DealInId, DataTable dt)
        {
            return _Data.ValidatePalletAssignment(DealInId, dt);
        }
        public Dictionary<string, object> AddNewPalletSilver(Guid ETFShipID, string PalletNo, int MaxCapacity)
        {
            var result = _Data.uspCreatePallet_ETF(ETFShipID, PalletNo, MaxCapacity);
            return result;
        }
        public Dictionary<string, string> CreateETFshipment(int Brnachid, Guid MF, Guid Custodian, Guid Commodity, Guid SubCommodity)
        {
            var result = _Data.usp_AddShipmentETF(Brnachid, MF, Custodian, Commodity, SubCommodity);
            return result;
        }
        public Dictionary<string, string> Disableshipment(int Brnachid, Guid MF, Guid Custodian, Guid Commodity, Guid SubCommodity)
        {
            var result = _Data.usp_DisableShipmentETF(Brnachid, MF, Custodian, Commodity, SubCommodity);
            return result;
        }
        public List<TblSubCommodity> Sub_Commodity_ETF(string commodityGroup_Guid)
        {
            var result = _Data.uspSub_CommodityList(commodityGroup_Guid);
            return result;
        }
        public List<DealOut_SilverPackingList> ValidateSilverBarDeal_Out(Guid ETFShipmentId, DataTable dt)
        {
            var result = _Data.ValidateSilverBar_DealOut_ETF(ETFShipmentId, dt);
            return result;
        }
    }
}
