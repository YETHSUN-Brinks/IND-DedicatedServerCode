using ShipmentDAL.Interface;
using ShipmentModel;
using ShipmentModel.Delivery;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ShipmentDAL.Repository
{
    public class DeliveryRepository : DeliveryInterface
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;
        public DeliveryRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }
    public List<ReleaseOrder> getReleaseOrder(ReleaseOrderSearch obj)
 {
     if (obj.Branchid == "" || obj.Branchid == null)
     {
         obj.Branchid = SessionParam.User_BranchIDs;
     }
     List<ReleaseOrder> lstReleaseOrder = new List<ReleaseOrder>();
     try
     {
                 //updated on 21052024 for release order
         if (obj.ReleaseFromDate == "" || obj.ReleaseFromDate == "null")
         {
             obj.ReleaseFromDate = obj.ReleaseToDate;
         }

         if (obj.ReleaseToDate == "" || obj.ReleaseToDate == "null")
         {
             obj.ReleaseToDate = obj.ReleaseFromDate;
         }

         SqlParameter[] param = {
             new SqlParameter("@shipper_customer_Guid", obj.ShipperGuid),
             new SqlParameter("@consignee_customer_Guid", obj.ConsigneeGuid),
             new SqlParameter("@branchids", obj.Branchid),
             new SqlParameter("@statusid", obj.StatusId),
             new SqlParameter("@mawbno", obj.Mawbno),
           //updated on 21052024 for release order
             new SqlParameter("@Releasefromdate",obj.ReleaseFromDate),
             new SqlParameter("@Releasetodate",obj.ReleaseToDate),
             new SqlParameter("@IncludeStatusId",obj.IncludeStatusid)
         };
         ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetReleaseOrder", param);
         dt = ds.Tables[0];
         foreach (DataRow dr in dt.Rows)
         {
             lstReleaseOrder.Add(new ReleaseOrder
             {
                 RO_Guid = (System.Guid)(dr["RO_Guid"]),
                 shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                 hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                 mawbno = Convert.ToString(dr["mawbno"]),
                 BalanceStock = dr["Balance Stock"] != DBNull.Value ? Convert.ToInt32(dr["Balance Stock"]) : 0,
                 BalanceWeight = dr["Balance Weight"] != DBNull.Value ? Convert.ToDecimal(dr["Balance Weight"]) : 0,
                 branchname = Convert.ToString(dr["branchname"]),
                 CommodityType = Convert.ToString(dr["Commodity Type"]),
                 ConsigneeName = Convert.ToString(dr["Consignee Name"]),
                 referenceno = Convert.ToString(dr["referenceno"]),
                 releaseorderdate = Convert.ToDateTime(dr["releaseorderdate"]),
                 releaseqty = Convert.ToInt32(dr["releaseqty"]),
                 releaseweight = Convert.ToDecimal(dr["releaseweight"]),
                 ShipperName = Convert.ToString(dr["Shipper Name"]),
                 statusname = Convert.ToString(dr["statusname"]),
                 WeightType = Convert.ToString(dr["WeightType"]),
                 IsPackListMandatory = Convert.ToBoolean(dr["IsPackListMandatory"]),
                 InvoiceNumber = Convert.ToString(dr["invoiceno"])
             });
         }
     }
     catch (Exception ex)
     {
     }
     return lstReleaseOrder;
 }
        public string ROCancel(CancelReleaseOrderHeader header, ReleaseOrderDocument docs)
        {
            int res = -1;

            try
            {
                SqlParameter[] param = {
                                            new SqlParameter("@releaseorder_Guid", header.releaseorder_Guid) ,
                                            new SqlParameter("@shipmentid_Guid", header.shipmentid_Guid) ,
                                            new SqlParameter("@hawbid_Guid",header.hawbid_Guid) ,
                                            new SqlParameter("@mawbno", header.mawbno) ,
                                            new SqlParameter("@cancelqty",header.cancelqty) ,
                                            new SqlParameter("@cancelweight",header.cancelweight) ,
                                            new SqlParameter("@CreatedBy",header.CreatedBy) ,
                                            new SqlParameter("@remark", header.cancelremarks) ,
                                            new SqlParameter("@document_type",docs.document_type) ,
                                            new SqlParameter("@path",docs.path ) ,
                                            new SqlParameter("@filename", docs.filename)
                                           };
                res = _dbConn.GetExecuteScalarForUDT("usp_CancelReleaseOrder", param);
            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }
        public string ROapproved(string RO_id, int approvedby)
        {
            int res = 0;
            try
            {
                SqlParameter uname = new SqlParameter("@userid", approvedby);
                SqlParameter oup = new SqlParameter("@releaseorder_Guid", new Guid(RO_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;

                SqlParameter[] param = { oup, uname };
                res = _dbConn.GetExecuteScalarForUDT("usp_ApproveReleaseOrder", param);

            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }
        #region---Delivery Order Code------
        ///Ashish shirole
        ///09-04-2018
        public List<ShipmentModel.Delivery.Do_ViewModel> GetDeliveryList()
        {
            string branchid = SessionParam.User_BranchIDs;
            List<ShipmentModel.Delivery.Do_ViewModel> listdo = new List<ShipmentModel.Delivery.Do_ViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@mawbno", DBNull.Value),
                    new SqlParameter("@branchids", branchid),
                    new SqlParameter ("@statusid",21)
                };
                //SqlParameter sp_mwab = new SqlParameter("@mawbno", mwabno);
                //sp_mwab.SqlDbType = SqlDbType.VarChar;
                //SqlParameter sp_branchid = new SqlParameter("@branchids", branchid);
                //sp_mwab.SqlDbType = SqlDbType.VarChar;
                //SqlParameter sp_statusid = new SqlParameter("@statusid", statusid);
                //sp_mwab.SqlDbType = SqlDbType.Int;
                //SqlParameter[] param = { sp_mwab, sp_branchid, sp_statusid };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrder", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.Do_ViewModel
                    {
                        DO_Guid = (System.Guid)(dr["DO_Guid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        deliveryorderqty = Convert.ToInt32(dr["deliveryorderqty"]),
                        deliveryorderweight = Convert.ToInt32(dr["deliveryorderweight"]),
                        deliverydate = Convert.ToDateTime(dr["deliverydate"]),
                        BalanceStock = Convert.ToInt32(dr["BalanceStock"]),
                        doreferenceno = Convert.ToString(dr["doreferenceno"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listdo;
        }

        public List<ShipmentModel.Delivery.Do_ViewModel> Get_SearchDeliveryOrderList(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate)
        {
            int statusdid = statusearch != "" ? Convert.ToInt32(statusearch) : 0;
            List<ShipmentModel.Delivery.Do_ViewModel> listdo = new List<ShipmentModel.Delivery.Do_ViewModel>();
            if (Branch == "" || Branch == null)
            {
                Branch = SessionParam.User_BranchIDs;
            }
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@mawbno", mawbno),
                    new SqlParameter("@branchids", Branch),
                    new SqlParameter ("@statusid",statusdid),
                    //added by Priyanka 01092023
                    new SqlParameter ("@Shipperid","00000000-0000-0000-0000-000000000000"),
                    new SqlParameter ("@Consigneeid","00000000-0000-0000-0000-000000000000"),
                    new SqlParameter ("@deliveryfromdate",DeliveredFromDate),
                    new SqlParameter ("@deliverytodate",DeliveredTodate)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrder", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.Do_ViewModel
                    {
                        DO_Guid = (System.Guid)(dr["DO_Guid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        deliveryorderqty = Convert.ToInt32(dr["deliveryorderqty"]),
                        deliveryorderweight = Convert.ToDouble(dr["deliveryorderweight"]),
                        deliverydate = Convert.ToDateTime(dr["deliverydate"]),
                        BalanceStock = dr["BalanceStock"] != DBNull.Value ? Convert.ToInt32(dr["BalanceStock"]) : 0,
                        doreferenceno = Convert.ToString(dr["doreferenceno"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        shipmentCategory_ID = Convert.ToString(dr["shipmentCategory_ID"]),
                        //  invoiceno = Convert.ToString(dr["invoiceno"]),
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listdo;
        }
        public DataSet GetReport()
        {
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_DeliveryChallan");
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {
            }
            return ds;
        }
        public string DOcancel(string DO_Guid,string CancelRemarks, int cancelby)
        {
            int res = 0;
            try
            {
                SqlParameter modifiedby = new SqlParameter("@userid", cancelby);
                SqlParameter oup = new SqlParameter("@deliveryorder_Guid", new Guid(DO_Guid));
                SqlParameter CancelRemarks1 = new SqlParameter("@CancelRemarks", CancelRemarks);
                oup.SqlDbType = SqlDbType.UniqueIdentifier;

                SqlParameter[] param = { oup, CancelRemarks1, modifiedby };
                res = _dbConn.GetExecuteScalarForUDT("usp_CancelDeliveryOrder", param);

            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }
            public string DOapproved(string DO_Guid, int approvedby)
            {
                int res = 0;
                try
                {
                    SqlParameter uname = new SqlParameter("@userid", approvedby);
                    SqlParameter oup = new SqlParameter("@deliveryorder_Guid", new Guid(DO_Guid));
                    oup.SqlDbType = SqlDbType.UniqueIdentifier;

                    SqlParameter[] param = { oup, uname };
                    res = _dbConn.GetExecuteScalarForUDT("usp_ApproveDeliveryOrder", param);

                }
                catch (Exception ex)
                {
                }
                return res.ToString();
            }
        #endregion
        #region  /*Rupali code 10-04-2018*/
        public List<ShipmentModel.Delivery.ShipmentForReleaseOrder> getShipmentForReleaseOrder(string branchid)
        {
             List<ShipmentModel.Delivery.ShipmentForReleaseOrder> lst = new List<ShipmentModel.Delivery.ShipmentForReleaseOrder>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForReleaseOrder", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ShipmentModel.Delivery.ShipmentForReleaseOrder
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        ShipperName = Convert.ToString(dr["Shipper Name"]),
                        ConsigneeName = Convert.ToString(dr["Consignee Name"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        netweight_UOM_Guid = (System.Guid)(dr["netweight_UOM_Guid"]),
                        RO_Guid =new Guid("00000000-0000-0000-0000-000000000000"),
						InBound_OutBound = Convert.ToString(dr["InBound_OutBound"]),
                        IsPackingListMandatoryInRO = Convert.ToBoolean(dr["IsPackingListMandatoryInRO"]),
                        InvoiceNumber = Convert.ToString(dr["InvoiceNumber"]),
                        vaultindate = Convert.ToString(dr["vaultindate"])
                    });
                }
                return lst;
            }
            catch (Exception)
            {
                throw;
            }
          
        }


        public Dictionary<string, string> EODProcessMandatory(int branchid,string EODDate)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 10);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 500);
                oup1.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@branchid", branchid) ,
                                            new SqlParameter("@eoddate", EODDate) ,
                                           oup,
                                           oup1
                                           };
                result = _dbConn.GetExecuteScalarForEOD("usp_check_isEodProcessMandatory", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }



        }


        public List<ShipmentModel.Delivery.ShipmentForOutBound> getInBoundBoundShipmentForOutBound(string branchid,string Customer_Group_Guid)
        {
            List<ShipmentModel.Delivery.ShipmentForOutBound> lst = new List<ShipmentModel.Delivery.ShipmentForOutBound>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid),
                    new SqlParameter("@Customer_Group_Guid", Customer_Group_Guid)
                    
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInBoundShipmentForReleaseOrder", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {

                    var AvailableQty = Convert.ToInt32(dr["AvailableQty"]);
                    var AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]);
                    //if (AvailableQty != 0 && AvailableWeight != 0)
                    //{
                        lst.Add(new ShipmentModel.Delivery.ShipmentForOutBound
                        {
                            shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                            hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                            mawbno = Convert.ToString(dr["mawbno"]),
                            ShipperName = Convert.ToString(dr["Shipper Name"]),
                            ConsigneeName = Convert.ToString(dr["Consignee Name"]),
                            AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                            AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                            NetQty = Convert.ToInt32(dr["NetQty"]),
                            NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                            branchname = Convert.ToString(dr["branchname"]),
                            branchid = Convert.ToInt32(dr["branchid"]),
                            hawbno = Convert.ToString(dr["hawbno"]),
                            CommodityType = Convert.ToString(dr["CommodityType"]),
                            netweight_UOM_Guid = (System.Guid)(dr["netweight_UOM_Guid"]),
                            shipper_customer_Guid = (System.Guid)(dr["shipper_customer_Guid"]),
                            shipmenttypeid = (System.Guid)(dr["shipmenttypeid"]),
                            pickup_customer_Guid = (System.Guid)(dr["pickup_customer_Guid"]),
                            pickup_site_Guid = (System.Guid)(dr["pickup_site_Guid"]),
                            delivery_customer_guid = (System.Guid)(dr["delivery_customer_guid"]),
                            delivery_site_Guid = (System.Guid)(dr["delivery_site_Guid"]),
                            origin_site_Guid = (System.Guid)(dr["origin_site_Guid"]),
                            destination_site_Guid = (System.Guid)(dr["destination_site_Guid"]),
                            servicetype_Guid = (System.Guid)(dr["servicetype_Guid"]),
                            modeoftransportid = (System.Guid)(dr["modeoftransportid"]),
                            other_expenses = dr["other_expenses"] != DBNull.Value ? Convert.ToDecimal(dr["other_expenses"]) : 0,// Convert.ToDecimal(dr["other_expenses"]),
                            commoditygroup_Guid = (System.Guid)(dr["commoditygroup_Guid"]),
                            shipmentcontroller_Guid = (System.Guid)(dr["shipmentcontroller_Guid"]),
                            LiabilityCurrency_Guid = (System.Guid)(dr["LiabilityCurrency_Guid"]),
                            InvoiceCurrency_Guid = (System.Guid)(dr["InvoiceCurrency_Guid"]),
                            grossweight_UOM_Guid = (System.Guid)(dr["grossweight_UOM_Guid"]),
                            StatusDate = Convert.ToDateTime(dr["StatusDate"]),


                        });
                    }
                //}
            }
            catch (Exception ex)
            {

            }
            return lst;
        }


        public string InsertReleaseOrderHeader(InsertReleaseOrderHeader obj, DataTable invoiceList)
        {
            //DateTime releaseDate = Convert.ToDateTime(obj.selectedreleaseorderdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //DateTime releaseonDate = Convert.ToDateTime(obj.selectedreleaseondate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            DateTime dtreleaseDate = DateTime.ParseExact(obj.selectedreleaseorderdate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string releaseDate = dtreleaseDate.ToString("MM'/'dd'/'yyyy");
            DateTime dtreleaseonDate = DateTime.ParseExact(obj.selectedreleaseondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string releaseonDate = dtreleaseonDate.ToString("MM'/'dd'/'yyyy");

            ////RAHUL
            //var dt = new DataTable();
            //dt.Columns.Add("shipmentInvoceid");
            //dt.Columns.Add("ROqty");
            //dt.Columns.Add("ROweight");
            //var invoiceList = obj.invoiceList;
            //foreach (var item in obj.invoiceList)
            //{
            //    for (int i = 0; i < obj.invoiceList.Count() ; i++)
            //    {

            //        //inserting property values to datatable rows

            //        //values[i] = obj.invoiceList[i].GetValue(item, null);

            //    }
            //    dt.Rows.Add(item.InvoiceId);
            //    dt.Rows.Add(item.ROQty);
            //    dt.Rows.Add(item.ROWeight);
            //}
            ////dt.Rows.Add(obj.invoiceList.);
            ////dt.Rows.Add();
            ////dt.Rows.Add();




            var result = "";
            try
            {
                SqlParameter oup = new SqlParameter("@releaseorder_Guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@shipmentid_Guid", obj.shipmentid_Guid) ,
                                            new SqlParameter("@invoiceList", invoiceList) ,
                                            new SqlParameter("@hawbid_Guid",obj.hawbid_Guid) ,
                                            new SqlParameter("@mawbno", obj.mawbno) ,
                                            new SqlParameter("@branchid", obj.branchid) ,
                                            new SqlParameter("@referenceno", obj.referenceno) ,
                                            new SqlParameter("@releaseorderdate",releaseDate) ,
                                            new SqlParameter("@releaseondate", releaseonDate) ,
                                            new SqlParameter("@releaseqty",obj.releaseqty) ,
                                            new SqlParameter("@releaseweight",obj.releaseweight) ,
                                            new SqlParameter("@CreatedBy",obj.CreatedBy) ,
                                            new SqlParameter("@remarks", obj.ROremarks) ,
                                            new SqlParameter("@statusid", obj.statusid) ,
                                            new SqlParameter("@isCreatedInternally", obj.isCreatedInternally),
                                             new SqlParameter("@brinksref_no",obj.brinksref_no),
                                             new SqlParameter("@IsPackListMandatory",obj.IsPackListMandatory),
                                              new SqlParameter("@releaseordertypeid",obj.releaseordertypeid),
                                               new SqlParameter("@ROABranchId",obj.ROABranchId),
                                            oup
                                           };
                result = _dbConn.GetExecuteScalarForUDT_ReturnRO_Id("usp_InsertReleaseOrderHeader", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public string UpdateReleaseOrderHeader(InsertReleaseOrderHeader obj, DataTable invoiceList)
        {
            //DateTime releaseDate = Convert.ToDateTime(obj.selectedreleaseorderdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //DateTime releaseonDate = Convert.ToDateTime(obj.selectedreleaseondate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            DateTime dtreleaseDate = DateTime.ParseExact(obj.selectedreleaseorderdate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string releaseDate = dtreleaseDate.ToString("MM'/'dd'/'yyyy");
            DateTime dtreleaseonDate = DateTime.ParseExact(obj.selectedreleaseondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string releaseonDate = dtreleaseonDate.ToString("MM'/'dd'/'yyyy");
            var result = "";
            try
            {
                SqlParameter[] param = {
                                            new SqlParameter("@shipmentid_Guid", obj.shipmentid_Guid) ,
                                            new SqlParameter("@invoiceList", invoiceList) ,
                                            new SqlParameter("@hawbid_Guid",obj.hawbid_Guid) ,
                                            new SqlParameter("@mawbno", obj.mawbno) ,
                                            new SqlParameter("@branchid", obj.branchid) ,
                                            new SqlParameter("@referenceno", obj.referenceno) ,
                                            new SqlParameter("@releaseorderdate",releaseDate) ,
                                            new SqlParameter("@releaseondate", releaseonDate) ,
                                            new SqlParameter("@releaseqty",obj.releaseqty) ,
                                            new SqlParameter("@releaseweight",obj.releaseweight) ,
                                            new SqlParameter("@CreatedBy",obj.CreatedBy) ,
                                            new SqlParameter("@remarks", obj.ROremarks) ,
                                            new SqlParameter("@statusid", obj.statusid) ,
                                            new SqlParameter("@isCreatedInternally", obj.isCreatedInternally),
                                            new SqlParameter("@releaseorder_Guid", obj.releaseorder_Guid),
                                            new SqlParameter("@IsPackListMandatory", obj.IsPackListMandatory),
                                                new SqlParameter("@releaseordertypeid", obj.releaseordertypeid),
                                            new SqlParameter("@ROABranchId", obj.ROABranchId)
                                           };
                result = _dbConn.GetExecuteScalarForROUDT("usp_UpdateReleaseOrderHeader", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        #endregion /*end*/
        public string InsertOutBoundReleaseOrderHeader(InsertReleaseOrderHeader obj)

        {

            DateTime dtreleaseDate = DateTime.ParseExact(obj.selectedreleaseorderdate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            string releaseDate = dtreleaseDate.ToString("MM'/'dd'/'yyyy");

            //DateTime dtreleaseonDate = DateTime.ParseExact(obj.selectedreleaseondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            //string releaseonDate = dtreleaseonDate.ToString("MM'/'dd'/'yyyy");

            var result = "";

            try

            {

                SqlParameter oup = new SqlParameter("@releaseorder_Guid", SqlDbType.UniqueIdentifier);

                oup.Direction = ParameterDirection.Output;

                SqlParameter[] param = {

                                            new SqlParameter("@shipmentid_Guid", obj.shipmentid_Guid) ,

                                            new SqlParameter("@hawbid_Guid",obj.hawbid_Guid) ,

                                            new SqlParameter("@mawbno", obj.mawbno) ,

                                            new SqlParameter("@branchid", obj.branchid) ,

                                            new SqlParameter("@referenceno", obj.invoiceno) ,

                                            new SqlParameter("@releaseorderdate",releaseDate) ,

                                            new SqlParameter("@releaseondate", releaseDate) ,

                                            new SqlParameter("@releaseqty",obj.releaseqty) ,

                                            new SqlParameter("@releaseweight",obj.releaseweight) ,

                                            new SqlParameter("@CreatedBy",obj.CreatedBy) ,

                                            new SqlParameter("@remarks", obj.ROremarks) ,

                                            new SqlParameter("@statusid", obj.statusid) ,

                                            new SqlParameter("@isCreatedInternally", obj.isCreatedInternally),

                                             new SqlParameter("@brinksref_no",obj.brinksref_no),

                                            oup

                                           };

                result = _dbConn.GetExecuteScalarForUDT_ReturnRO_Id("usp_InsertReleaseOrderHeader", param);

            }

            catch (Exception ex)

            {

            }

            return result;

        }





        public string UpdateOutBoundReleaseOrderHeader(InsertReleaseOrderHeader obj)

        {

            DateTime dtreleaseDate = DateTime.ParseExact(obj.selectedreleaseorderdate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            string releaseDate = dtreleaseDate.ToString("MM'/'dd'/'yyyy");

            //DateTime dtreleaseonDate = DateTime.ParseExact(obj.selectedreleaseondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            //string releaseonDate = dtreleaseonDate.ToString("MM'/'dd'/'yyyy");

            var result = "";

            try

            {

                SqlParameter[] param = {

                                            new SqlParameter("@shipmentid_Guid", obj.shipmentid_Guid) ,

                                            new SqlParameter("@hawbid_Guid",obj.hawbid_Guid) ,

                                            new SqlParameter("@mawbno", obj.mawbno) ,

                                            new SqlParameter("@branchid", obj.branchid) ,

                                            new SqlParameter("@referenceno", obj.invoiceno) ,

                                            new SqlParameter("@releaseorderdate",releaseDate) ,

                                            new SqlParameter("@releaseondate", releaseDate) ,

                                            new SqlParameter("@releaseqty",obj.releaseqty) ,

                                            new SqlParameter("@releaseweight",obj.releaseweight) ,

                                            new SqlParameter("@CreatedBy",obj.CreatedBy) ,

                                            new SqlParameter("@remarks", obj.ROremarks) ,

                                            new SqlParameter("@statusid", obj.statusid) ,

                                            new SqlParameter("@isCreatedInternally", obj.isCreatedInternally),

                                            new SqlParameter("@releaseorder_Guid", obj.releaseorder_Guid)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_UpdateReleaseOrderHeader", param);

            }

            catch (Exception ex)

            {

            }

            return result;

        }
        //Ashish code 10-04-2018
        public List<DoCreation_Viewmodel> GetDo_orderCreationList(string branchid, string delivery_Id, int ShipmentCategory)
        {
            List<ShipmentModel.Delivery.DoCreation_Viewmodel> listdo = new List<ShipmentModel.Delivery.DoCreation_Viewmodel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid),
                    new SqlParameter("@deliveryorder_Guid",new Guid (delivery_Id) ),
                    new SqlParameter("@ShipmentCategory_ID",ShipmentCategory)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForDeliveryOrder", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.DoCreation_Viewmodel
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDouble(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        hawbid_Guid = dr["hawbid_Guid"] != DBNull.Value ? (System.Guid)(dr["hawbid_Guid"]) : Guid.Empty,
                        ShipmentControllerCode = Convert.ToString(dr["ShipmentControllerCode"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        ShipmentControl = Convert.ToString(dr["ShipmentController"]),
                        netweighttype = Convert.ToString(dr["netweighttype"]),
                        OBInvoiceNo = Convert.ToString(dr["OBInvoiceNo"]),
                        ConsigneeCode = Convert.ToString(dr["Consignee_Customer_Code"]),
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }

        public List<DeliveryTypeList> GetDeliveryTypelist()
        {
            List<ShipmentModel.Delivery.DeliveryTypeList> listtype = new List<ShipmentModel.Delivery.DeliveryTypeList>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryType");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listtype.Add(new ShipmentModel.Delivery.DeliveryTypeList
                    {
                        deliveryType_Guid = (System.Guid)(dr["deliveryType_Guid"]),
                        DeliveryType = Convert.ToString(dr["DeliveryType"]),
                        DeliveryTypeCode = Convert.ToString(dr["DeliveryTypeCode"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listtype;
        }
        public List<ShipmentModel.Delivery.AuthorizationPerson> GetAuthorization_DeliveryCustomer(string deliveryGuid)
        {
            List<ShipmentModel.Delivery.AuthorizationPerson> listtype = new List<ShipmentModel.Delivery.AuthorizationPerson>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@customer_Guid", deliveryGuid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAuthorizPerson", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listtype.Add(new ShipmentModel.Delivery.AuthorizationPerson
                    {
                        authorizperson_Guid = (System.Guid)(dr["authorizperson_Guid"]),
                        personname = Convert.ToString(dr["personname"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listtype;
        }
        public List<BrinksCutodian> GetListBrinksCutodian(string branchid)
        {
            List<ShipmentModel.Delivery.BrinksCutodian> listtype = new List<ShipmentModel.Delivery.BrinksCutodian>();
            try
            {
                SqlParameter param = new SqlParameter("@branchid", branchid);
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksCutodian");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listtype.Add(new ShipmentModel.Delivery.BrinksCutodian
                    {
                        employeeid = Convert.ToInt32(dr["employeeid"]),
                        employeename = Convert.ToString(dr["employeename"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listtype;
        }

        public List<RouteList> GetRouteList(string branchid)
        {
            List<ShipmentModel.Delivery.RouteList> listtype = new List<ShipmentModel.Delivery.RouteList>();
            try
            {
                SqlParameter param = new SqlParameter("@branchid", branchid);
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetRoute");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listtype.Add(new ShipmentModel.Delivery.RouteList
                    {
                        routeid = Convert.ToString(dr["routeid"]),
                        routeno = Convert.ToString(dr["routeno"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listtype;
        }

        public string Insert_DeliveryOrder(DoInsert_Viewmodel objdo, DataTable dorolist, DataTable invoiceList,DataTable roDoMapList)
        {
            DataTable dte = new DataTable();
            dte = dorolist;
//            dorolist.Columns.Remove("InvoiceId");
            //dte.Columns.Remove("addedby");
            //DateTime deliverydate = Convert.ToDateTime(objdo._deliverydate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            DateTime dtdeliverydate = DateTime.ParseExact(objdo._deliverydate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string deliverydate = dtdeliverydate.ToString("MM'/'dd'/'yyyy");
            //added by priyanka 25082023
            string concatenatedDateTime = $"{objdo.deliverydateEmail} {objdo.deliverytime}";
            string res = "";
            try
            {
                SqlParameter oup = new SqlParameter("@deliveryorder_guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;
                SqlParameter[] para ={
                   new SqlParameter("@shipmentid_Guid", objdo.shipmentid_Guid),
                   new SqlParameter("@hawbid_Guid", objdo.hawbid_Guid),
                   new SqlParameter("@deliveryto_Guid", objdo.deliveryto_Guid),
                   new SqlParameter ("@deliverydate",deliverydate),
                   new SqlParameter("@deliverytype_Guid",objdo.deliverytype_Guid),
                   new SqlParameter ("@mawbno",objdo.mawbno),
                   new SqlParameter ("@branchid",objdo.branchid),
                   new SqlParameter ("@doreferenceno",objdo.doreferenceno),
                   new SqlParameter ("@deliveryorderqty",objdo.deliveryorderqty),
                   new SqlParameter ("@deliveryorderweight",objdo.deliveryorderweight),
                   new SqlParameter ("@authorizedperson_Guid",objdo.authorizedperson_Guid),
                                      //Start: IsInterCityDelivery: May2023 - AnithaByval
                    new SqlParameter ("@isInterCityDelivery", objdo.isInterCityDelivery),
                     new SqlParameter ("@InterCityDelivery_CityID", objdo.InterCityDelivery_CityID),
                      //added by Priyanka 25082023
                   new SqlParameter ("@DOEmailReceivedOn", concatenatedDateTime),
                   new SqlParameter ("@DORefNoAutoGenerated", objdo.refereanceno),
                     new SqlParameter ("@isExportShipment",objdo.ExportShipment),
                       new SqlParameter ("@ExportCountry",objdo.CountryName),
                        new SqlParameter ("@invoicevalue_intercity",objdo.InvoiceValue),
                        new SqlParameter ("@HSNNo",objdo.HSNNo),
                          new SqlParameter ("@BankRefNo",objdo.Bankrefno),
                    //end
                   new SqlParameter ("@routeid",objdo.routeid),
                   new SqlParameter ("@brinkscustodian1id",objdo.brinkscustodian1id),
                   new SqlParameter ("@remarks",objdo.remarks),
                   new SqlParameter ("@CreatedBy",objdo.CreatedBy),
                   new SqlParameter ("@statusid",objdo.statusid),
                   new SqlParameter ("@shipmentcontrollercode",objdo.ShipmentControllerCode),
                   oup,
                   new SqlParameter ("@udt_TblDoRoMapping",roDoMapList),
                   new SqlParameter ("@udt_TblDelivaryOrderInvoice",dorolist),
                   new SqlParameter ("@udt_TblInvoiceForDO",invoiceList)
                
                };
                res = _dbConn.GetExecuteScalarForDeliveryId_Return("usp_InsertDeliveryOrderHeader", para);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public string Update_DeliveryOrder(DoInsert_Viewmodel objdo, DataTable dorolist, DataTable invoiceList,DataTable DOROMapList)
        {
            //DateTime deliverydate = Convert.ToDateTime(objdo._deliverydate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

            DateTime dtdeliverydate = DateTime.ParseExact(objdo._deliverydate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string deliverydate = dtdeliverydate.ToString("MM'/'dd'/'yyyy");
            DataTable dte = new DataTable();
            dte = dorolist;
            //dte.Columns.Remove("addedby");
            string res = "";
          
            try
            {
                SqlParameter[] para ={
                   new SqlParameter("@shipmentid_Guid", objdo.shipmentid_Guid),
                   new SqlParameter("@hawbid_Guid", objdo.hawbid_Guid),
                   new SqlParameter("@deliveryto_Guid", objdo.deliveryto_Guid),
                   new SqlParameter ("@deliverydate",deliverydate),
                   new SqlParameter("@deliverytype_Guid",objdo.deliverytype_Guid),
                   new SqlParameter ("@mawbno",objdo.mawbno),
                     new SqlParameter ("@isExportShipment",objdo.ExportShipment),
                       new SqlParameter ("@ExportCountry",objdo.CountryName),

                           new SqlParameter ("@invoicevalue_intercity",objdo.InvoiceValue),
                            new SqlParameter ("@HSNNo",objdo.HSNNo),
                              new SqlParameter ("@BankRefNo",objdo.Bankrefno),

                   new SqlParameter ("@branchid",objdo.branchid),
                   new SqlParameter ("@doreferenceno",objdo.doreferenceno),
                   new SqlParameter ("@deliveryorderqty",objdo.deliveryorderqty),
                   new SqlParameter ("@deliveryorderweight",objdo.deliveryorderweight),
                   new SqlParameter ("@authorizedperson_Guid",objdo.authorizedperson_Guid),
                                      //Start: IsInterCityDelivery: May2023 - AnithaByval
                    new SqlParameter ("@isInterCityDelivery", objdo.isInterCityDelivery),
                                       new SqlParameter ("@InterCityDelivery_CityID", objdo.InterCityDelivery_CityID),

                    //end
                   new SqlParameter ("@routeid",objdo.routeid),
                   new SqlParameter ("@brinkscustodian1id",objdo.brinkscustodian1id),
                   new SqlParameter ("@remarks",objdo.remarks),
                   new SqlParameter ("@CreatedBy",objdo.CreatedBy),
                   new SqlParameter ("@statusid",objdo.statusid),
                 //  new SqlParameter ("@shipmentcontrollercode",objdo.ShipmentControllerCode),
                   new SqlParameter ("@deliveryorder_guid",objdo.deliveryorder_guid),
                   new SqlParameter ("@udt_TblDoRoMapping",DOROMapList),
                   new SqlParameter ("@udt_TblDelivaryOrderInvoice",dorolist),
                   new SqlParameter ("@udt_TblInvoiceForDO",invoiceList)
                  
                };
                res = _dbConn.GetExecuteScalarForDeliveryId_Return("usp_UpdateDeliveryOrderHeader", para);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        //end

        //Added By Rizwan 11-07-18
        public DataSet getROPackingListData(string shipmentid, string hawbid, string releaseorder_Guid, DataTable  invoiceList)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@releaseorder_Guid", releaseorder_Guid),
                    new SqlParameter("@invoiceList",invoiceList)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForRO", param);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public DataSet getROInvoiceListData(string shipmentid, string hawbid, string releaseorder_Guid, DataTable invoiceList)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@releaseorder_Guid", releaseorder_Guid),
                    new SqlParameter("@invoiceList",invoiceList)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPartialCancelInvoiceListForRO", param);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public DataSet getOutBoundPackingListData(string shipmentid, string hawbid, string outboundshipment_Guid)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@inbound_shipmentid_Guid", shipmentid),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@outboundshipment_Guid", outboundshipment_Guid)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForOutBound", param);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public DataSet getPCROPackingListData(string shipmentid, string hawbid, string releaseorder_Guid, string Cancel_Guid, DataTable invoiceList)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@releaseorder_Guid", releaseorder_Guid),
                    new SqlParameter("@Cancel_Guid", Cancel_Guid),
                    new SqlParameter("@invoiceList", invoiceList)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForRO_CancelPartial", param);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }

        public DataSet getPCROInvoiceListData(string shipmentid, string hawbid, string releaseorder_Guid, string Cancel_Guid)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@releaseorder_Guid", releaseorder_Guid),
                    new SqlParameter("@Cancel_Guid", Cancel_Guid)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPartialCancelInvoiceListForRO", param);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }

        #region rupali 11-04-2018
        //public List<ShipmentModel.Pakcingviewmodel> getROPackingListData(string shipmentid, string hawbid)
        //{
        //    List<ShipmentModel.Pakcingviewmodel> pckList = new List<ShipmentModel.Pakcingviewmodel>();
        //    try
        //    {
        //        SqlParameter[] param = {
        //            new SqlParameter("@shipmentid_Guid", shipmentid),
        //            new SqlParameter("@hawbid_Guid", hawbid)
        //    };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForRO", param);
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            pckList.Add(new Pakcingviewmodel
        //            {
        //                packinglistid = (System.Guid)(dr["packingListid"]),
        //                shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
        //                hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
        //                barno = Convert.ToString(dr["barno"]),
        //                boxmark = Convert.ToString(dr["boxmark"]),
        //                brand = Convert.ToString(dr["brand"]),
        //                fineness = Convert.ToString(dr["fineness"]),
        //                weight = Convert.ToDecimal(dr["weight"]),
        //                Code = Convert.ToString(dr["Code"]),
        //                bar_type_Guid = dr["bar_type_Guid"] != DBNull.Value ? (System.Guid)(dr["bar_type_Guid"]) : Guid.Empty,
        //                Barname = Convert.ToString(dr["Barname"])
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return pckList;
        //}
        public int InsertReleaseOrderPackingList(DataTable dt, int userid, Guid shipmentid_Guid, Guid hawbid_Guid, Guid releaseorder_Guid)
        {
            int result = 0;
            try
            {
                SqlParameter pTableValue = new SqlParameter("@udt_TblReleaseOrderPackingList", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udt_TblReleaseOrderPackingList]";
                SqlParameter puName = new SqlParameter("@userid", userid);
                SqlParameter pShip = new SqlParameter("@shipmentid_Guid", shipmentid_Guid);
                SqlParameter pHawb = new SqlParameter("@hawbid_Guid", hawbid_Guid);
                SqlParameter pRO = new SqlParameter("@releaseorder_Guid", releaseorder_Guid);
                SqlParameter[] param = { pTableValue, puName, pShip, pHawb, pRO };
                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertReleaseOrderPackingList", param);
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }
        #endregion
        //Ashish code 11-04-2018
        //public List<DO_packinglist> Dopackinglist_Shipmet(string shipmentid_Guid, string hawbid_Guid, DataTable objromap, string delivery_Id)
        //{
        //    List<ShipmentModel.Delivery.DO_packinglist> listtype = new List<ShipmentModel.Delivery.DO_packinglist>();
        //    objromap.Columns.Remove("shipmentid_Guid");
        //    objromap.Columns.Remove("hawbid_Guid");
        //    objromap.Columns.Remove("DO_Guid");
        //    objromap.Columns.Remove("RO_Avbl_Qty");
        //    objromap.Columns.Remove("RO_Avbl_Weight");
        //    objromap.Columns.Remove("RO_Selected_Qty");
        //    objromap.Columns.Remove("RO_Selected_Weight");
        //    objromap.Columns.Remove("addedby");
        //    objromap.Columns.Remove("ChildFlag");
        //    try
        //    {
        //        SqlParameter[] param =
        //        {
        //            new SqlParameter("@shipmentid_Guid",new Guid (shipmentid_Guid)),
        //            new SqlParameter ("@hawbid_Guid",new Guid (hawbid_Guid)),
        //            new SqlParameter ("@udt_TblReleaseOrderGuid",objromap),
        //            new SqlParameter ("@deliveryorder_Guid",delivery_Id)
        //        };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForDO", param);
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listtype.Add(new ShipmentModel.Delivery.DO_packinglist
        //            {
        //                packinglistid = (System.Guid)(dr["packinglistid"]),
        //                releaseorder_Guid = dr["releaseorder_Guid"] != DBNull.Value ? (System.Guid)(dr["releaseorder_Guid"]) : Guid.Empty,
        //                hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
        //                shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
        //                barno = Convert.ToString(dr["barno"]),
        //                brand = Convert.ToString(dr["brand"]),
        //                weight = Convert.ToDouble(dr["weight"]),
        //                weighttype =  Convert.ToString(dr["weighttype"]),
        //                fineness = Convert.ToString(dr["fineness"]),
        //                boxmark = Convert.ToString(dr["boxmark"])
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return listtype;
        //}
        public DataSet Dopackinglist_Shipmet(string shipmentid_Guid, string hawbid_Guid, string shipmentcontrollercode, DataTable objromap, string delivery_Id, string bar_type_Guid)
        {
            if (objromap != null)
            {
                objromap.Columns.Remove("shipmentid_Guid");
                objromap.Columns.Remove("hawbid_Guid");
                objromap.Columns.Remove("DO_Guid");
                objromap.Columns.Remove("RO_Avbl_Qty");
                objromap.Columns.Remove("RO_Avbl_Weight");
                objromap.Columns.Remove("RO_Selected_Qty");
                objromap.Columns.Remove("RO_Selected_Weight");
                objromap.Columns.Remove("addedby");
                objromap.Columns.Remove("ChildFlag");


                //Added by sag
                objromap.Columns.Remove("selectedQtyForDO");
                objromap.Columns.Remove("selectedWeightForDO");
                objromap.Columns.Remove("AvailableQty");
                objromap.Columns.Remove("AvailableWeight");
                objromap.Columns.Remove("delivaryorderid");
                objromap.Columns.Remove("InvoiceId");



            }
            SqlParameter[] param =
                {
                    new SqlParameter("@shipmentid_Guid",new Guid (shipmentid_Guid)),
                    new SqlParameter ("@hawbid_Guid",new Guid (hawbid_Guid)),
                    new SqlParameter ("@shipmentcontrollercode",shipmentcontrollercode),
                    new SqlParameter ("@udt_TblReleaseOrderGuid",objromap),
                    new SqlParameter ("@deliveryorder_Guid",delivery_Id),
                    new SqlParameter ("@bar_type_Guid",bar_type_Guid)
                };
            ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForDO", param);
            return ds;

        }

        public DataSet DoRHSpackinglist_Shipmet(string shipmentid_Guid, string delivery_Id)
        {
            SqlParameter[] param =
                {
                    new SqlParameter("@shipmentid_Guid",new Guid (shipmentid_Guid)),
                    new SqlParameter ("@deliveryorder_Guid",delivery_Id)
                };
            ds = _dbConn.GetStoreProcedureScalarResult("usp_GetOnlyRightHandSidePackingListForDO", param);
            return ds;
        }
        public string Insert_DoPackinglist(DataTable dt_dopacking)
        {
            string res = "";
            int username = Convert.ToInt32(SessionParam.UserID);
            
            try
            {
                SqlParameter dotable = new SqlParameter("@udt_TblDeliveryOrderPackingList", dt_dopacking);
                dotable.SqlDbType = SqlDbType.Structured;
                dotable.TypeName = "[dbo].[udt_TblDeliveryOrderPackingList]";

                SqlParameter uname = new SqlParameter("@userid", username);
                //SqlParameter oup = new SqlParameter("@Shipmentid_Guid", SqlDbType.UniqueIdentifier);
                //oup.Direction = ParameterDirection.Output;

                SqlParameter[] param = { dotable, uname };
                res = _dbConn.GetExecuteScalarForUDT_DO_PackingReturn("usp_InsertDeliveryOrderPackingList", param);

            }
            catch (Exception)
            {
                throw;
            }
            return res;
        }
        public int uploadRODocument(ReleaseOrderDocument obj)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@releaseorder_Guid", obj.ReleaseOrder_Guid),
                    new SqlParameter("@documenttype", obj.document_type),
                    new SqlParameter("@path", obj.path),
                    new SqlParameter("@filename", obj.filename),
                    new SqlParameter("@remarks", obj.remarks!=null?obj.remarks:""),
                    new SqlParameter("@userid", obj.CreatedBy),
                };
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertReleaseOrderDocument", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
           
        }
        public string Insert_DoUpload(DO_DocumentUpload filelist)
        {
            int res = 0;
            try
            {
                SqlParameter[] para ={
                   new SqlParameter("@deliveryorder_Guid", filelist.DeliveryOrder_Guid),
                   new SqlParameter("@documenttype", filelist.document_type),
                   new SqlParameter("@path", filelist.path),
                   new SqlParameter ("@filename",filelist.filename),
                   new SqlParameter("@remarks",filelist.remarks),
                   new SqlParameter ("@userid",filelist.Userid),

                };

                res = _dbConn.GetExecuteScalarForUDT("usp_InsertDeliveryOrderDocument", para);
                return res.ToString();
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public DataSet GetRODetailForEDIT(string ROId)
        {
            SqlParameter sparam = new SqlParameter("@releaseorder_Guid", ROId);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetReleaseOrder_Edit", param);
            return ds;
        }
        public DataSet GetDODocuments(string DOId)
        {
            SqlParameter sparam = new SqlParameter("@Deliveryorder_Guid", DOId);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryDocuments", param);
            return ds;
        }
        
        public DataSet GetOBDetailForEDIT(string OBId)
        {
            SqlParameter sparam = new SqlParameter("@outboundshipment_Guid", OBId);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetOutBoundDetails_Edit", param);
            return ds;
        }

        public DataSet GetDelivery_ShipmentID(string DO_Guid)
        {
            SqlParameter sparam = new SqlParameter("@deliveryorder_Guid", DO_Guid);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrder_Edit", param);
            return ds;
        }
        public Dictionary<string, string> saveReleaseOrderCommonData(InsertReleaseOrderHeader obj, DataTable dt,DataTable invoiceUdt, decimal? weightdifference, string weightdifferenceremark)
        {
            DateTime dtreleaseDate = DateTime.ParseExact(obj.selectedreleaseorderdate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string releaseDate = dtreleaseDate.ToString("MM'/'dd'/'yyyy");
            DateTime dtreleaseonDate = DateTime.ParseExact(obj.selectedreleaseondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string releaseonDate = dtreleaseonDate.ToString("MM'/'dd'/'yyyy");
            //DateTime releaseDate = Convert.ToDateTime(obj.selectedreleaseorderdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //DateTime releaseonDate = Convert.ToDateTime(obj.selectedreleaseondate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter oup = new SqlParameter("@releaseorder_Guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@releaseorder_guid_edit", obj.releaseorder_Guid) ,
                                            new SqlParameter("@shipmentid_Guid", obj.shipmentid_Guid) ,
                                            new SqlParameter("@hawbid_Guid",obj.hawbid_Guid) ,
                                            new SqlParameter("@mawbno", obj.mawbno) ,
                                            new SqlParameter("@branchid", obj.branchid) ,
                                            new SqlParameter("@referenceno", obj.referenceno) ,
                                            new SqlParameter("@releaseorderdate",releaseDate) ,
                                            new SqlParameter("@releaseondate", releaseonDate) ,
                                            new SqlParameter("@releaseqty",obj.releaseqty) ,
                                            new SqlParameter("@releaseweight",obj.releaseweight) ,
                                            new SqlParameter("@CreatedBy",obj.CreatedBy) ,
                                            new SqlParameter("@remarks", obj.ROremarks) ,
                                            new SqlParameter("@statusid", obj.statusid) ,
                                            new SqlParameter("@isCreatedInternally", obj.isCreatedInternally),
                                            new SqlParameter("@isapproved", obj.isapproved),
                                            new SqlParameter("@request_flag", obj.request_flag),
                                            new SqlParameter("@udt_TblReleaseOrderPackingList", dt),
                                            new SqlParameter("@invoiceList", invoiceUdt),
											  new SqlParameter("@weightdifference", weightdifference),
                                              new SqlParameter("@weightdifferenceremark", weightdifferenceremark),
                                              new SqlParameter("@IsPackListMandatory", obj.IsPackListMandatory),
                                                new SqlParameter("@releaseordertypeid", obj.releaseordertypeid),
                                                  new SqlParameter("@ROABranchId", obj.ROABranchId),
                                            oup
                                           };
                result = _dbConn.GetExecuteScalarForUDT_ReturnValueAndRO_Id("usp_InsertReleaseOrder_CommonButton", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return result;
        }
        public string InsertUpdateCommon_DeliveryData(DoInsert_Viewmodel objdo, DataTable dt_dopacking, DataTable dorolist,DataTable invoiceList,DataTable dtROList, decimal? weightdifference, string weightdifferenceremark)
        {
            //DateTime deliverydate = Convert.ToDateTime(objdo._deliverydate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            DateTime dtdeliverydate = DateTime.ParseExact(objdo._deliverydate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string deliverydate = dtdeliverydate.ToString("MM'/'dd'/'yyyy");
            DataTable dte = new DataTable();
            if (dorolist != null)
            {
                dte = dorolist;
                //dte.Columns.Remove("addedby");
                //  dte.Columns.Remove("ChildFlag");
            }
            //added by priyanka 25082023
            string concatenatedDateTime = $"{objdo.deliverydateEmail} {objdo.deliverytime}";

            DataTable udt_TblDelivaryOrderInvoice = dorolist;
            string res = "";

            try
            {
                SqlParameter oup = new SqlParameter("@deliveryorder_guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;
                SqlParameter dotable = new SqlParameter("@udt_TblDeliveryOrderPackingList", dt_dopacking);
                dotable.SqlDbType = SqlDbType.Structured;
                dotable.TypeName = "[dbo].[udt_TblDeliveryOrderPackingList]";
                SqlParameter[] para ={
                   new SqlParameter("@shipmentid_Guid", objdo.shipmentid_Guid),
                   new SqlParameter("@hawbid_Guid", objdo.hawbid_Guid),
                   new SqlParameter("@deliveryto_Guid", objdo.deliveryto_Guid),
                   new SqlParameter ("@deliverydate",deliverydate),
                   new SqlParameter("@deliverytype_Guid",objdo.deliverytype_Guid),
                   new SqlParameter ("@mawbno",objdo.mawbno),
                    new SqlParameter ("@isExportShipment",objdo.ExportShipment),
                     new SqlParameter ("@ExportCountry",objdo.CountryName),
                        new SqlParameter ("@invoicevalue_intercity",objdo.InvoiceValue),
                        new SqlParameter ("@HSNNo",objdo.HSNNo),
                         new SqlParameter ("@BanksRefNo",objdo.Bankrefno),

                   new SqlParameter ("@branchid",objdo.branchid),
                   new SqlParameter ("@doreferenceno",objdo.doreferenceno),
                   new SqlParameter ("@deliveryorderqty",objdo.deliveryorderqty),
                   new SqlParameter ("@deliveryorderweight",objdo.deliveryorderweight),
                   new SqlParameter ("@authorizedperson_Guid",objdo.authorizedperson_Guid),
                                      //Start: IsInterCityDelivery: May2023 - AnithaByval
                    new SqlParameter ("@isInterCityDelivery", objdo.isInterCityDelivery),
                                        new SqlParameter ("@InterCityDelivery_CityID", objdo.InterCityDelivery_CityID),

                    //end
                   new SqlParameter ("@routeid",objdo.routeid),
                   new SqlParameter ("@brinkscustodian1id",objdo.brinkscustodian1id),
                   new SqlParameter ("@remarks",objdo.remarks),
                   new SqlParameter ("@CreatedBy",objdo.CreatedBy),
                   new SqlParameter ("@statusid",objdo.statusid),
                   new SqlParameter("@deliveryorder_guid_edit",objdo.deliveryorder_guid_edit),
                   new SqlParameter ("@isapproved",objdo.ApprovedBy),
                   new SqlParameter ("@shipmentcontrollercode",objdo.ShipmentControllerCode),
                   new SqlParameter("@udt_TblDeliveryOrderPackingList", dt_dopacking),
                    //added by Priyanka 25082023
                   new SqlParameter ("@DOEmailReceivedOn", concatenatedDateTime),
                   new SqlParameter ("@DORefNoAutoGenerated", objdo.refereanceno),

                   oup,
                   new SqlParameter("@udt_TblDoRoMapping", dtROList),
                   new SqlParameter ("@udt_TblDelivaryOrderInvoice",udt_TblDelivaryOrderInvoice),
                   new SqlParameter ("@udt_TblInvoiceForDO",invoiceList),
				     new SqlParameter("@weightdifference", weightdifference),
                   new SqlParameter("@weightdifferenceremark", weightdifferenceremark)
            };
                res = _dbConn.GetExecuteScalarForDeliveryId_Return("usp_InsertDeliveryOrder_CommonButton", para);
                return res;
            }
            catch (Exception ex)
            {
                throw;
            }
            
        }

        public DataSet importROExcelData(ReleaseOrder model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipment_Guid",model.shipmentid_Guid ),
                    new SqlParameter("@hawb_Guid", model.hawbid_Guid),
                    new SqlParameter("@releaseorder_Guid", model.RO_Guid),
                    new SqlParameter("@udt_TblROPackingList_ExcelUpload", dt),
                    new SqlParameter("@udt_TblROPackingList_RightGrid", dtpackinglist),
                    new SqlParameter("@filepath",filepath ),
                    new SqlParameter("@filename", filename),
                    new SqlParameter("@uploadedby", uploadedby),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadROPackingList", param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        //public DataSet importOBExcelData(OutBound model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        //{
        //    try
        //    {
        //        SqlParameter[] param = {
        //            new SqlParameter("@shipment_Guid",model.shipmentid_Guid ),
        //            new SqlParameter("@hawb_Guid", model.hawbid_Guid),
        //            new SqlParameter("@OBshipmentid_Guid", model.OBshipmentid_Guid),
        //            new SqlParameter("@udt_TblOBPackingList_ExcelUpload", dt),
        //            new SqlParameter("@udt_TblOBPackingList_RightGrid", dtpackinglist),
        //            new SqlParameter("@filepath",filepath ),
        //            new SqlParameter("@filename", filename),
        //            new SqlParameter("@uploadedby", uploadedby),
        //        };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadOBPackingList", param);
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return ds;
        //}
        public DataSet importOBExcelData(OutBound model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@OBshipmentid_Guid", model.OBshipmentid_Guid),
                    new SqlParameter("@udt_TblOBPackingList_ExcelUpload", dt),
                    new SqlParameter("@udt_TblOBPackingList_RightGrid", dtpackinglist),
                    new SqlParameter("@filepath",filepath ),
                    new SqlParameter("@filename", filename),
                    new SqlParameter("@uploadedby", uploadedby),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadOBPackingList", param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet ExportPackingListData(string MawbNo)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@MawbNo", MawbNo)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_ExportPackingListData", param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        
        public DataSet importVTExcelData(OutBound model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@VTshipmentid_Guid", model.VTshipmentid_Guid),
                     new SqlParameter("@OBshipmentid_Guid", model.shipmentid_Guid),
                    new SqlParameter("@udt_TblOBPackingList_ExcelUpload", dt),
                    new SqlParameter("@udt_TblOBPackingList_RightGrid", dtpackinglist),
                    new SqlParameter("@filepath",filepath ),
                    new SqlParameter("@filename", filename),
                    new SqlParameter("@uploadedby", uploadedby),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadVTPackingList", param);
            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }

        public DataSet importExcelData_DeliveryOrder(ShipmentModel.ShipDetailModel.DeliveryExcelUpload_Insert model, DataTable dt, DataTable dtpackinglist, string filepath, string strFileName, int v)
        {
            List<ShipmentModel.ShipDetailModel.DeliveryExcelUpload_Insert> listflight = new List<ShipmentModel.ShipDetailModel.DeliveryExcelUpload_Insert>();
            try
            {
                //SqlParameter p_table = new SqlParameter("@udt_TblDeliveryOrderPackingList_Excel", dt);
                //p_table.SqlDbType = SqlDbType.Structured;
                //p_table.TypeName = "[dbo].[udt_TblDeliveryOrderPackingList_Excel]";
                //SqlParameter p_file = new SqlParameter("@filepath", filepath);
                //SqlParameter p_filename = new SqlParameter("@filename", strFileName);
                //SqlParameter p_upload = new SqlParameter("@uploadedby", v);
                //SqlParameter[] param = {
                //    p_table,p_file,p_filename,p_upload
                //};
                SqlParameter[] param = {
                    new SqlParameter("@shipment_Guid",model.shipmentid_Guid ),
                    new SqlParameter("@hawb_Guid", model.hawbid_Guid),
                    new SqlParameter("@deleaseorder_Guid", model.DeliveryOrder_Guid),
                    new SqlParameter("@udt_TblDeliveryOrderPackingList_Excel", dt),
                    new SqlParameter("@udt_TblDOPackingList_RightGrid", dtpackinglist),
                    new SqlParameter("@filepath",filepath ),
                    new SqlParameter("@filename", strFileName),
                    new SqlParameter("@uploadedby", v),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadDO_EXCEL", param);
                
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        #region DeliveryOut Vishal
        public List<ShipmentModel.ShipDetailModel.TblStatus> GetStatusListDeliveryOutRepo()
        {
            List<ShipmentModel.ShipDetailModel.TblStatus> listcommodity = new List<ShipmentModel.ShipDetailModel.TblStatus>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOutStatus", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblStatus
                    {
                        statusid = Convert.ToInt32(dr["statusid"]),
                        statusname = Convert.ToString(dr["statusname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listcommodity;
        }
        public List<DeliveryOutModel> GetDeliveryOutDataRepo(string statusearch, string mawbno, string Shipper, string Consignee, string branchId, string deliveryfromdate, string deliverytodate)
        {
            List<DeliveryOutModel> _result = new List<DeliveryOutModel>();
            try
            {
                Shipper = Shipper == null ? "" : Shipper;
                Consignee = Consignee == null ? "" : Consignee;

                SqlParameter[] param = {
                     new SqlParameter("@statusid", statusearch==""?null:statusearch),
                     new SqlParameter("@mawbbo", mawbno==""?null:mawbno),
                    new SqlParameter("@branchids", branchId),
                     new SqlParameter("@Shipperid",Shipper==""?"00000000-0000-0000-0000-000000000000":Shipper ),
                      new SqlParameter("@Consigneeid",Consignee==""?"00000000-0000-0000-0000-000000000000":Consignee ),
                      new SqlParameter("@deliveryfromdate", deliveryfromdate ==""?null:deliveryfromdate),
                      new SqlParameter("@deliverytodate", deliverytodate==""?null:deliverytodate),
                      new SqlParameter("@SPExecuteFrom", "StatusBAR")
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOutData_New", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    _result.Add(new ShipmentModel.Delivery.DeliveryOutModel
                    {
                        deliveryorder_Guid = (System.Guid)(dr["deliveryorder_Guid"]),
                        deliveryout_Guid = dr["deliveryout_Guid"] != DBNull.Value ? (System.Guid)(dr["deliveryout_Guid"]) : Guid.Empty,
                        mawbno = Convert.ToString(dr["mawbno"]),
                        CustomerName = Convert.ToString(dr["CustomerName"]),
                        DeliveryParty = Convert.ToString(dr["DeliveryParty"]),
                        deliverydate = Convert.ToDateTime(dr["deliverydate"]),
                        noofpices = Convert.ToInt32(dr["noofpices"]),
                        deliveryweight = Convert.ToDouble(dr["deliveryweight"]),
                        deliverytype = Convert.ToString(dr["deliverytype"]),
                        vehicleno = Convert.ToString(dr["vehicleno"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        statusId = dr["statusid"] != DBNull.Value ? Convert.ToInt32(dr["statusid"]) : new int(),
                        DORefNo = Convert.ToString(dr["doreferenceno"]),
                        branchid = Convert.ToString(dr["branchid"]),
                        Invoice = Convert.ToString(dr["invoiceno"]),
                        OutstationDelivery = Convert.ToString(dr["OutStationDelivery"]),
                        DeliveryOutstationCity = Convert.ToString(dr["DeliveryOutStationCity"]),
                        Shipper = Convert.ToString(dr["Shipper"]),
                        PDAEntry = Convert.ToString(dr["PDAEntry"]),
                        //InvoiceNo = Convert.ToString(dr["invoiceno"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        DOEmailReceivedOn = Convert.ToString(dr["DOEmailReceivedOn"]),
                        DOCreatedOn = Convert.ToString(dr["DOCreatedOn"]),
                        DOApprovedOn = Convert.ToString(dr["DOApprovedOn"]),
                        DeliveredOn = Convert.ToString(dr["DeliveredOn"]),
                        routeno = Convert.ToString(dr["routeno"]),
                        Custodian1 = Convert.ToString(dr["Custodian1"]),
                        TimeDelayInDelivery = Convert.ToString(dr["TimeDelayInDelivery"]),
                        DeliveryRemarks = Convert.ToString(dr["DeliveryRemarks"])
                    });
                }

            }
            catch (Exception ex)
            {
            }
            return _result;
        }
        public DeliveryOutModel getDeliveryOutDetailsRepo(string deliveryorder_Guid)
        {
            DeliveryOutModel deliveryData = new DeliveryOutModel();
            try
            {
                SqlParameter[] param = { new SqlParameter("@deliveryorder_Guid", deliveryorder_Guid) };
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOutData_Edit", param);
                dt = ds.Tables[0];
                deliveryData.deliveryorder_Guid = (System.Guid)(dt.Rows[0]["deliveryorder_Guid"]);
                deliveryData.deliveryout_Guid = dt.Rows[0]["deliveryout_Guid"] != DBNull.Value ? (System.Guid)(dt.Rows[0]["deliveryout_Guid"]) : Guid.Empty;
                deliveryData.mawbno = Convert.ToString(dt.Rows[0]["mawbno"]);
                deliveryData.CustomerName = Convert.ToString(dt.Rows[0]["CustomerName"]);
                deliveryData.DeliveryParty = Convert.ToString(dt.Rows[0]["DeliveryParty"]);
                deliveryData.deliverydate = Convert.ToDateTime(dt.Rows[0]["deliverydate"]);
                deliveryData.noofpices = Convert.ToInt32(dt.Rows[0]["noofpices"]);
                deliveryData.deliveryweight = Convert.ToDouble(dt.Rows[0]["deliveryweight"]);
                deliveryData.deliverytype = Convert.ToString(dt.Rows[0]["deliverytype"]);
                deliveryData.statusname = Convert.ToString(dt.Rows[0]["statusname"]);
                deliveryData.hawbno = Convert.ToString(dt.Rows[0]["hawbno"]);
                deliveryData.branchname = Convert.ToString(dt.Rows[0]["branchname"]);
                deliveryData.ShipperName = Convert.ToString(dt.Rows[0]["ShipperName"]);
                deliveryData.DORefNo = Convert.ToString(dt.Rows[0]["doreferenceno"]);
                string deliveryTypeId = Convert.ToString(dt.Rows[0]["deliverytype_Guid"]);
                deliveryData.DeliveryTypeGuid = dt.Rows[0]["deliverytype_Guid"] != DBNull.Value ? (System.Guid)(dt.Rows[0]["deliverytype_Guid"]) : Guid.Empty;
                deliveryData.VehicleId = Convert.ToInt32(dt.Rows[0]["vehicleid"]);
                deliveryData.vehicleno = Convert.ToString(dt.Rows[0]["VehicalNo"]);
                deliveryData.typeofVehical = Convert.ToString(dt.Rows[0]["TypeOfVehical"]);
                deliveryData.Unit = Convert.ToString(dt.Rows[0]["UnitType"]);
                deliveryData.statusId = Convert.ToInt32(dt.Rows[0]["statusid"]);

                deliveryData.airwayBillNo = Convert.ToString(dt.Rows[0]["airway_bill_no"]);
                deliveryData.airno = Convert.ToString(dt.Rows[0]["airNo"]);
                deliveryData.modeofTransport = Convert.ToString(dt.Rows[0]["modeof_transport"]);
                deliveryData.docketnumber = Convert.ToString(dt.Rows[0]["docketnumber"]);
                deliveryData.vendorname = Convert.ToString(dt.Rows[0]["vendorname"]);


                deliveryData.brinkscustodian1id = dt.Rows[0]["brinkscustodian1id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinkscustodian1id"]) : 0;
                deliveryData.brinkscustodian2id = dt.Rows[0]["brinkscustodian2id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinkscustodian2id"]) : 0;
                deliveryData.brinksgunman1id = dt.Rows[0]["brinksgunman1id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinksgunman1id"]) : 0;
                deliveryData.brinksgunman2id = dt.Rows[0]["brinksgunman2id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinksgunman2id"]) : 0;
                deliveryData.brinksloader1id = dt.Rows[0]["brinksloader1id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinksloader1id"]) : 0;
                deliveryData.brinksloader2id = dt.Rows[0]["brinksloader2id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinksloader2id"]) : 0;
                deliveryData.brinksdriverid = dt.Rows[0]["brinksdriverid"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["brinksdriverid"]) : 0;
                deliveryData.brinkscustodian1name = dt.Rows[0]["brinkscustodian1name"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinkscustodian1name"]) : "";
                deliveryData.brinkscustodian2name = dt.Rows[0]["brinkscustodian2name"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinkscustodian2name"]) : "";
                deliveryData.brinksgunman1name = dt.Rows[0]["brinksgunman1name"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksgunman1name"]) : "";
                deliveryData.brinksgunman2name = dt.Rows[0]["brinksgunman2name"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksgunman2name"]) : "";
                deliveryData.brinksloader1name = dt.Rows[0]["brinksloader1name"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksloader1name"]) : "";
                deliveryData.brinksloader2name = dt.Rows[0]["brinksloader2name"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksloader2name"]) : "";
                deliveryData.brinksdrivername = dt.Rows[0]["brinksdrivername"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksdrivername"]) : "";
                deliveryData.brinkscustodian1Code = dt.Rows[0]["brinkscustodian1Code"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinkscustodian1Code"]) : "";
                deliveryData.brinkscustodian2Code = dt.Rows[0]["brinkscustodian2Code"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinkscustodian2Code"]) : "";
                deliveryData.brinksgunman1Code = dt.Rows[0]["brinksgunman1Code"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksgunman1Code"]) : "";
                deliveryData.brinksgunman2Code = dt.Rows[0]["brinksgunman2Code"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksgunman2Code"]) : "";
                deliveryData.brinksloader1Code = dt.Rows[0]["brinksloader1Code"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksloader1Code"]) : "";
                deliveryData.brinksloader2Code = dt.Rows[0]["brinksloader2Code"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksloader2Code"]) : "";
                deliveryData.brinksdriverCode = dt.Rows[0]["brinksdriverCode"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["brinksdriverCode"]) : "";

                deliveryData.routeid = dt.Rows[0]["routeid"] != DBNull.Value ? Convert.ToString(dt.Rows[0]["routeid"]) : "";
                deliveryData.WeightType = Convert.ToString(dt.Rows[0]["WeightType"]);
            }
            catch (Exception)
            {
                throw;
            }
            return deliveryData;
        }
        public List<DeliveryOutModel> GetVehiclesRepo()
        {
            List<DeliveryOutModel> listVehliceNos = new List<DeliveryOutModel>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVehicleNo");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listVehliceNos.Add(new DeliveryOutModel
                    {
                        VehicleId = Convert.ToInt32(dr["vehicleid"]),
                        vehicleno = Convert.ToString(dr["vehicleno"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listVehliceNos;
        }
        public int SaveDeliveryOutDataRepo(DeliveryOutModel model)
        {
            var result = 0;
            try
            {
                SqlParameter[] param = { new SqlParameter("@deliveryorder_Guid",model.deliveryorder_Guid),
                 new SqlParameter("@deliveryout_Guid",model.deliveryout_Guid),
                    new SqlParameter("@vehicleid",model.VehicleId),
                    new SqlParameter("@vehicalNo",model.vehicleno),
                    new SqlParameter("@typeofVehical",model.typeofVehical),
                    new SqlParameter("@deliverytype_guid",model.DeliveryTypeGuid),
                    new SqlParameter("@statusid",model.statusId),
                    new SqlParameter("@brinkscustodian1id",model.brinkscustodian1id),
                    new SqlParameter("@brinkscustodian1Code",model.brinkscustodian1Code),
                    new SqlParameter("@brinkscustodian1name",model.brinkscustodian1name),
                    new SqlParameter("@brinkscustodian2id",model.brinkscustodian2id),
                    new SqlParameter("@brinkscustodian2Code",model.brinkscustodian2Code),
                    new SqlParameter("@brinkscustodian2name",model.brinkscustodian2name),
                    new SqlParameter("@brinksgunman1id",model.brinksgunman1id),
                    new SqlParameter("@brinksgunman1Code",model.brinksgunman1Code),
                    new SqlParameter("@brinksgunman1name",model.brinksgunman1name),
                    new SqlParameter("@brinksgunman2id",model.brinksgunman2id),
                    new SqlParameter("@brinksgunman2Code",model.brinksgunman2Code),
                    new SqlParameter("@brinksgunman2name",model.brinksgunman2name),
                    new SqlParameter("@brinksloader1id",model.brinksloader1id),
                    new SqlParameter("@brinksloader1Code",model.brinksloader1Code),
                    new SqlParameter("@brinksloader1name",model.brinksloader1name),
                    new SqlParameter("@brinksloader2id",model.brinksloader2id),
                    new SqlParameter("@brinksloader2Code",model.brinksloader2Code),
                    new SqlParameter("@brinksloader2name",model.brinksloader2name),
                    new SqlParameter("@brinksdriverid",model.brinksdriverid),
                    new SqlParameter("@brinksdriverCode",model.brinksdriverCode),
                    new SqlParameter("@brinksdrivername",model.brinksdrivername),
                    new SqlParameter("@routeid",model.routeid),
                    new SqlParameter("@isapproved",model.isApproved ),
                    new SqlParameter("@createdby",SessionParam.UserID),
                      new SqlParameter("@airwaybillno",model.airwayBillNo),
                    new SqlParameter("@airno",model.airno),
                   new SqlParameter("@modeoftransport",model.modeofTransport),
                    new SqlParameter("@vendorname",model.vendorname),
                    new SqlParameter("@Docketnumber",model.docketnumber)
                };
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertDeliveryOut", param);
            }
            catch (Exception ex)
            {
            }
            return result;
        }

        public int uploadPODDocumentRepo(DeliveryOutDocument obj)
        {
            int result = 0;
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@deliveryoutorder_Guid", obj.DeliveryOut_Guid),
                    new SqlParameter("@documenttype", obj.document_type),
                    new SqlParameter("@path", obj.path),
                    new SqlParameter("@filename", obj.filename),
                    new SqlParameter("@remarks", obj.remarks!=null?obj.remarks:""),
                    new SqlParameter("@userid", obj.CreatedBy),
                };
                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertPODOrderDocument", param);
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        public List<DeliveryOutDocument> GetDeliveryOutDocumentRepo(string id)
        {
            List<DeliveryOutDocument> docList = new List<DeliveryOutDocument>();

            try
            {
                SqlParameter sparam = new SqlParameter("@deliveryout_Guid", id);
                SqlParameter[] param = { sparam };
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_getDeliveryOutDocument", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    docList.Add(new DeliveryOutDocument
                    {
                        Document_Guid = (System.Guid)(dr["Document_Guid"]),
                        document_type = Convert.ToString(dr["document_type"]),
                        path = Convert.ToString(dr["path"]),
                        filename = Convert.ToString(dr["filename"]),
                        remarks = Convert.ToString(dr["remarks"]),
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return docList;
        }

        public List<DeliveryOutDocument> GetDeliveredDODocument(string id)
        {
            List<DeliveryOutDocument> docList = new List<DeliveryOutDocument>();

            try
            {
                SqlParameter sparam = new SqlParameter("@deliveryorder_Guid", id);
                SqlParameter[] param = { sparam };
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_getDeliveryOrderDocument", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    docList.Add(new DeliveryOutDocument
                    {
                        Document_Guid = (System.Guid)(dr["Document_Guid"]),
                        document_type = Convert.ToString(dr["document_type"]),
                        path = Convert.ToString(dr["path"]),
                        filename = Convert.ToString(dr["filename"]),
                        remarks = Convert.ToString(dr["remarks"]),
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return docList;
        }


        public List<ShipmentModel.Delivery.AuthorizationPerson> GetAuthorizelist()
        {
            List<ShipmentModel.Delivery.AuthorizationPerson> listcommodity = new List<ShipmentModel.Delivery.AuthorizationPerson>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityGroup");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.Delivery.AuthorizationPerson
                    {
                        authorizperson_Guid = (System.Guid)(dr["authorizperson_Guid"]),
                        personname = Convert.ToString(dr["personname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listcommodity;
        }
        #endregion
        public DataSet GetTableCount()
        {
            List<DeliveryIndex> list = new List<DeliveryIndex>();
            try
            {
                string User_BranchIDs = Convert.ToString(SessionParam.User_BranchIDs);
                SqlParameter[] param = {
                    new SqlParameter ("@branchids",User_BranchIDs)
                };
                //ds = _dbConn.GetStoreProcedureScalarResult("usp_GetToBeApprovedCount", param);
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetToBeApprovedCount");
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        public List<ShipmentModel.Delivery.Do_ViewModel> GetDo_orderCreationList_RO(string shipmentid_Guid)
        {
            string branchid = SessionParam.User_BranchIDs;

            List<ShipmentModel.Delivery.Do_ViewModel> listdo = new List<ShipmentModel.Delivery.Do_ViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter ("@shipmentid_Guid",new Guid(shipmentid_Guid))
                };
                //SqlParameter sp_mwab = new SqlParameter("@mawbno", mwabno);
                //sp_mwab.SqlDbType = SqlDbType.VarChar;
                //SqlParameter sp_branchid = new SqlParameter("@branchids", branchid);
                //sp_mwab.SqlDbType = SqlDbType.VarChar;
                //SqlParameter sp_statusid = new SqlParameter("@statusid", statusid);
                //sp_mwab.SqlDbType = SqlDbType.Int;
                //SqlParameter[] param = { sp_mwab, sp_branchid, sp_statusid };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetHirarchicalRO_INDOLIst", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.Do_ViewModel
                    {
                        DO_Guid = (System.Guid)(dr["DO_Guid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        deliveryorderqty = Convert.ToInt32(dr["deliveryorderqty"]),
                        deliveryorderweight = Convert.ToInt32(dr["deliveryorderweight"]),
                        deliverydate = Convert.ToDateTime(dr["deliverydate"]),
                        BalanceStock = Convert.ToInt32(dr["BalanceStock"]),
                        doreferenceno = Convert.ToString(dr["doreferenceno"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }
        public List<ShipmentModel.Delivery.Reasion_ViewModel.ResionList> GetResion_List()
        {
            List<ShipmentModel.Delivery.Reasion_ViewModel.ResionList> list = new List<ShipmentModel.Delivery.Reasion_ViewModel.ResionList>();
            try
            {
                //SqlParameter[] param = {
                //   new SqlParameter ("@reasonid",RelaseO_Resion)
                //};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetReasionlist");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ShipmentModel.Delivery.Reasion_ViewModel.ResionList
                    {
                        // parentid = Convert.ToInt32(dr["parentid"]),
                        reason = Convert.ToString(dr["reason"]),
                        reasonid = Convert.ToInt32(dr["reasonid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public string RORejected(string rO_id, int userid, string remarks, int rejectedreasonid)
        {
            int res = 0;
            try
            {
                SqlParameter rejectedby = new SqlParameter("@rejectedby", userid);
                SqlParameter remark = new SqlParameter("@remarks", remarks);
                SqlParameter reasonid = new SqlParameter("@rejectedreasonid", rejectedreasonid);
                SqlParameter Realseidparam = new SqlParameter("@releaseorder_Guid", new Guid(rO_id));
                Realseidparam.SqlDbType = SqlDbType.UniqueIdentifier;

                SqlParameter[] param = { remark, reasonid, rejectedby, Realseidparam };
                res = _dbConn.GetExecuteScalarForUDT("usp_RejectReleaseOrder", param);

            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }
        public List<ShipmentModel.Delivery.TblBarType> GetBagtype()
        {
            List<ShipmentModel.Delivery.TblBarType> list = new List<ShipmentModel.Delivery.TblBarType>();
            try
            {
                //SqlParameter[] param = {
                //   new SqlParameter ("@reasonid",RelaseO_Resion)
                //};
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[9];
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ShipmentModel.Delivery.TblBarType
                    {
                        // parentid = Convert.ToInt32(dr["parentid"]),
                        Guid = (System.Guid)(dr["Guid"]),
                        Name = Convert.ToString(dr["Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public List<ShipmentModel.Pakcingviewmodel> GetRO_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid,string outboundshipment_Guid)
        {


            List<ShipmentModel.Pakcingviewmodel> listdo = new List<ShipmentModel.Pakcingviewmodel>();
            try
            {
                if (!string.IsNullOrEmpty(bar_type_Guid))
                {
                    SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid_Guid),
                    new SqlParameter("@hawbid_Guid", hawbid_Guid),
                    new SqlParameter ("@bar_type_Guid",bar_type_Guid),
                    new SqlParameter ("@outboundshipment_Guid",outboundshipment_Guid)
                };
                    ds = _dbConn.GetStoreProcedureScalarResult("USP_RO_PackingGrid_Bagtype", param);
                    dt = ds.Tables[0];
                }
                else
                {
                    SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid_Guid),
                    new SqlParameter("@hawbid_Guid", hawbid_Guid)
                };
                    ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForRO", param);
                    dt = ds.Tables[0];
                }




                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new Pakcingviewmodel
                    {
                        packinglistid = (System.Guid)(dr["packingListid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        barno = Convert.ToString(dr["barno"]),
                        boxmark = Convert.ToString(dr["boxmark"]),
                        brand = Convert.ToString(dr["brand"]),
                        fineness = Convert.ToString(dr["fineness"]),
                        inbound_invoice_no = Convert.ToString(dr["inbound_invoice_no"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        bar_type_Guid = dr["bar_type_Guid"] != DBNull.Value ? (System.Guid)(dr["bar_type_Guid"]) : Guid.Empty,
                        Barname = Convert.ToString(dr["Barname"]),
                        MawbNo = Convert.ToString(dr["MawbNo"]),
                        CommodityName = Convert.ToString(dr["CommodityName"]),
                        shipment_invoice_id = dr["shipment_invoice_id"] != DBNull.Value ? (System.Guid)(dr["shipment_invoice_id"]) : Guid.Empty,
                        shipment_invoice_commodity_id = dr["shipment_invoice_commodity_id"] != DBNull.Value ? (System.Guid)(dr["shipment_invoice_commodity_id"]) : Guid.Empty,
                    });
                }
            }
            catch (Exception)
            {
                throw;
            }
            return listdo;
        }

        public List<ShipmentModel.VaultTransfer.PackingListViewModel> GetVT_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid, string outboundshipment_Guid)
        {


            List<ShipmentModel.VaultTransfer.PackingListViewModel> listdo = new List<ShipmentModel.VaultTransfer.PackingListViewModel>();
            try
            {
                if (!string.IsNullOrEmpty(bar_type_Guid))
                {
                    SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid_Guid),
                    new SqlParameter("@hawbid_Guid", hawbid_Guid),
                    new SqlParameter ("@bar_type_Guid",bar_type_Guid),
                    new SqlParameter ("@outboundshipment_Guid",outboundshipment_Guid)
                };
                    ds = _dbConn.GetStoreProcedureScalarResult("USP_VT_PackingGrid_Bagtype", param);
                    dt = ds.Tables[0];
                }
                else
                {
                    SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentid_Guid),
                    new SqlParameter("@hawbid_Guid", hawbid_Guid)
                };
                    ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForVTGrid", param);
                    dt = ds.Tables[0];
                }
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.VaultTransfer.PackingListViewModel
                    {
                        packinglistid = (System.Guid)(dr["packingListid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        barno = Convert.ToString(dr["barno"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        brand = Convert.ToString(dr["brand"]),
                        boxmark = Convert.ToString(dr["boxmark"]),
                        fineness = Convert.ToString(dr["fineness"]),
                        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        bar_type_Guid = dr["bar_type_Guid"] != DBNull.Value ? (System.Guid)(dr["bar_type_Guid"]) : Guid.Empty,
                        Barname = Convert.ToString(dr["Barname"]),
                        MawbNo = Convert.ToString(dr["MawbNo"]),
                        shipment_invoice_id = dr["shipment_invoice_id"] != DBNull.Value ? (System.Guid)(dr["shipment_invoice_id"]) : Guid.Empty,
                        shipment_invoice_commodity_id = dr["shipment_invoice_commodity_id"] != DBNull.Value ? (System.Guid)(dr["shipment_invoice_commodity_id"]) : Guid.Empty,
                        ibinvoiceno = Convert.ToString(dr["ibinvoiceno"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        CommodityName = Convert.ToString(dr["CommodityName"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }



        public List<ShipmentModel.InvoiceViewModel> GetInvoiceDetails(string shipmentid_Guid, string releaseid_Guid)
        {
            
            List<ShipmentModel.InvoiceViewModel> listdo = new List<ShipmentModel.InvoiceViewModel>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                    new SqlParameter ("@releaseId",releaseid_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetails", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.InvoiceViewModel
                    {
                        //shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                      //  shipmentid_Guid=(System.Guid)(dr["shipmentid"])

                        ////ShipperName = Convert.ToString(dr["ShipperName"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        InvoiceId = (System.Guid)(dr["shipmentInvoceid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvoceid"]),
                        //(System.Guid)(dr["shipmentInvoceid"]),

                        InvoiceNumber =Convert.ToString(dr["invoiceno"]),
                        InvoiceDate=Convert.ToString(dr["invoicedate"]),
                        AvailableQty=Convert.ToString(dr["shipment_available_qty"]),
                        AvailableWeight= Convert.ToString(dr["shipment_available_weight"]),
                        CommodityName= Convert.ToString(dr["Name"]),
                        shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvocecommodityid"]),
                        //(System.Guid)(dr["shipmentInvocecommodityid"]),
                        ROQty = Convert.ToInt32(dr["ROQTY"]),
                        ROWeight = Convert.ToDecimal(dr["ROWT"]),
                        Finness = Convert.ToString(dr["Finness"])
                    });
                }
                return listdo;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public List<ShipmentModel.Delivery.InvoiceViewModelForDO> GetInvoiceDetailsForDO(string shipmentid_Guid, string releaseid_Guid, string DO_Guid)
        {

            List<ShipmentModel.Delivery.InvoiceViewModelForDO> listdo = new List<ShipmentModel.Delivery.InvoiceViewModelForDO>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                    new SqlParameter ("@releaseId",releaseid_Guid),
                    new SqlParameter ("@DoGuid",DO_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetailsForDO", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.InvoiceViewModelForDO
                    {
                        //shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        //  shipmentid_Guid=(System.Guid)(dr["shipmentid"])

                        ////ShipperName = Convert.ToString(dr["ShipperName"]),
                        ro_guid = (System.Guid)(dr["ro_guid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        InvoiceId = (System.Guid)(dr["shipmentInvoceid"]),
                        IBInvoiceNumber = Convert.ToString(dr["IBInvoiceNumber"]),
                        InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                        InvoiceDate = Convert.ToString(dr["invoicedate"]),
                        AvailableQty = Convert.ToString(dr["shipment_available_qty"]),
                        AvailableWeight = Convert.ToString(dr["shipment_available_weight"]),
                        CommodityName = Convert.ToString(dr["Name"]),
                        shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"]),
                        ROQty = Convert.ToString(dr["ROQTY"]),
                        ROWeight = Convert.ToString(dr["ROWT"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        referenceno = Convert.ToString(dr["referenceno"]),
                        selectedQtyForDO = Convert.ToInt32(dr["selectedQtyForDO"]),
                        selectedWeightForDO = Convert.ToDecimal(dr["selectedWeightForDO"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }

        public List<ShipmentModel.Delivery.InvoiceViewModelForDO> GetInvoiceDetailsForDOCCShipment(string shipmentid_Guid, string DO_Guid)
        {

            List<ShipmentModel.Delivery.InvoiceViewModelForDO> listdo = new List<ShipmentModel.Delivery.InvoiceViewModelForDO>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                    new SqlParameter ("@DoGuid",DO_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetailsForDOCCShipment", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.InvoiceViewModelForDO
                    {
                        //shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        //  shipmentid_Guid=(System.Guid)(dr["shipmentid"])

                        ////ShipperName = Convert.ToString(dr["ShipperName"]),
                        ro_guid = dr["ro_guid"] != DBNull.Value ? (System.Guid)(dr["ro_guid"]) : Guid.Empty,
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        InvoiceId = (System.Guid)(dr["shipmentInvoceid"]),
                        IBInvoiceNumber = Convert.ToString(dr["IBInvoiceNumber"]),
                        InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                        InvoiceDate = Convert.ToString(dr["invoicedate"]),
                        vaultindate = Convert.ToString(dr["vaultindate"]),
                        AvailableQty = Convert.ToString(dr["shipment_available_qty"]),
                        AvailableWeight = Convert.ToString(dr["shipment_available_weight"]),
                        CommodityName = Convert.ToString(dr["Name"]),
                        shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"]),
                        ROQty = Convert.ToString(dr["shipmentQty"]),
                        ROWeight = Convert.ToString(dr["shipmentWT"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        referenceno = Convert.ToString(dr["referenceno"]),
                        selectedQtyForDO = Convert.ToInt32(dr["selectedQtyForDO"]),
                        selectedWeightForDO = Convert.ToDecimal(dr["selectedWeightForDO"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }
        public List<ShipmentModel.Delivery.Ro_Do_Childmaster> GetDochild(string branchid, string shipmentid_Guid, string DeliveryGuid)
        {
            string branch = SessionParam.User_BranchIDs;
            List<ShipmentModel.Delivery.Ro_Do_Childmaster> listdo = new List<ShipmentModel.Delivery.Ro_Do_Childmaster>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                       new SqlParameter ("@DO_Guid",DeliveryGuid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetRoDoChildmaster", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.Ro_Do_Childmaster
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        //ShipperName = Convert.ToString(dr["ShipperName"]),
                        ro_guid = (System.Guid)(dr["ro_guid"]),
                        // ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        // Commodity = Convert.ToString(dr["Commodity"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDouble(dr["NetWeight"]),
                        // branchname = Convert.ToString(dr["branchname"]),
                        hawbid_Guid = dr["hawbid_Guid"] != DBNull.Value ? (System.Guid)(dr["hawbid_Guid"]) : Guid.Empty,
                        DoQty = dr["RO_Selected_Qty"] != DBNull.Value ? Convert.ToInt32(dr["RO_Selected_Qty"]) : 0,
                        DOWt = dr["RO_Selected_Weight"] != DBNull.Value ? Convert.ToDouble(dr["RO_Selected_Weight"]) : 0,
                        ROdate = Convert.ToString(dr["ROdate"]),
                        referenceno = Convert.ToString(dr["referenceno"]),
                        releaseQty = dr["releaseqty"] != DBNull.Value ? Convert.ToInt32(dr["releaseqty"]) : 0,
                        releaseWeight = dr["releaseweight"] != DBNull.Value ? Convert.ToInt32(dr["releaseweight"]) : 0,


                        ChildFlag = dr["ChildFlag"] != DBNull.Value ? Convert.ToInt32(dr["ChildFlag"]) : 0,
                        CheckBoxValue = dr["CheckBoxValue"] != DBNull.Value ? Convert.ToBoolean(dr["CheckBoxValue"]) : false
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }
        public List<DeliveryReport> SearchDelivery_Order(string branchid, string shipper_customer_guid, string consignee_customer_guid, string deliveryparty_guid, string deliveryorderDate_From, string deliveryorderDate_To, string deliverydate_From, string deliverydate_To, string mawbno)
        {
            List<ShipmentModel.Delivery.DeliveryReport> listcommodity = new List<ShipmentModel.Delivery.DeliveryReport>();
            //int statusid = 0;
            //if (statusearch != "")
            //{
            //    statusid = Convert.ToInt32(statusearch);
            //}
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchid", branchid),
                    new SqlParameter("@shipper_customer_guid", shipper_customer_guid),
                    new SqlParameter("@consignee_customer_guid", consignee_customer_guid),
                    new SqlParameter("@deliveryparty_guid", deliveryparty_guid),
                    new SqlParameter("@deliveryorderDate_From", deliveryorderDate_From),
                    new SqlParameter("@deliveryorderDate_To", deliveryorderDate_To),
                    new SqlParameter("@deliverydate_From",  deliverydate_From),
                    new SqlParameter("@deliverydate_To", deliverydate_To),
                    new SqlParameter("@mawbno", mawbno)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_Get_DO_FOR_DC_Report", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.Delivery.DeliveryReport
                    {
                        deliveryorder_Guid = (System.Guid)(dr["deliveryorder_Guid"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        DeliveryPartyName = Convert.ToString(dr["DeliveryPartyName"]),
                        do_date = Convert.ToDateTime(dr["do_date"]),
                        do_number = Convert.ToString(dr["do_number"]),
                        deliverydate = Convert.ToDateTime(dr["deliverydate"]),
                        deliveryorderqty = Convert.ToInt16(dr["deliveryorderqty"]),
                        deliveryorderweight = Convert.ToDouble(dr["deliveryorderweight"]),
                        commodity = Convert.ToString(dr["commodity"]),
                        mawbdate = Convert.ToDateTime(dr["mawbdate"]),
                        DeliveryType = Convert.ToString(dr["DeliveryType"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listcommodity;
        }

        public List<BranchListReport> GetBranchList(string branchIds)
        {
            List<BranchListReport> listbranchIds = new List<BranchListReport>();
            try
            {
                    SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchIds)};
                    ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        listbranchIds.Add(new BranchListReport
                        {
                            BranchId = Convert.ToInt16(dr["branchid"]),
                            BranchName = Convert.ToString(dr["branchname"]),
                            //site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                        });
                    }
            }
            catch (Exception ex)
            {
            }
            return listbranchIds;
        }
        public string InsertTrackingStatus(DataTable dt, Guid deliveryorder_Guid, Guid deliveryout_Guid, int statusid)
        {
            string res = "-1";
            int username = Convert.ToInt32(SessionParam.UserID);
            try
            {
                SqlParameter trackingtable = new SqlParameter("@udt_TblDeliveryTrackingStatus", dt);
                trackingtable.SqlDbType = SqlDbType.Structured;
                trackingtable.TypeName = "[dbo].[udt_TblDeliveryTrackingStatus]";
                SqlParameter uname = new SqlParameter("@UserName", username);
                SqlParameter deliveryorder = new SqlParameter("@deliveryorder_Guid", deliveryorder_Guid);
                SqlParameter deliveryout = new SqlParameter("@deliveryout_Guid", deliveryout_Guid);
                SqlParameter Statusid = new SqlParameter("@statusid", statusid);
                SqlParameter[] param = { trackingtable, deliveryorder, deliveryout, uname, Statusid };
                res = _dbConn.GetExecuteScalarForTracking("usp_InsertDeliveryStatus_Tracking", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public List<ShipmentModel.Delivery.TblShipStatus> OutStatus(string deliveryorder, string deliveryout)
        {
            List<ShipmentModel.Delivery.TblShipStatus> ShipmentStatus = new List<ShipmentModel.Delivery.TblShipStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@deliveryorder_Guid", new Guid(deliveryorder));
                SqlParameter oup1 = new SqlParameter("@deliveryout_Guid", new Guid(deliveryout));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup, oup1 };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryStatus_Tracking", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.Delivery.TblShipStatus
                    {
                        DeliveryorderId = (System.Guid)(dr["deliveryorder_Guid"]),
                        DeliveryoutId = (System.Guid)(dr["deliveryout_Guid"]),
                        VaultDate = dr["DeliveryOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DeliveryOut"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        DeliveryDate = dr["Delivered"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Delivered"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public string RollBackTrackingStatus(Guid deliveryorder, Guid deliveryout, int statusid)
        {
            string res = "-1";
            int username = Convert.ToInt32(SessionParam.UserID);
            try
            {
                SqlParameter uname = new SqlParameter("@USERNAME", username);
                SqlParameter deliveryorder_Guid = new SqlParameter("@deliveryorder_Guid", deliveryorder);
                SqlParameter deliveryout_Guid = new SqlParameter("@deliveryout_Guid", deliveryout);
                SqlParameter Statusid = new SqlParameter("@Statusid", statusid);
                SqlParameter[] param = { deliveryorder_Guid, deliveryout_Guid, uname, Statusid };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackDeliveryTrackingStatus_Tracking", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string CancelPartialReleaseOrder(CancelReleaseOrderHeader obj, DataTable dt, ReleaseOrderDocument docs, DataTable invoiceList)
        {
            int res = -1;
            
            try
            {
                SqlParameter[] param = {
                                            new SqlParameter("@releaseorder_Guid", obj.releaseorder_Guid) ,
                                            new SqlParameter("@shipmentid_Guid", obj.shipmentid_Guid) ,
                                            new SqlParameter("@hawbid_Guid",obj.hawbid_Guid) ,
                                            new SqlParameter("@mawbno", obj.mawbno) ,
                                            new SqlParameter("@cancelqty",obj.cancelqty) ,
                                            new SqlParameter("@cancelweight",obj.cancelweight) ,
                                            new SqlParameter("@CreatedBy",obj.CreatedBy) ,
                                            new SqlParameter("@remark", obj.cancelremarks) ,
                                            new SqlParameter("@udt_TblReleaseOrderPackingList", dt),
                                            new SqlParameter("@document_type",docs.document_type) ,
                                            new SqlParameter("@path",docs.path ) ,
                                            new SqlParameter("@filename", docs.filename) ,
                                            new SqlParameter("@invoiceList", invoiceList)
                                           };
                res = _dbConn.GetExecuteScalarForUDT("usp_CancelPartialReleaseOrder", param);
            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }
        public DataSet GetPartialCancelRoData(string shipmentId, string hawbid, string releaseorder_Guid)
        {
            SqlParameter[] param = {
                new SqlParameter("@shipmentId", shipmentId),
                new SqlParameter("@hawbid", hawbid),
                new SqlParameter("@releaseorder_Guid", releaseorder_Guid)
            };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_PartialCancelRoData", param);
            return ds;
        }
        public DataSet PartialCancelRODoc(string document_type, string releaseorder_Guid)
        {
            SqlParameter[] param = {
                new SqlParameter("@document_type", document_type),
                new SqlParameter("@releaseorder_Guid", releaseorder_Guid)
            };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPartialCancelRODoc", param);
            return ds;
        }

        public string InsertReleaseOrderHeader(InsertReleaseOrderHeader obj)
        {
            throw new NotImplementedException();
        }
        public string RORollBack(Guid ro_id, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ROId = new SqlParameter("@RO_Id", ro_id);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ROId, uname, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackRO", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string CompleteRORollBack(Guid ro_id, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ROId = new SqlParameter("@RO_Id", ro_id);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ROId, uname, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_CompleteRollBackRO", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string DORollBack(Guid do_id, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ROId = new SqlParameter("@DO_Id", do_id);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ROId, uname, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackDO", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string CompleteDORollBack(Guid do_id, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ROId = new SqlParameter("@DO_Id", do_id);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ROId, uname, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_CompleteRollBackDO", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        //public List<ShipmentModel.Delivery.Do_ViewModel> GetDeliveryOrdersByRO(string ReleaseOrderGuid)
        //{
        //    Guid ReleaseOrderGuid1 = ReleaseOrderGuid != "" ? Guid.Parse(ReleaseOrderGuid) : Guid.Parse("00000000-0000-0000-0000-000000000000");
        //    List<ShipmentModel.Delivery.Do_ViewModel> listdo = new List<ShipmentModel.Delivery.Do_ViewModel>();
        //    try
        //    {
        //        SqlParameter[] param = {
        //            new SqlParameter("@ReleaseOrderGuid", ReleaseOrderGuid1)
        //        };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrdersByRO", param);
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listdo.Add(new ShipmentModel.Delivery.Do_ViewModel
        //            {
        //                DO_Guid = (System.Guid)(dr["DO_Guid"]),
        //                shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
        //                ShipperName = Convert.ToString(dr["ShipperName"]),
        //                ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
        //                CommodityType = Convert.ToString(dr["CommodityType"]),
        //                deliveryorderqty = Convert.ToInt32(dr["deliveryorderqty"]),
        //                deliveryorderweight = Convert.ToDouble(dr["deliveryorderweight"]),
        //                deliverydate = Convert.ToDateTime(dr["deliverydate"]),
        //                BalanceStock = dr["BalanceStock"] != DBNull.Value ? Convert.ToInt32(dr["BalanceStock"]) : 0,
        //                doreferenceno = Convert.ToString(dr["doreferenceno"]),
        //                statusname = Convert.ToString(dr["statusname"]),
        //                branchname = Convert.ToString(dr["branchname"]),
        //                hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
        //                mawbno = Convert.ToString(dr["mawbno"]),
        //                //  invoiceno = Convert.ToString(dr["invoiceno"]),
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //    return listdo;
        //}

        public DataSet GetDeliveryOrdersByRO(string releaseorder_Guid)
        {
            Guid ReleaseOrderGuid1 = releaseorder_Guid != "" ? Guid.Parse(releaseorder_Guid) : Guid.Parse("00000000-0000-0000-0000-000000000000");
            SqlParameter[] param = {
                new SqlParameter("@ReleaseOrderGuid", ReleaseOrderGuid1)
            };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrdersByRO", param);
            return ds;
        }
       
        public List<ShipmentModel.Delivery.InterCity_ViewModel> GetInterCityDataList()
        {
            List<ShipmentModel.Delivery.InterCity_ViewModel> listcity = new List<ShipmentModel.Delivery.InterCity_ViewModel>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCity");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcity.Add(new ShipmentModel.Delivery.InterCity_ViewModel
                    {
                        CityId = (System.Guid)dr["cityid"],
                        CityName = Convert.ToString(dr["cityname"]),
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listcity;
        }
        
        public DataSet GetROPackingListDetailsInDO(string shipmentid_Guid, string ro_Guid)
        {
            Guid? ReleaseOrderGuid = ro_Guid != "" ? Guid.Parse(ro_Guid) : (Guid?)null;
            Guid ShipmentId = shipmentid_Guid != "" ? Guid.Parse(shipmentid_Guid) : Guid.Parse("00000000-0000-0000-0000-000000000000");

            SqlParameter[] param = {
                new SqlParameter("@releaseorderid_guid", ReleaseOrderGuid),
                new SqlParameter("@shipmentid_guid", ShipmentId)
            };
            var ds = _dbConn.GetStoreProcedureScalarResult("uspGetROPackingListOnDOCreationScreen", param);
            return ds;
        }

        // Richemont Do added by priyanka
        public List<DoCreation_Viewmodel> GetDo_orderCreationListRichemont(string branchid, string delivery_Id, string Billtocustomer, string branch, string fromdate, string todate)
        {
            List<ShipmentModel.Delivery.DoCreation_Viewmodel> listdo = new List<ShipmentModel.Delivery.DoCreation_Viewmodel>();
            if (string.IsNullOrEmpty(branch) || branch == "0")
            {
                branch = branchid;
            }
            if (Billtocustomer == "null" || Billtocustomer == "")
            {
                Billtocustomer = "00000000-0000-0000-0000-000000000000";
            }
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branch),
                    new SqlParameter("@billtocustomer",new Guid(Billtocustomer)),
                    new SqlParameter("@deliveryorder_Guid",new Guid (delivery_Id) ),
                    new SqlParameter("@fromdate",
    DateTime.ParseExact(fromdate, "dd-MM-yyyy", CultureInfo.InvariantCulture)
            .ToString("MM/dd/yyyy")),

new SqlParameter("@todate",
    DateTime.ParseExact(todate, "dd-MM-yyyy", CultureInfo.InvariantCulture)
            .ToString("MM/dd/yyyy")),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForDeliveryOrder_Richemont", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.DoCreation_Viewmodel
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDouble(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        hawbid_Guid = dr["hawbid_Guid"] != DBNull.Value ? (System.Guid)(dr["hawbid_Guid"]) : Guid.Empty,
                        ShipmentControllerCode = Convert.ToString(dr["ShipmentControllerCode"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        ShipmentControl = Convert.ToString(dr["ShipmentController"]),
                        netweighttype = Convert.ToString(dr["netweighttype"]),
                        OBInvoiceNo = Convert.ToString(dr["OBInvoiceNo"]),
                        ConsigneeCode = Convert.ToString(dr["Consignee_Customer_Code"]),
                        commoditygroup_Guid = Convert.ToString(dr["commoditygroup_Guid"]),
                        invoicedate = dr["invoicedate"] == DBNull.Value ? "" : Convert.ToDateTime(dr["invoicedate"]).ToString("dd-MM-yyyy"),
                        vaultindate = dr["vaultindate"] == DBNull.Value ? "" : Convert.ToDateTime(dr["vaultindate"]).ToString("dd-MM-yyyy")
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }

        public List<ShipmentModel.Delivery.Do_ViewModel> Get_SearchDeliveryOrderListRichemont(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate)
        {
            int statusdid = statusearch != "" ? Convert.ToInt32(statusearch) : 0;
            List<ShipmentModel.Delivery.Do_ViewModel> listdo = new List<ShipmentModel.Delivery.Do_ViewModel>();
            if (Branch == "" || Branch == null)
            {
                Branch = SessionParam.User_BranchIDs;
            }
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@mawbno", mawbno),
                    new SqlParameter("@branchids", Branch),
                    new SqlParameter ("@statusid",statusdid),
                    new SqlParameter ("@Shipperid","00000000-0000-0000-0000-000000000000"),
                    new SqlParameter ("@Consigneeid","00000000-0000-0000-0000-000000000000"),
                    new SqlParameter ("@deliveryfromdate",DeliveredFromDate),
                    new SqlParameter ("@deliverytodate",DeliveredTodate)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrder_Richemont", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.Delivery.Do_ViewModel
                    {
                        DO_Guid = (System.Guid)(dr["DO_Guid"]),
                        Dorefno = Convert.ToString(dr["Dorefno"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        deliveryorderqty = Convert.ToInt32(dr["deliveryorderqty"]),
                        deliveryorderweight = Convert.ToDouble(dr["deliveryorderweight"]),
                        deliverydate = dr["deliverydate"] != DBNull.Value
                            ? DateTime.ParseExact(
                                dr["deliverydate"].ToString(),
                                "dd-MM-yyyy",
                                CultureInfo.InvariantCulture)
                            : (DateTime?)null,

                        BalanceStock = dr["BalanceStock"] != DBNull.Value ? Convert.ToInt32(dr["BalanceStock"]) : 0,
                        //doreferenceno = Convert.ToString(dr["doreferenceno"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        Combine_Tracking_No = Convert.ToString(dr["Combine_Tracking_No"]),
                        mawbno = Convert.ToString(dr["invoiceno"]),
                        parent_shipment_Guid = Convert.ToString(dr["parent_shipment_Guid"]),
                        DeliveryOrderGuid = Convert.ToString(dr["DeliveryOrderGuid"]),
                        DeliveryType = Convert.ToString(dr["DeliveryType"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listdo;
        }
        public Dictionary<string, string> InsertDeliveryRichemont(DeliveryOrderRichemont objdo, DataTable dorolist)
        {
            var result = new Dictionary<string, string>();

            try
            {
                var tvp = new SqlParameter("@udt_TblDeliveryOrder_Richemont", dorolist);
                tvp.SqlDbType = SqlDbType.Structured;
                tvp.TypeName = "dbo.udt_TblDeliveryOrder_Richemont";

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;

                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;

                Guid Delivery_Guid_Edit;

                if (objdo.DeliveryGuid != Guid.Empty)
                {
                    Delivery_Guid_Edit = objdo.DeliveryGuid;
                }
                else
                {
                    Delivery_Guid_Edit = Guid.Empty;
                }

                SqlParameter deliveryGuidParam = new SqlParameter("@deliveryorder_guid", SqlDbType.UniqueIdentifier);
                deliveryGuidParam.Direction = ParameterDirection.InputOutput;
                deliveryGuidParam.Value = Delivery_Guid_Edit;

                SqlParameter[] para = {

            deliveryGuidParam,

            new SqlParameter("@deliveryto_Guid", objdo.deliveryto_Guid),
            new SqlParameter("@deliverydate", objdo.deliveryDate),
            new SqlParameter("@deliverytype_Guid", objdo.deliverytype_Guid),
            new SqlParameter("@authorizedperson_Guid", "00000000-0000-0000-0000-000000000000"),
            new SqlParameter("@deliveryorderqty", objdo.deliveryOrderQty),
            new SqlParameter("@deliveryorderweight", objdo.deliveryorderweight),
            new SqlParameter("@isInterCityDelivery", objdo.isInterCityDelivery),
            new SqlParameter("@InterCityDelivery_CityID", objdo.interCity),
            new SqlParameter("@invoicevalue_intercity", objdo.doInvoiceValue),
            new SqlParameter("@statusid", objdo.statusid),
            new SqlParameter("@remarks", objdo.remarks),
            new SqlParameter("@isExportShipment", objdo.ExportShipment),
             new SqlParameter("@billtocustomerid", objdo.billtocustomerid),
            new SqlParameter("@branchid", objdo.branchid),
            new SqlParameter("@CreatedBy", SessionParam.UserID),

            tvp,
            retStatus,
            retMessage
        };

                _dbConn.GetExecuteScalarForDeliveryId_Return(
                    "usp_InsertDeliveryOrder_Richemont", para);

                result.Add("Status", retStatus.Value.ToString());
                result.Add("Message", retMessage.Value.ToString());
                result.Add("DeliveryGuid", deliveryGuidParam.Value.ToString());

                return result;
            }
            catch (Exception ex)
            {
                result.Add("Status", "Failed");
                result.Add("Message", ex.Message);
                result.Add("DeliveryGuid", "");

                return result;
            }
        }

        public DataSet GetDelivery_Richemont(string DO_Guid)
        {
            SqlParameter sparam = new SqlParameter("@deliveryorder_Guid", DO_Guid);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOrderEDIT_Richemont", param);
            return ds;
        }
        public string InsertTrackingStatusRichemont(DeliveryTrackingModel model)
        {
            int res = -1;

            try
            {
                SqlParameter[] param = {
            new SqlParameter("@parent_shipmentid_guid", model.ParentShipmentId),
            new SqlParameter("@deliveryorder_Guid", model.DeliveryOrder_Guid),

            new SqlParameter("@Deliveryout_status_datetime", (object)model.Deliveryoutdate ?? DBNull.Value),
            new SqlParameter("@intrsnasit_status_datetime", (object)model.Intransitdate ?? DBNull.Value),
            new SqlParameter("@Delivered_status_datetime", (object)model.Delivereddate ?? DBNull.Value),

            new SqlParameter("@Routeno", model.Routeno == Guid.Empty ? (object)DBNull.Value : model.Routeno),

            new SqlParameter("@ModeofTransport", (object)model.ModeofTransport ?? DBNull.Value),
            new SqlParameter("@VehicleNo", (object)model.VehicleNo ?? DBNull.Value),
            new SqlParameter("@AirLineName", (object)model.AirLineName ?? DBNull.Value),
            new SqlParameter("@AWBNumber", (object)model.AWBNumber ?? DBNull.Value),
            new SqlParameter("@Vendorname", (object)model.Vendorname ?? DBNull.Value),
            new SqlParameter("@docketno", (object)model.DocketNo ?? DBNull.Value),
            new SqlParameter("@BankRefNo", 0),
             new SqlParameter("@BrinksHired", (object)model.BrinksHired ?? DBNull.Value),
            new SqlParameter("@ReturnShipment", (object)model.ReturnShipment ?? DBNull.Value),
            new SqlParameter("@reasonremarks", (object)model.ReasonRemarks ?? DBNull.Value),
            new SqlParameter("@Remarks", (object)model.Remarks ?? DBNull.Value),

            new SqlParameter("@ReturnType", model.ReturnType),
            new SqlParameter("@Statusid", model.Statusid),
            new SqlParameter("@AddedBy", model.AddedBy)
        };

                res = _dbConn.GetExecuteScalarForUDT("usp_InsertDeliveryStatusTracking_Richemont", param);

            }
            catch (Exception ex)
            {
                // log error if needed
            }

            return res > 0 ? "Success" : "Failed";
        }

        public List<ShipmentModel.Delivery.TblShipStatus> OutStatusRichemont(string deliveryorder)
        {
            List<ShipmentModel.Delivery.TblShipStatus> ShipmentStatus = new List<ShipmentModel.Delivery.TblShipStatus>();

            try
            {
                SqlParameter oup = new SqlParameter("@deliveryorder_Guid", new Guid(deliveryorder));
                SqlParameter[] param = { oup };

                DataSet ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryStatusTracking_RIchemont", param);
                DataTable dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.Delivery.TblShipStatus
                    {
                        DeliveryorderId = dr["deliveryorder_Guid"] == DBNull.Value ? Guid.Empty : (Guid)dr["deliveryorder_Guid"],

                        VaultDate = dr["DeliveryOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DeliveryOut"]),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"]),
                        DeliveryDate = dr["Delivered"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Delivered"]),

                        VehicleNo = dr["VehicleNo"] == DBNull.Value ? "" : dr["VehicleNo"].ToString(),
                        ModeofTransport = dr["modeoftransport"] == DBNull.Value ? "" : dr["modeoftransport"].ToString(),
                        AirLineName = dr["Airlinename"] == DBNull.Value ? "" : dr["Airlinename"].ToString(),
                        DocketNo = dr["DocketNo"] == DBNull.Value ? "" : dr["DocketNo"].ToString(),
                        BankRefNo = dr["BankRefNo"] == DBNull.Value ? "" : dr["BankRefNo"].ToString(),
                        AWBNumber = dr["AWBnumber"] == DBNull.Value ? "" : dr["AWBnumber"].ToString(),
                        VendorName = dr["VendorName"] == DBNull.Value ? "" : dr["VendorName"].ToString(),
                        ReturnRemarks = dr["ReturnRemarks"] == DBNull.Value ? "" : dr["ReturnRemarks"].ToString(),
                        ReturnShipment = dr["ReturnShipment"] == DBNull.Value ? "" : dr["ReturnShipment"].ToString(),
                        ReturnType = dr["ReturnType"] == DBNull.Value ? "" : dr["ReturnType"].ToString(),
                        BrinksHired = dr["BrinksHired"] == DBNull.Value ? "" : dr["BrinksHired"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return ShipmentStatus;
        }

        public List<DeliveryOutDocument> GetDeliveryDocumentRich(string id)
        {
            List<DeliveryOutDocument> docList = new List<DeliveryOutDocument>();

            try
            {
                SqlParameter sparam = new SqlParameter("@deliveryorder_Guid", id);
                SqlParameter[] param = { sparam };
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_getDeliveryOutDocument_Richemont", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    docList.Add(new DeliveryOutDocument
                    {
                        Document_Guid = (System.Guid)(dr["Document_Guid"]),
                        document_type = Convert.ToString(dr["document_type"]),
                        path = Convert.ToString(dr["path"]),
                        filename = Convert.ToString(dr["filename"]),
                        remarks = Convert.ToString(dr["remarks"]),
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return docList;
        }

        public List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> GetBillToCustomerCodeList()
        {
            List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> listCustomer = new List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBillingCustome_Richemont");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomer.Add(new ShipmentModel.ShipDetailModel.TblCustomerGroupMaster
                    {
                        guid = (System.Guid)(dr["GUID"]),
                        Customer_Group_Code = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCustomer;
        }
        public string RollBackTrackingRichemont(Guid deliveryorder, int statusid)
        {
            string res = "-1";
            int username = Convert.ToInt32(SessionParam.UserID);
            try
            {
                SqlParameter uname = new SqlParameter("@USERNAME", username);
                SqlParameter deliveryorder_Guid = new SqlParameter("@deliveryorder_Guid", deliveryorder);
                SqlParameter Statusid = new SqlParameter("@Statusid", statusid);
                SqlParameter[] param = { deliveryorder_Guid, uname, Statusid };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackDeliveryTrackingStatus_Richemont", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }

        public List<ShipmentModel.Delivery.AuthorizationPerson> GetAuthorization_Richemont()
        {
            List<ShipmentModel.Delivery.AuthorizationPerson> listtype = new List<ShipmentModel.Delivery.AuthorizationPerson>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAuthorizPerson_Richemont");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listtype.Add(new ShipmentModel.Delivery.AuthorizationPerson
                    {
                        authorizperson_Guid = (System.Guid)(dr["authorizperson_Guid"]),
                        personname = Convert.ToString(dr["personname"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listtype;
        }
    }
}