using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;
using Microsoft.Reporting.WebForms;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using WMS.Models;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using ShipmentModel.ShipDetailModel;
using System.Data.OleDb;
using System.Reflection;
using ShipmentModel.Delivery;
using WMS.CustomAuthentication;
using Newtonsoft.Json.Converters;
using log4net;
using System.Net.Mail;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Configuration;
using Newtonsoft.Json.Linq;
using System.Runtime.Remoting.Messaging;
using System.Globalization;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class ShipmentController : Controller
    {
        private static log4net.ILog Log = LogManager.GetLogger("Shipment");

        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();


        // GET: Shipment
        public ActionResult Index(string id)
        {
            ViewBag.response = id;
            ShipmentModel.ShipDetailModel.ShipmentViewmodel md = new ShipmentModel.ShipDetailModel.ShipmentViewmodel();
            Dynamicdropdown obj = new Dynamicdropdown();


            obj.Tblshipmentcontrollers = obj.Tblshipmentcontrollerss.ToList();
            obj.Tblcarriers = obj.Tblcarrierss.ToList();
            obj.Tblshipmentypes = obj.Tblshipmentypess.ToList();
            obj.ModeTransfers = obj.ModeTransferss.ToList();

            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            ViewBag.Transport = _shipmentmodel.TransportType();
            ViewBag.commodity = _shipmentmodel.GetCommodityGroup();
            ViewBag.NetWeightType = _shipmentmodel.GetUnitList();
            ViewBag.RealeseType = _shipmentmodel.GetRealeseOrderType();
            ViewBag.BarType = _shipmentmodel.GetBarList();
            ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            ViewBag.Currency = _shipmentmodel.GetCurrencyList();
            ViewBag.Finness = _shipmentmodel.GetFinnessList();
            if (id == "" || id == null)
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse("00000000-0000-0000-0000-000000000000"));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
            }
            else
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse(id));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
            }

            GetNEWCascadCommodityGroup(null);
            return View(obj);
        }
        public ActionResult ViewRemarks(string id)
        {
            ViewBag.ShipRemark_Guid = id;
            return View();
        }

        [HttpPost]
        public JsonResult GetShip_Remarks(string Shipment_Guid, [DataSourceRequest] DataSourceRequest request)
        {
            Guid Shipmentid = new Guid(Shipment_Guid);
            List<string> list = new List<string>();
            var res = _shipmentmodel.GetShip_Remarks(Shipmentid);
            return Json(res.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [NoDirectAccessAttribute]
        public ActionResult ShipmentCreation()
        {
            TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Open;
            var res = GetTableCount();
            if (res != null)
            {
                ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
                ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
                ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
                ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
                ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
                ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            }
            var lst = _shipmentmodel.getServiceType();
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }

        //[NoDirectAccessAttribute]
        //public ActionResult TabShipmentCreation()
        //{
        //    TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Requested;
        //    var res = GetTableCount();
        //    ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
        //    ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
        //    ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
        //    var lst = _shipmentmodel.getServiceType();
        //    ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //    return View("ShipmentCreation");
        //}
        public ActionResult Status_DeliveryInRequest()
        {
            return View();
        }
        public ActionResult DeliveryInRequest()
        {

            return View();
        }

        public ActionResult DeliveryIn()
        {

            return View();
        }
        public ActionResult DeliveryInOpenDetail()
        {

            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return PartialView("DeliveryInOpenDetail");
        }


        #region Delivary Out Reserve
        public ActionResult DelivaryOutResrveView()
        {
            return View("DelivaryOutResrveView");
        }

        public ActionResult DelReserv()
        {

            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }


        #endregion

        #region Delivary Out
        public ActionResult DelivaryOutView()
        {
            return View("DelivaryOutView");
        }

        public ActionResult DeliveryOrderView()
        {
            return View();
        }
        public ActionResult DelOutAllDetails()
        {
            return View();
        }


        public ActionResult DeliveryOutWindow()
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.SizeToReportContent = true;
            reportViewer.ShowPrintButton = true;
            reportViewer.ZoomMode = ZoomMode.PageWidth;
            reportViewer.Width = Unit.Percentage(99);
            reportViewer.Height = Unit.Pixel(1000);
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            SqlConnection conx = new SqlConnection(connectionString);
            SqlDataAdapter adp = new SqlDataAdapter("SELECT * FROM TblCommodity", conx);

            adp.Fill(ds);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\DeliveryChallan\deliveryChallan.rdl";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables[0]));


            ViewBag.ReportViewer = reportViewer;
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        #endregion

        public ActionResult Delivered()
        {
            return View();
        }

        public ActionResult DeliveredOpenDetail()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }

        public ActionResult DocumentUpload()
        {
            return View();
        }

        private IEnumerable<ShipmentCreationListModel> GetShipment()
        {
            var result = _shipmentmodel.getshipmentDetails();
            //var data = new List<ShipmentCreationListModel>
            //{
            //    //new ShipmentViewModel{ShipmentID ="100120182201",ShipperName ="HDFC",ConsigneeName="Foresight",
            //    //MAWB ="6787545",HAWB ="1005",ScheduleDate ="23-Jan-2018",Qty="10",Weight="1000Kg",Commodity="Silver Bar",Status="Open",
            //    //ExecutionDate ="05-Feb-2018",GrossWt ="100kg",NetWt="50Kg",DestinationSideCode="3410",OrigineSideCode="4410",
            //    //    ServiceType ="Door to Door-Brinks",TrackingNo="TR00001235",
            //    //    DeliveryType ="Door to Door",VehicleNo="MH-05-AT-5685",DeliveryStatus="DeliveryOut"},
            //    //new ShipmentViewModel{ShipmentID ="1001201822012",ShipperName ="HDFC",ConsigneeName="Sequal Logistics",
            //    //MAWB ="123456",HAWB ="1005",ScheduleDate ="24-Jan-2018",Qty="10",Weight="1000Kg",Commodity="Gold Bar",Status="In-transit",
            //    //  ExecutionDate ="05-Feb-2018",GrossWt ="100kg",NetWt="50Kg",
            //    //    DestinationSideCode ="3440",OrigineSideCode="4465",TrackingNo="TR00001236",
            //    //    ServiceType ="Airport Delivery",DeliveryType ="Window",VehicleNo="MH-01-FG-8974",DeliveryStatus="Intransit"},
            //};

            return result.ToList().Where(c => c.statusid == ShipmentModel.Enum.ShipmentStatus.Open);
        }

        public ActionResult Shiptrack_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetShipment().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        private IEnumerable<DeliveryOutSearch> GetDeliveryouShipment()
        {
            var data = new List<DeliveryOutSearch>
            {
                new DeliveryOutSearch{ShipmentID ="100120182201",ShipperName ="HDFC",ConsigneeName="Foresight",
                MAWB ="6787545",HAWB ="1005",ScheduleDate ="23-Jan-2018",Qty="10",Weight="1000Kg",Commodity="Silver Bar",Status="Open",
                ExecutionDate ="05-Feb-2018",GrossWt ="100kg",NetWt="50Kg",DestinationSideCode="3410",OrigineSideCode="4410",ServiceType ="Door to Door-Brinks",DeliveryType ="Door to Door",VehicleNo="MH-05-AT-5685",DeliveryStatus="DeliveryOut"},
                new DeliveryOutSearch{ShipmentID ="1001201822012",ShipperName ="HDFC",ConsigneeName="Sequal Logistics",
                MAWB ="123456",HAWB ="1005",ScheduleDate ="24-Jan-2018",Qty="10",Weight="1000Kg",Commodity="Gold Bar",Status="In-transit",
                  ExecutionDate ="05-Feb-2018",GrossWt ="100kg",NetWt="50Kg",DestinationSideCode="3440",OrigineSideCode="4465",ServiceType="Airport Delivery",DeliveryType ="Window",VehicleNo="MH-01-FG-8974",DeliveryStatus="Intransit"},
            };

            return data;
        }

        public ActionResult GetDeliveryouShipment_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetDeliveryouShipment().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult FCommodityData_Create([DataSourceRequest] DataSourceRequest request,
          [Bind(Prefix = "models")]IEnumerable<ShipmentModel.Shipment> products)
        {
            var results = new List<ShipmentModel.Shipment>();
            if (products != null && ModelState.IsValid)
            {
                foreach (var product in products)
                {
                    results.Add(product);
                }
            }

            //return Json(results.ToDataSourceResult(request, ModelState));
            var jsonResult = Json(results, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ForeignKeyColumn_Update([DataSourceRequest] DataSourceRequest request,
          [Bind(Prefix = "models")]IEnumerable<ShipmentModel.Shipment> products)
        {
            if (products != null && ModelState.IsValid)
            {
                foreach (var product in products)
                {
                    var entity = new ShipmentModel.Shipment();
                }
            }

            //return Json(products.ToDataSourceResult(request, ModelState));
            var jsonResult = Json(products, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ForeignKeyColumn_Destroy([DataSourceRequest] DataSourceRequest request,
           [Bind(Prefix = "models")]IEnumerable<ShipmentModel.Shipment> products)
        {
            foreach (var product in products)
            {

            }

            //return Json(products.ToDataSourceResult(request, ModelState));
            var jsonResult = Json(products, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult DeleiveryOutReserv_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetDeleiveryOutReserv().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        private IEnumerable<VaultOutModel> GetDeleiveryOutReserv()
        {
            var data = new List<VaultOutModel>
            {
                new VaultOutModel{ShipmentID ="1000120182201",Status="Requested",ShipperName ="HCL",Date_From_Valut="22-Jan-2018",
                Mawb ="MHDD100",Shipmentstatus="Requested",ScheduleDate ="22-Jan-2018",AviliableQty="2",AviliableWt="70Kg",
                Requester ="HCL",Carrier="IBM",DeleiveryTo="ForeSight",HAWB ="1568S",Contact ="TCS",
                    Date_To_Valut ="22-Jan-2018",Customer ="HCL",DelieveryType="Window To Window",Qty="10",NetWeight="100kg",NoOfPiceses="10",Weight="100Kg",
                    Branch ="VileParle Mumbai"
                },

                   };
            return data;
        }


        public ActionResult ROSearch_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(RoSearch().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public IEnumerable<ShipmentModel.Shipment> RoSearch()
        {
            var data = new List<ShipmentModel.Shipment>
            {
                new ShipmentModel.Shipment{Shipper="SCB",MAWBNo="123456",ConsigneName="HDFC",ROOrderNo="RO0001",
                    CommodityName ="Gold Bar",ReleaseDate="01-Jan-2018",Qty="10",Weight="100Kg",
                    Status ="Requested" },
                     new ShipmentModel.Shipment{Shipper="SCB",MAWBNo="123456",ConsigneName="HDFC",ROOrderNo="RO0002",
                    CommodityName ="Silver Bar",ReleaseDate="02-Jan-2018",Qty="20",Weight="500Kg",
                    Status ="Requested" },

            };

            return data;
        }

        public ActionResult DoSearch_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(DoSearch().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        private IEnumerable<VaultOutModel> DoSearch()
        {
            var data = new List<VaultOutModel>
            {
                new VaultOutModel{ShipperName="SCB",Consignee="HDFC",Mawb="123456",DeleiveryTo="Forsight",
                DOREFNo="DO0001",DeliveryDate ="01-Jan-2018",Qty="10",Weight="100Kg",Commodity="Gold Bar",Status="Requested"
                },
                 new VaultOutModel{ShipperName="SCB",Consignee="HDFC",Mawb="11199",DeleiveryTo="Forsight",
                DOREFNo="DO0002",DeliveryDate ="02-Jan-2018",Qty="10",Weight="500Kg",Commodity="Gold Bar",Status="Approved"
                },
            };
            return data;
        }

        public ActionResult GetShipperList_Read()
        {
            return Json(GetShipperList(), JsonRequestBehavior.AllowGet);

        }
        public IEnumerable<ShipperViewModel> GetShipperList()
        {
            var list = new List<ShipperViewModel>
            {
            //       new ShipperViewModel()
            //{
            //    CountryName = " ",
            //    ShipperID = 0,
            //    ShipperName = "Select"
            //},
                  new ShipperViewModel()
            {
                CountryName = "India",
                ShipperID = 1,
                ShipperName = "HDFC Mumbai",
                Address ="Maharashtra",
                TelePhone="",
                CustomerMail ="abc@gmail.com"
            },
            new ShipperViewModel()
            {
                CountryName = "India",
                ShipperID = 2,
                ShipperName = "ICICI Mumbai",
                Address ="Maharashtra",
                TelePhone="",
                CustomerMail ="abc@gmail.com"
            },
            new ShipperViewModel()
            {
                CountryName = "USA",
                ShipperID = 3,
                ShipperName = "SCB NewYork",
                Address ="USA",
                    TelePhone="",
                CustomerMail ="abc@gmail.com"
            },
            new ShipperViewModel()
            {
                CountryName = "USA",
                ShipperID = 5,
                ShipperName = "CITI BANK",
                Address ="Maharashtra"
            },
            new ShipperViewModel()
            {
                CountryName = "UK",
                ShipperID = 6,
                ShipperName = "HSBC",
                Address ="UK London",
                    TelePhone="",
                CustomerMail ="abc@gmail.com"
            },
            new ShipperViewModel()
            {
                CountryName = "FRANCE",
                ShipperID = 7,
                ShipperName = "HSBC",
                 Address ="France Paris",
                     TelePhone="",
                CustomerMail ="abc@gmail.com"
            },
        };
            return list;
        }

        public ActionResult GetShipperList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetShipperList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public ActionResult Test1()
        {
            return View();
        }

        public ActionResult GetCustomer(string CustomerName, string Customer_Group_Guid, string CustomerCity, string Is_FTWZ)
        {
            List<Customer_ViewModel> res = new List<Customer_ViewModel>();
            if (string.IsNullOrEmpty(Customer_Group_Guid))
            {
                Customer_Group_Guid = "00000000-0000-0000-0000-000000000000";
            }
            res = _shipmentmodel.GetCustomerList(CustomerName, Guid.Parse(Customer_Group_Guid), CustomerCity);
            //for (int i = 0; i < data.Tables.Count; i++)
            //{
            //    res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            //}
            if (Is_FTWZ == "true")
            {
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            else
            {
                //return Json(res.Where(x => x.MasterCountryName == "INDIA"), JsonRequestBehavior.AllowGet);
                return Json(res, JsonRequestBehavior.AllowGet);
            }
        }

        public IEnumerable<Customer_ViewModel> GetCousterMerList()
        {
            string Guid = "";
            var list = _shipmentmodel.GetCustomerList(Guid);
            return list;
        }
        public ActionResult GetCousterMerList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetCousterMerList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }


        public ActionResult GetConsigneeList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            //return Json(GetCousterMerList().Where(x => x.MasterCountryName == "INDIA").ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            return Json(GetCousterMerList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetConsigneeListDropDown([DataSourceRequest] DataSourceRequest request)
        {
            //return Json(GetCousterMerList().Where(x => x.MasterCountryName == "INDIA"), JsonRequestBehavior.AllowGet);
            return Json(GetCousterMerList(), JsonRequestBehavior.AllowGet);

        }
        public IEnumerable<OrigineSite_Viewmodel> GetOrigineSiteList()
        {

            var list = _shipmentmodel.GetOrigineSiteList();
            return list;
        }
        public ActionResult GetOrigineSiteList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetOrigineSiteList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetPortClearanceList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            //return Json(GetOrigineSiteList().Where(x => x.MasterCountryName == "INDIA").ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            return Json(GetOrigineSiteList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public IEnumerable<DischargePortViewmodel> GetPortDischargeList()
        {
            var list = _shipmentmodel.GetPortDischargeList();
            return list;
        }
        public ActionResult GetPortDischargeList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetPortDischargeList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCustomerList(string CustomerName, string CountryGuid, string Customer_Group_Guid)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(CountryGuid))
            {
                CountryGuid = "00000000-0000-0000-0000-000000000000";
            }
            if (string.IsNullOrEmpty(Customer_Group_Guid))
            {
                Customer_Group_Guid = "00000000-0000-0000-0000-000000000000";
            }
            var data = _shipmentmodel.GetCustomerList(CustomerName, Guid.Parse(CountryGuid), Guid.Parse(Customer_Group_Guid));
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult GetCustomerListDOM(string CustomerName, string CountryGuid, string Customer_Group_Guid)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(CountryGuid))
            {
                CountryGuid = "00000000-0000-0000-0000-000000000000";
            }
            if (string.IsNullOrEmpty(Customer_Group_Guid))
            {
                Customer_Group_Guid = "00000000-0000-0000-0000-000000000000";
            }
            var data = _shipmentmodel.GetCustomerListDOM(CustomerName, Guid.Parse(CountryGuid), Guid.Parse(Customer_Group_Guid));
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
       
        public ActionResult GetCustomerEditList(string ConsigneeGuid)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(ConsigneeGuid))
            {
                ConsigneeGuid = "00000000-0000-0000-0000-000000000000";
            }
            var data = _shipmentmodel.GetCustomerEidtList(Guid.Parse(ConsigneeGuid));
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult _ReleaseShipment()
        {
            var lst = _shipmentmodel.getServiceType();
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            var commoditylst = _shipmentmodel.getCommodityType();
            ViewBag.commodityType = _shipmentmodel.getCommodityType();
            var carrierlst = _shipmentmodel.getCarriear();
            ViewBag.consigne = _shipmentmodel.getCarriear();
            var Transport = _shipmentmodel.TransportType();
            ViewBag.Transport = _shipmentmodel.TransportType();

            return View();
        }

        public IEnumerable<ShipmentModel.Shipment> GetReleaseAll()
        {
            var data = new List<ShipmentModel.Shipment>
            {
                new ShipmentModel.Shipment{carrierID=101,CommodityName  ="Gold 30Kg",CommodityType ="Gold Bar",CommodityDesc ="Gold Bar"
                ,ConsigneName="HCL",HAWBNo="1769971822",VehicleNo="MH-01 AD-4224",DORefNo="DOREF0001",DeliveryTO="HDFC",DeliveryType="DOOR TO DOOR",Qty="100",
                NoOFPackages ="100",ContentQty ="10",NetWt ="10Kg",NetWtType="2",Weight="50Kg"
              },
                new ShipmentModel.Shipment{carrierID=101,CommodityName  ="Gold 30Kg",CommodityType ="Gold Bar",CommodityDesc ="Gold Bar"
                ,ConsigneName="HCL",HAWBNo="1769971822",VehicleNo="MH-05 AD-4224",DORefNo="DOREF0002",DeliveryTO="HDFC",DeliveryType="DOOR TO DOOR",Qty="100",
                NoOFPackages ="100",ContentQty ="10",NetWt ="10Kg",NetWtType="2",Weight="20Kg"
              },
                 new ShipmentModel.Shipment{carrierID=101,CommodityName  ="Gold 30Kg",CommodityType ="Gold Bar",CommodityDesc ="Gold Bar"
                ,ConsigneName="HCL",HAWBNo="1769971822",VehicleNo="MH-05 AD-4224",DORefNo="DOREF0002",DeliveryTO="HDFC",DeliveryType="DOOR TO DOOR",Qty="100",
                NoOFPackages ="100",ContentQty ="10",NetWt ="10Kg",NetWtType="2",Weight="25Kg"
              },
            };

            return data;
        }

        public ActionResult ReleaseData_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetReleaseAll().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        public JsonResult Commodity_read(string txt)
        {
            var data = _shipmentmodel.GetCommodity();


            if (!string.IsNullOrEmpty(txt))
            {
                data = data.Where(p => p.description.Contains(txt)).ToList();
            }
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public JsonResult CommodityData_Read([DataSourceRequest] DataSourceRequest request, ShipmentModel.HAWBDetails obj)
        {
            return Json(new[] { obj }.ToDataSourceResult(request, ModelState));
        }
        public IEnumerable<ShipmentModel.HAWBDetails> GetComodityAll(int id)
        {
            var data = new List<ShipmentModel.HAWBDetails>();
            //{
            //    new ShipmentModel.HAWBDetails
            //    {
            //        CommodityID = 1,
            //        CustomerID = 101,
            //        hawbno = 1769971822,
            //        NoOfPkgs = 100,
            //        ContentQty = 10,
            //        netweight = 10,
            //        netweighttypeid = 101
            //    }
            //};

            return data;
        }

        public JsonResult GetlistOfcommodity(string txt)
        {
            var data = new List<ShipmentModel.CommodityViewModel>
            {
                new ShipmentModel.CommodityViewModel{description ="Metalor"
                },
              new ShipmentModel.CommodityViewModel{description ="Metalor1"
                },
              new ShipmentModel.CommodityViewModel{description ="Metalor2"
                },
              new ShipmentModel.CommodityViewModel{description ="Metalor3"
                },
              new ShipmentModel.CommodityViewModel{description ="Metalor4"
                },
            };
            if (!string.IsNullOrEmpty(txt))
            {
                data = data.Where(p => p.description.Contains(txt)).ToList();
            }
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }



        public IEnumerable<ShipmentModel.ShipDetailModel.Tblflight> FlightList()
        {
            var data = _shipmentmodel.GetFlightList();
            //         var data = new List<ShipmentModel.FlightViewModel>
            //         {
            //             new ShipmentModel.FlightViewModel{FlightCode="AirIndia",
            //                 FlightNo ="AI330",DepartureTime="13:00",ArrivalTime="17.00",Date="10-Feb-2018",
            //                 FromCity="BOM",ToCity="BANK",FromAirport="CSMT-Mumbai",ToAirport="Suvarnabhumi Airport(BKK)"

            //             },
            //           new ShipmentModel.FlightViewModel{FlightCode="AirIndia",
            //                 FlightNo ="AI331",DepartureTime="21:00",ArrivalTime="23.00",Date="12-Feb-2018",
            //                  FromCity="BANK",ToCity="BOM",FromAirport="Suvarnabhumi Airport(BKK)",ToAirport="CSMT-Mumbai"
            //             },
            //          new ShipmentModel.FlightViewModel{FlightCode="Indigo",
            //                 FlightNo ="IN145",DepartureTime="10:00",ArrivalTime="15.00",Date="01-Feb-2018",
            //                  FromCity="LON",ToCity="BOM",FromAirport="Luton Airport(LTN)",ToAirport="Suvarnabhumi Airport(BKK)"
            //             },
            //         new ShipmentModel.FlightViewModel{FlightCode="JetAirways",
            //                 FlightNo ="IN897",DepartureTime="13:00",ArrivalTime="17.00",Date="05-Feb-2018",
            //                  FromCity="NYK",ToCity="BOM",FromAirport="Centralia Airport(CLS)-NewYork",ToAirport="CSMT-Mumbai"
            //             },
            //new ShipmentModel.FlightViewModel{FlightCode="British Airways",
            //                 FlightNo ="AI140",DepartureTime="07:00",ArrivalTime="10.00",Date="08-Feb-2018",
            //                  FromCity="SYND",ToCity="BOM",FromAirport="CSMT-Mumbai",ToAirport="Suvarnabhumi Airport(BKK)"
            //             },
            //         };

            return data;
        }


        public ActionResult GetFlightList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(FlightList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Flight_Add()
        {
            return View();
        }

        public IEnumerable<ShipmentModel.CommodityGroup_ViewModel> CommodityGroupList()
        {
            var data = new List<ShipmentModel.CommodityGroup_ViewModel>
            {
                new ShipmentModel.CommodityGroup_ViewModel{
                    CommodityGrID=1,CGroupName="Gold"
                },
                new ShipmentModel.CommodityGroup_ViewModel{
                    CommodityGrID=2,CGroupName="Silver"
                },
                  new ShipmentModel.CommodityGroup_ViewModel{
                    CommodityGrID=3,CGroupName="Watch"
                },
            };

            return data;
        }
        public IEnumerable<ShipmentModel.CommodityType_ViewModel> CommodityTypeList()
        {
            var data = new List<ShipmentModel.CommodityType_ViewModel>
            {
                new ShipmentModel.CommodityType_ViewModel{
                    CommodityGrID=1,CommodityTypeID=1,CommodityTypeName="Gold Bar-999"
                },
                new ShipmentModel.CommodityType_ViewModel{
                  CommodityGrID=1,CommodityTypeID=2,CommodityTypeName="Gold Bar-9995"
                },
                  new ShipmentModel.CommodityType_ViewModel{
                    CommodityGrID=1,CommodityTypeID=3,CommodityTypeName="Gold Bar-9996"
                },
                     new ShipmentModel.CommodityType_ViewModel{
                    CommodityGrID=1,CommodityTypeID=4,CommodityTypeName="Gold Coin"
                },
                new ShipmentModel.CommodityType_ViewModel{
                    CommodityGrID=2,CommodityTypeID=5,CommodityTypeName="Silver Bar-999"
                },
                new ShipmentModel.CommodityType_ViewModel{
                  CommodityGrID=2,CommodityTypeID=6,CommodityTypeName="Silver Bar-9995"
                },
                  new ShipmentModel.CommodityType_ViewModel{
                    CommodityGrID=3,CommodityTypeID=7,CommodityTypeName="Tissot"
                },
                     new ShipmentModel.CommodityType_ViewModel{
                    CommodityGrID=3,CommodityTypeID=8,CommodityTypeName="Timex"
                },

            };

            return data;
        }



        public IEnumerable<ShipmentModel.Customer_ViewModel> GetTransferCousterMerList()
        {
            //var list = new List<ShipmentModel.Customer_ViewModel>
            //{
            //    new ShipmentModel.Customer_ViewModel{
            //        CustomerFullName="ICICI"
            //    },
            //    new ShipmentModel.Customer_ViewModel{
            //        CustomerFullName="HDFC"
            //    },
            //     new ShipmentModel.Customer_ViewModel{
            //        CustomerFullName="HSBC"
            //    },
            //    new ShipmentModel.Customer_ViewModel{
            //        CustomerFullName="SBI"
            //    },
            //     new ShipmentModel.Customer_ViewModel{
            //        CustomerFullName="SCB"
            //    },
            //    new ShipmentModel.Customer_ViewModel{
            //        CustomerFullName="IDBI"
            //    },
            //};
            string Guid = "";
            var list = _shipmentmodel.GetCustomerList(Guid);
            return list;
        }
        public ActionResult GetTransferCousterMerList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetTransferCousterMerList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public ActionResult Status_customInRequest()
        {
            return View();
        }
        public ActionResult InBoundStatus()
        {
            return View();
        }
        public ActionResult OutBoundStatus()
        {
            return View();
        }
        public ActionResult OutBoundDeliverToCustomerStatus()
        {
            return View();
        }

        //pragati
        public ActionResult PodDocument(string id)
        {
            ViewBag.id = id;
            return View();
        }

        public ActionResult Mwab_save(IEnumerable<HttpPostedFileBase> files)
        {
            if (files != null)
            {
                foreach (var file in files)
                {
                    // Some browsers send file names with full path.
                    // We are only interested in the file name.
                    var fileName = Path.GetFileName(file.FileName);
                    var physicalPath = Path.Combine(Server.MapPath("~/Image_data"), fileName);

                    // The files are not actually saved in this demo
                    // file.SaveAs(physicalPath);
                }
            }

            // Return an empty string to signify success
            return Content("");
            //return View();
        }
        public ActionResult Mwab_Remove(string[] fileNames)
        {
            if (fileNames != null)
            {
                foreach (var fullName in fileNames)
                {
                    var fileName = Path.GetFileName(fullName);
                    var physicalPath = Path.Combine(Server.MapPath("~/Image_data"), fileName);

                    // TODO: Verify user permissions

                    if (System.IO.File.Exists(physicalPath))
                    {
                        // The files are not actually removed in this demo
                        // System.IO.File.Delete(physicalPath);
                    }
                }
            }

            // Return an empty string to signify success
            return Content("");
        }

        //public ActionResult HwabSave(IEnumerable<HttpPostedFileBase> files, string metaData)
        //{
        //    if (metaData == null)
        //    {
        //        return Chunk_Upload_Async_Save(files);
        //    }

        //    MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(metaData));
        //    var serializer = new DataContractJsonSerializer(typeof(ChunkMetaData));
        //    ChunkMetaData chunkData = serializer.(ms) as ChunkMetaData;
        //    string path = String.Empty;
        //    // The Name of the Upload component is "files"
        //    if (files != null)
        //    {
        //        foreach (var file in files)
        //        {
        //            path = Path.Combine(Server.MapPath("~/App_Data"), chunkData.Filename);

        //            //AppendToFile(path, file.InputStream);
        //        }
        //    }

        //    FileResult fileBlob = new FileResult();
        //    fileBlob.uploaded = chunkData.TotalChunks - 1 <= chunkData.ChunkIndex;
        //    fileBlob.fileUid = chunkData.UploadUid;

        //    return Json(fileBlob);
        //}
        //public ActionResult Chunk_Upload_Async_Save(IEnumerable<HttpPostedFileBase> files)
        //{
        //    // The Name of the Upload component is "files"
        //    if (files != null)
        //    {
        //        foreach (var file in files)
        //        {
        //            // Some browsers send file names with full path.
        //            // We are only interested in the file name.
        //            var fileName = Path.GetFileName(file.FileName);
        //            var physicalPath = Path.Combine(Server.MapPath("~/App_Data"), fileName);

        //            // The files are not actually saved in this demo
        //            // file.SaveAs(physicalPath);
        //        }
        //    }

        //    // Return an empty string to signify success
        //    return Content("");
        //}
        //public ActionResult HwabRemove()
        //{

        //}
        //[HttpPost]
        //public JsonResult Insert_HAWBDetails(List<ShipmentModel.HAWBDetails> objHAWB)
        //{
        //    var ds = _shipmentmodel.CreateDataSet(objHAWB);
        //    if (ModelState.IsValid)
        //    {
        //        //  var ds = _shipmentmodel.CreateDataSet(objHAWB);
        //        //convert model in dataset
        //        //TODO: Save the data in database  
        //        return Json("success", JsonRequestBehavior.AllowGet);
        //    }
        //    return Json("Error", JsonRequestBehavior.AllowGet);
        //}
        //code added by rupali 09-08-2018
        public IEnumerable<ShipmentModel.Pakcingviewmodel> MyPackinglist(string shipmentId)
        {
            var data = _shipmentmodel.getPackingListData(shipmentId);
            return data;
        }

        public ActionResult MyPackinglist_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            try
            {
            //return Json(MyPackinglist(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            var jsonResult = Json(MyPackinglist(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
              return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult MyPackinglist_Create([DataSourceRequest] DataSourceRequest request, Pakcingviewmodel obj)
        {
            // var data = _shipmentmodel.getPackingListData(null);
            return Json(new[] { obj }.ToDataSourceResult(request, ModelState));
            // return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            // return data;
            // return Json("success", JsonRequestBehavior.AllowGet);
        }
        public JsonResult MyMultipleInvoicelist_Create([DataSourceRequest] DataSourceRequest request, MultipleInvoiceviewmodel obj)
        {
            // var data = _shipmentmodel.getPackingListData(null);
            return Json(new[] { obj }.ToDataSourceResult(request, ModelState));
            // return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            // return data;
            // return Json("success", JsonRequestBehavior.AllowGet);
        }
        public JsonResult MyDomesticMultipleInvoicelist_Create([DataSourceRequest] DataSourceRequest request, DomesticMultipleInvoiceviewmodel obj)
        {
            return Json(new[] { obj }.ToDataSourceResult(request, ModelState));
        }
        [HttpPost]
        public JsonResult Insert_packingListDetails()
        {
            try
            {
            var header = Request.Form["Header"];
            DataTable DataTable = JsonConvert.DeserializeObject<DataTable>(header);
            DataRow DataRow = DataTable.Rows[0];
            string shipmentid = DataRow["shipmentid_Guid"].ToString();
            String hawbid = DataRow["hawbid_Guid"].ToString();

            var dataa = Request.Form["data"];
            List<Pakcingviewmodel> obj = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(dataa);
            var res = -1;
            // convert model in dataset
            if (obj != null)
            {

                var dt = _shipmentmodel.CreateDataTable(obj);
                dt.Columns.Remove("dbStatus");
                //added by shaihzeb
                dt.Columns.Remove("weight_UOM_Guid");
                dt.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                //dt.Columns.Remove("weight_Unit");
                dt.Columns.Remove("Code");
                dt.Columns.Remove("Barname");
                dt.Columns.Remove("invoiceno");
                dt.Columns.Remove("shipment_commodity_id");
                dt.Columns.Remove("CommodityName");
                dt.Columns.Remove("MawbNo");
                try
                {
                    dt.Columns.Remove("inbound_invoice_no"); 
                }
                catch (Exception) { }
                foreach (DataRow dr in dt.Rows)
                {
                    dr["shipmentid_Guid"] = shipmentid;
                    dr["hawbid_Guid"] = hawbid;
                }
                //end
                //TODO: Save the data in database  
                res = _shipmentmodel.insetPackingListData(dt, Convert.ToInt16(SessionParam.UserID), shipmentid);
            }
            List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();
            if (res == 0)
            {

                foreach (var i in obj)
                {
                    lst.Add(new Pakcingviewmodel()
                    {
                        barno = i.barno,
                        boxmark = i.boxmark,
                        brand = i.brand,
                        dbStatus = "inserted",
                        fineness = i.fineness,
                        hawbid_Guid = i.hawbid_Guid,
                        packinglistid = i.packinglistid,
                        shipmentid_Guid = i.shipmentid_Guid,
                        statusid = 2,
                        weight = i.weight,
                        weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                        weight_UOM_Guid = i.weight_UOM_Guid,
                        bar_type_Guid = i.bar_type_Guid,
                        action = "UPDATE",
                        shipment_invoice_commodity_id = i.shipment_invoice_commodity_id,
                        shipment_invoice_id = i.shipment_invoice_id,
                        shipment_commodity_id = i.shipment_commodity_id,
                        containerno = i.containerno,
                        InKgs = i.InKgs,
                        InOz = i.InOz
                    });
                }
                //return Json(lst, JsonRequestBehavior.AllowGet);
                var jsonResult1 = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            foreach (var i in obj)
            {
                lst.Add(new Pakcingviewmodel()
                {
                    barno = i.barno,
                    boxmark = i.boxmark,
                    brand = i.brand,
                    dbStatus = "",
                    fineness = i.fineness,
                    hawbid_Guid = i.hawbid_Guid,
                    packinglistid = i.packinglistid,
                    shipmentid_Guid = i.shipmentid_Guid,
                    statusid = i.statusid,
                    weight = i.weight,
                    weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                    weight_UOM_Guid = i.weight_UOM_Guid,
                    bar_type_Guid = i.bar_type_Guid,
                    action = "NEW",
                    shipment_invoice_commodity_id = i.shipment_invoice_commodity_id,
                    shipment_invoice_id = i.shipment_invoice_id,
                    shipment_commodity_id = i.shipment_commodity_id,
                    containerno = i.containerno,
                    InKgs = i.InKgs,
                    InOz = i.InOz,
                });
            }
            var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Insert_OutBoundpackingListDetails()
        {
            try
            {
                var out_bound_type = Request.Form["out_bound_type"];
                var header = Request.Form["Header"];
            DataTable DataTable = JsonConvert.DeserializeObject<DataTable>(header);
            DataRow DataRow = DataTable.Rows[0];
            string inboundshipmentid = DataRow["inboundshipmentid_Guid"].ToString();
            string shipmentid = DataRow["shipmentid_Guid"].ToString();
            String hawbid = DataRow["hawbid_Guid"].ToString();
            var dataa = Request.Form["data"];
            List<Pakcingviewmodel> obj = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(dataa);
            var res = -1;
            // convert model in dataset
            if (obj != null)
            {

                var dt = _shipmentmodel.CreateDataTable(obj);
                if (dt != null)
                {
                    dt.Columns.Remove("dbStatus");
                    //added by shaihzeb
                    dt.Columns.Remove("weight_Unit");
                    //dt.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";                
                    //dt.Columns.Remove("weight_Unit");
                    dt.Columns.Remove("Code");
                    dt.Columns.Remove("Barname");

                    foreach (DataRow dr in dt.Rows)
                    {
                        dr["shipmentid_Guid"] = shipmentid;
                        dr["hawbid_Guid"] = hawbid;
                        dr["action"] = "NEW";
                    }
                }
                else
                {
                        dt = new DataTable();
                        dt.Columns.Add("packinglistid", typeof(Guid));
                        dt.Columns.Add("shipmentid_Guid", typeof(Guid));
                        dt.Columns.Add("hawbid_Guid", typeof(Guid));
                        dt.Columns.Add("MawbNo", typeof(string));
                        dt.Columns.Add("shipment_commodity_id", typeof(Guid));
                        dt.Columns.Add("invoiceno", typeof(string));
                        dt.Columns.Add("CommodityName", typeof(Guid));
                        dt.Columns.Add("barno", typeof(string));
                        dt.Columns.Add("weight", typeof(decimal));
                        dt.Columns.Add("weight_UOM_Guid", typeof(Guid));
                        dt.Columns.Add("brand", typeof(string));
                        dt.Columns.Add("containerno", typeof(string));
                        dt.Columns.Add("boxmark", typeof(string));
                        dt.Columns.Add("fineness", typeof(string));
                        dt.Columns.Add("statusid", typeof(int));
                        dt.Columns.Add("action", typeof(string));
                        dt.Columns.Add("bar_type_Guid", typeof(Guid));
                        dt.Columns.Add("shipment_invoice_commodity_id", typeof(Guid));
                        dt.Columns.Add("shipment_invoice_id", typeof(Guid));
                        dt.Columns.Add("InKgs", typeof(decimal));
                        dt.Columns.Add("InOz", typeof(decimal));
                        dt.Columns.Add("inbound_invoice_no", typeof(string));
                    }
          
                //end
                //TODO: Save the data in database  
                res = _shipmentmodel.insetOutBoundPackingListData(dt, Convert.ToInt16(SessionParam.UserID), shipmentid, inboundshipmentid, out_bound_type);
            }
            List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();
            if (res == 0)
            {

                foreach (var i in obj)
                {
                    lst.Add(new Pakcingviewmodel()
                    {
                        barno = i.barno,
                        boxmark = i.boxmark,
                        brand = i.brand,
                        dbStatus = "inserted",
                        fineness = i.fineness,
                        hawbid_Guid = i.hawbid_Guid,
                        packinglistid = i.packinglistid,
                        shipmentid_Guid = i.shipmentid_Guid,
                        statusid = 2,
                        weight = i.weight,
                        weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                        weight_UOM_Guid = i.weight_UOM_Guid,
                        bar_type_Guid = i.bar_type_Guid,
                        action = "UPDATE"
                    });
                }
                //return Json(lst, JsonRequestBehavior.AllowGet);
                var jsonResult1 = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            foreach (var i in obj)
            {
                lst.Add(new Pakcingviewmodel()
                {
                    barno = i.barno,
                    boxmark = i.boxmark,
                    brand = i.brand,
                    dbStatus = "",
                    fineness = i.fineness,
                    hawbid_Guid = i.hawbid_Guid,
                    packinglistid = i.packinglistid,
                    shipmentid_Guid = i.shipmentid_Guid,
                    statusid = i.statusid,
                    weight = i.weight,
                    weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                    weight_UOM_Guid = i.weight_UOM_Guid,
                    bar_type_Guid = i.bar_type_Guid,
                    action = "NEW"
                });
            }
            var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult getShipmentDetails(string shipmentID)
        {
            try
            {
            List<string> res = new List<string>();
            //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
            var obj = _shipmentmodel.GetShipmentDetailForEDIT(shipmentID);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            //JsonResult jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = 8675309;
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
                
            }
        }

        [HttpPost]
        public ActionResult getshipmentDetailsForView(string shipmentID)
        {
            shipmentID = "A8733DEB-C419-4F32-B5C1-B31A3D912978";
            var obj = _shipmentmodel.GetShipmentDetailForView(shipmentID);
            return Json(obj, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(obj, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }

        //endded

        //Ashish Code 19-03-2018

        public JsonResult GetCommodityGroup()
        {
            List<string> res = new List<string>();
            var objdrop = _shipmentmodel.Get_ShipmentMultipledropdown();
            for (int i = 0; i < objdrop.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(objdrop.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //public JsonResult GetCommodityTypeByGroupID(string commoditygroup_Guid)
        //{
        //    List<string> result = new List<string>();
        //    var CommoType = _shipmentmodel.Get_CommodityTypeByGroupID(commoditygroup_Guid);
        //    for (int i = 0; i < CommoType.Tables.Count; i++)
        //    {
        //        result.Add(DataTableToJSONWithJSONNet(CommoType.Tables[i]));
        //    }
        //    return Json(result, JsonRequestBehavior.AllowGet);


        //}
        [HttpPost]
        public JsonResult UpdateShipment(ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment)
        {
            try
            {
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblShipmentMaster();
            List<ShipmentModel.MultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.MultipleInvoiceviewmodel>();

            string res = "";
            var ship = shipment;
            var commlist = shipment._commodityList;

            shipobj.shipmentid = new Guid(shipment.shipmentid);

            string shipid = Convert.ToString(shipobj.shipmentid);
            shipobj.Is_FTWZ = shipment.Is_FTWZ;
            if (!shipment.Is_FTWZ)
            {
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                shipobj.FTWZ_Guid = Guid.Parse(shipment.FTWZ_Guid);
            }
            if (shipment.FPDid != null && shipment.FPDid != "")
            {
                shipobj.FPDid = Guid.Parse(shipment.FPDid);
            }
            else
            {
                shipobj.FPDid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "UPDATE"

                        });
                    }

                }
            }

            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            //foreach (var item in commlist)
            //{
            //    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            //    {
            //        shipmentcommodityid = Guid.NewGuid(),
            //        commodityid = (System.Guid)(item.CommodityTypeID),
            //        shipmentid = new Guid(shipid),
            //        action = "U"
            //    });
            //}

            var comdt = _shipmentmodel.CreateDataTable(clist);

            Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
            var milist = shipment.multiple_invoice_list;
            foreach (var item in milist)
            {
                string actionInvoice = "New";
                if (item.Invoice == null)
                {
                    item.Invoice = "";
                }
                if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    invoiceNoWithGUID[item.Invoice] = item.shipmentinvoiceid;
                }
                Guid _shipmentinvoiceid = new Guid();
                if (invoiceNoWithGUID.ContainsKey(item.Invoice))
                {
                    _shipmentinvoiceid = invoiceNoWithGUID[item.Invoice];
                    actionInvoice = "Update";
                }
                else
                {
                    _shipmentinvoiceid = Guid.NewGuid();
                    if (item.Invoice == null)
                    {
                        invoiceNoWithGUID[""] = _shipmentinvoiceid;
                    }
                    else
                    {
                        invoiceNoWithGUID[item.Invoice] = _shipmentinvoiceid;
                    }
                }

                Guid _shipmentinvoicecommodityid = new Guid();
                string actionCommodity = "New";
                if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    _shipmentinvoicecommodityid = item.shipmentInvocecommodityid;
                    actionCommodity = "Update";
                }
                else
                {
                    _shipmentinvoicecommodityid = Guid.NewGuid();
                }
                multipleInvoiceList.Add(new MultipleInvoiceviewmodel()
                {
                    shipmentinvoiceid = _shipmentinvoiceid,
                    shipmentid = new Guid(shipid),
                    shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                    Invoice = item.Invoice == null ? String.Empty : item.Invoice,
                    InvoiceDate = item.InvoiceDate.Year == 1 ? DateTime.Now : item.InvoiceDate,
                    InvoiceValue = item.InvoiceValue,
                    CommodityType = (System.Guid)(item.CommodityType),
                    quantity = item.quantity,
                    weight = item.weight,
                    InvoiceValue_Unit = (item.InvoiceValue_Unit),
                    CommodityWT_Unit = (item.CommodityWT_Unit),
                    action = actionCommodity,
                    InvoiceDateDisplay = actionInvoice,
                    finnessid = (item.finnessid)
                });
            }
            var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

            flightdte.Columns.Add("Guid", typeof(string));
            flightdte.Columns.Add("shipmentid_Guid", typeof(string));
            flightdte.Columns.Add("flight_Guid", typeof(string));
            flightdte.Columns.Add("action", typeof(string));
            flightdte.Rows.Add(Guid.NewGuid(), Convert.ToString(shipobj.shipmentid), "BDAD4762-C851-48A6-B831-B3F159B6BCCF", "NEW");

            // shipobj.shipmentid = new Guid(shipobj.shipmentid);
            // shipobj.shipmenttypeid = shipment.shipment_typeid;
            if (shipment.shipmenttypeid != null)
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.shipper_customer_Guid != null)
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
            }

            if (shipment.consignee_customer_Guid != null)
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
            }

            shipobj.billofentry = shipment.billofentry;
            if (shipment.pickup_customer_Guid != null)
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.pickup_site_Guid != null)
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.delivery_customer_guid != null)
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.delivery_site_Guid != null)
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.origin_site_Guid != null)
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.destination_site_Guid != null)
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }



            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (shipment.carrier_guid != null)
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.servicetype_Guid != null)
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            //shipobj.modeoftransportid = new Guid(shipment.transportid);
            if (shipment.modeoftransportid != null)
            {
                shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            }
            else
            {
                shipobj.modeoftransportid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            // shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            if (shipment.destination_site_Guid != null)
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.LiabilityCurrency_Guid != null)
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.InvoiceCurrency_Guid != null)
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.customvalue_currency_Guid != null)
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            if (shipment.grossweight_UOM_Guid != null)
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.netweight_UOM_Guid != null)
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            // shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
            shipobj.invoiceno = shipment.invoiceno;
            // DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = shipment.destination_duty_tax;
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;

            DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");

            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.shipmentcontroller_Guid != null)
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }


            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "UPDATE";
            shipobj.vesselno = shipment.vesselno;
            shipobj.voyageno = shipment.voyageno;
            if (shipment.hdn_dischargeport_code != null && shipment.hdn_dischargeport_code != "")
            {
                shipobj.seaportid = new Guid(shipment.hdn_dischargeport_code);
            }
            else
            {
                shipobj.seaportid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.netwtinoz = shipment.netweightinoz;
            if (shipment.Netunitinozguid != null && shipment.Netunitinozguid != "")
            {
                shipobj.netwtinozguid = new Guid(shipment.Netunitinozguid);
            }
            else
            {
                shipobj.netwtinozguid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.kgtoozcrate = shipment.kgtoozcrate;
            shipobj.Network_Type = shipment.Network_Type;
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);
                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObjectNew(shipobj, ShipmentColumnOrder);

                try
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse(shipid));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", shipid);
            }
            catch (Exception ex) { }

            res = _shipmentmodel.UpdateShipment(dtshipment, comdt, fdt, shipid, multipleInvoicedt);

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        static readonly string[] ShipmentColumnOrder = new string[]
{
    "shipmentid",
    "shipmenttypeid",
    "shipper_customer_Guid",
    "consignee_customer_Guid",
    "billofentry",
    "pickup_customer_Guid",
    "pickup_site_Guid",
    "delivery_customer_guid",
    "delivery_site_Guid",
    "origin_site_Guid",
    "destination_site_Guid",
    "schedule_arrival_date",
    "mawbno",
    "hawbno",
    "carrier_guid",
    "servicetype_Guid",
    "modeoftransportid",
    "invoiceno",
    "invoicedate",
    "trackingno",
    "customvalue",
    "brinksliablity",
    "netweight",
    "grossweight",
    "noofpackages",
    "contentqty",
    "destination_duty_tax",
    "transport_expenses",
    "remarks",
    "ispackinglistrequired",
    "addedby",
    "statusid",
    "executiondate",
    "commoditygroup_Guid",
    "shipmentcontroller_Guid",
    "invoicevalue",
    "action",
    "LiabilityCurrency_Guid",
    "InvoiceCurrency_Guid",
    "netweight_UOM_Guid",
    "grossweight_UOM_Guid",
    "customvalue_currency_Guid",
    "other_expenses",
    "chaname",
    "Is_FTWZ",
    "FTWZ_Guid",
    "seaportid",
    "FPDid",
    "vesselno",
    "voyageno",
    "netwtinoz",
    "netwtinozguid",
    "kgtoozcrate",
    "Network_Type"
};
        public static DataTable CreateDataTableFromObjectNew(object obj, string[] columnOrder = null)
        {
            DataTable dt = new DataTable();
            var type = obj.GetType();

            PropertyInfo[] properties;


            if (columnOrder != null && columnOrder.Length > 0)
            {
                properties = columnOrder
                    .Select(col => type.GetProperty(col))
                    .Where(p => p != null)
                    .ToArray();
            }
            else
            {

                properties = type.GetProperties();
            }

            foreach (var prop in properties)
            {
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            var row = dt.NewRow();

            foreach (var prop in properties)
            {
                row[prop.Name] = prop.GetValue(obj) ?? DBNull.Value;
            }

            dt.Rows.Add(row);

            return dt;
        }


        //-------Insert ----------
        [HttpPost]
        public JsonResult InsertShipment(ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment)
        {
            try
            {
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();

            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblShipmentMaster();

            List<ShipmentModel.MultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.MultipleInvoiceviewmodel>();
            string res = "";
            var ship = shipment;
            var commlist = shipment._commodityList;

            shipobj.shipmentid = Guid.NewGuid();

            string shipid = Convert.ToString(shipobj.shipmentid);
            shipobj.Is_FTWZ = shipment.Is_FTWZ;
            if (!shipment.Is_FTWZ)
            {
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                shipobj.FTWZ_Guid = Guid.Parse(shipment.FTWZ_Guid);
            }
            if (shipment.FPDid != null && shipment.FPDid != "")
            {
                shipobj.FPDid = Guid.Parse(shipment.FPDid);
            }
            else
            {
                shipobj.FPDid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "NEW"

                        });
                    }

                }
            }

            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            //foreach (var item in commlist)
            //{
            //    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            //    {
            //        shipmentcommodityid = Guid.NewGuid(),
            //        commodityid = (System.Guid)(item.CommodityTypeID),
            //        shipmentid = new Guid(shipid),
            //        action = "A"
            //    });
            //}

            //foreach (var item in commlist)
            //{
            clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            {
                shipmentcommodityid = Guid.NewGuid(),
                commodityid = (System.Guid)(Guid.NewGuid()),
                shipmentid = new Guid(shipid),
                action = "A"
            });
            //}

            var comdt = _shipmentmodel.CreateDataTable(clist);
            //  var fdt = _shipmentmodel.CreateDataTable(flist);

            Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
            var milist = shipment.multiple_invoice_list;
            foreach (var item in milist)
            {
                Guid _shipmentinvoiceid = new Guid();
                string _action = "New";
                if (invoiceNoWithGUID.ContainsKey(item.Invoice))
                {
                    _shipmentinvoiceid = invoiceNoWithGUID[item.Invoice];
                    _action = "Update";
                }
                else
                {
                    _shipmentinvoiceid = Guid.NewGuid();
                    invoiceNoWithGUID[item.Invoice] = _shipmentinvoiceid;
                }

                multipleInvoiceList.Add(new MultipleInvoiceviewmodel()
                {
                    shipmentinvoiceid = _shipmentinvoiceid,
                    shipmentid = new Guid(shipid),
                    shipmentInvocecommodityid = Guid.NewGuid(),
                    Invoice = (item.Invoice),
                    InvoiceDate = item.InvoiceDate.Year == 1 ? DateTime.Now : item.InvoiceDate,
                    InvoiceValue = item.InvoiceValue,
                    CommodityType = (System.Guid)(item.CommodityType),
                    quantity = item.quantity,
                    weight = item.weight,
                    InvoiceValue_Unit = (item.InvoiceValue_Unit),
                    CommodityWT_Unit = (item.CommodityWT_Unit),
                    finnessid = (item.finnessid),
                    action = _action
                });
            }
            var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

            flightdte.Columns.Add("Guid", typeof(string));
            flightdte.Columns.Add("shipmentid_Guid", typeof(string));
            flightdte.Columns.Add("flight_Guid", typeof(string));
            flightdte.Columns.Add("action", typeof(string));
            flightdte.Rows.Add(Guid.NewGuid(), Convert.ToString(shipobj.shipmentid), "BDAD4762-C851-48A6-B831-B3F159B6BCCF", "NEW");

            // shipobj.shipmentid = new Guid(shipobj.shipmentid);
            // shipobj.shipmenttypeid = shipment.shipment_typeid;
            if (shipment.shipmenttypeid != null)
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.shipper_customer_Guid != null)
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
            }
            if (shipment.consignee_customer_Guid != null)
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
            }

            shipobj.billofentry = shipment.billofentry;
            if (shipment.pickup_customer_Guid != null)
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.pickup_site_Guid != null)
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.delivery_customer_guid != null)
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.delivery_site_Guid != null)
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.origin_site_Guid != null)
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.destination_site_Guid != null)
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }



            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (shipment.carrier_guid != null)
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.servicetype_Guid != null)
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            //shipobj.modeoftransportid = new Guid(shipment.transportid);

            if (shipment.modeoftransportid != null)
            {
                shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            }
            else
            {
                shipobj.modeoftransportid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.destination_site_Guid != null)
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.LiabilityCurrency_Guid != null)
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.InvoiceCurrency_Guid != null)
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.customvalue_currency_Guid != null)
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (shipment.grossweight_UOM_Guid != null)
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.netweight_UOM_Guid != null)
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            shipobj.invoiceno = shipment.invoiceno;
            //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);



            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = shipment.destination_duty_tax;
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;

            DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");

            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");

            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (shipment.shipmentcontroller_Guid != null)
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }


            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "NEW";
            shipobj.vesselno = shipment.vesselno;
            shipobj.voyageno = shipment.voyageno;
            if (shipment.hdn_dischargeport_code != null && shipment.hdn_dischargeport_code != "")
            {
                shipobj.seaportid = new Guid(shipment.hdn_dischargeport_code);
            }
            else
            {
                shipobj.seaportid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.netwtinoz = shipment.netweightinoz;
            if (shipment.Netunitinozguid != null && shipment.Netunitinozguid != "")
            {
                shipobj.netwtinozguid = new Guid(shipment.Netunitinozguid);
            }
            else
            {
                shipobj.netwtinozguid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.kgtoozcrate = shipment.kgtoozcrate;
                shipobj.Network_Type = shipment.Network_Type;
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);
                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObjectNew(shipobj, ShipmentColumnOrder);

                try
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(new Guid(shipid));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", shipid);
            }
            catch (Exception ex) { }

            res = _shipmentmodel.InsertShipment(dtshipment, comdt, fdt, multipleInvoicedt);

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public static DataTable CreateDataTableFromObject(object Obj)
        {
            PropertyInfo[] properties = Obj.GetType().GetProperties();
            DataTable dataTable = new DataTable();
            object[] array = new object[properties.Count()];
            int x = 0;
            foreach (PropertyInfo info in properties)
            {
                dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
                array[x] = Obj.GetType().GetProperty(info.Name).GetValue(Obj, null);
                x++;
            }
            dataTable.Rows.Add(array);
            return dataTable;
        }

        protected DataTable ConvertJsonToDatatable(string jsonString)
        {
            DataTable dt = new DataTable();
            //strip out bad characters
            string[] jsonParts = Regex.Split(jsonString.Replace("[", "").Replace("]", ""), "},{");

            //hold column names
            List<string> dtColumns = new List<string>();

            //get columns
            foreach (string jp in jsonParts)
            {
                //only loop thru once to get column names
                string[] propData = Regex.Split(jp.Replace("{", "").Replace("}", ""), ",");
                foreach (string rowData in propData)
                {
                    try
                    {
                        int idx = rowData.IndexOf(":");
                        string n = rowData.Substring(0, idx - 1);
                        string v = rowData.Substring(idx + 1);
                        if (!dtColumns.Contains(n))
                        {
                            dtColumns.Add(n.Replace("\"", ""));
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(string.Format("Error Parsing Column Name : {0}", rowData));
                    }

                }
                break; // TODO: might not be correct. Was : Exit For
            }

            //build dt
            foreach (string c in dtColumns)
            {
                dt.Columns.Add(c);
            }
            //get table data
            foreach (string jp in jsonParts)
            {
                string[] propData = Regex.Split(jp.Replace("{", "").Replace("}", ""), ",");
                DataRow nr = dt.NewRow();
                foreach (string rowData in propData)
                {
                    try
                    {
                        int idx = rowData.IndexOf(":");
                        string n = rowData.Substring(0, idx - 1).Replace("\"", "");
                        string v = rowData.Substring(idx + 1).Replace("\"", "");
                        nr[n] = v;
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }

                }
                dt.Rows.Add(nr);
            }
            return dt;
        }

        public JsonResult Cascading_Get_CommodityGroup()
        {
            var coGroup = CommodityGroupList();

            return Json(coGroup.Select(c => new { CommodityGrID = c.CommodityGrID, CGroupName = c.CGroupName }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult Cascading_Get_Products(int? coGroup)
        {
            var commtype = CommodityTypeList();
            var ComType_Group = CommodityTypeList().AsQueryable();

            if (coGroup != null)
            {
                ComType_Group = ComType_Group.Where(p => p.CommodityGrID == coGroup);
            }

            return Json(ComType_Group.Select(p => new { CommodityTypeID = p.CommodityTypeID, CommodityTypeName = p.CommodityTypeName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetNEWCommodityGroup()
        {
            var coGroup = _shipmentmodel.GetCommodityGroup();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetNewCarrier()
        {
            var coGroup = _shipmentmodel.GetNewcarrier();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPrimaryPickupDOM(string Customer_Group_Guid, string branch)
        {
            List<string> res = new List<string>();
            var data = _shipmentmodel.GetPrimaryPickupDOM(Customer_Group_Guid, branch);
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public JsonResult GetNEWCascadCommodityGroup(string commoditygroup_Guid)
        {

            if (commoditygroup_Guid != "" && commoditygroup_Guid != null)
            {
                var coGroup = _shipmentmodel.GetNewCommodityType(commoditygroup_Guid).ToList();
                ViewBag.SubCommodityType = coGroup;
                return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }).OrderBy(c => c.description), JsonRequestBehavior.AllowGet);
            }
            else
            {
                var coGroup = _shipmentmodel.GetNEW_CommodityDefault().ToList();
                ViewBag.SubCommodityType = coGroup;
                return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }), JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult GetCommodityId(string commoditygroup_Guid)
        {

            if (commoditygroup_Guid != "" && commoditygroup_Guid != null)
            {
                var coGroup = _shipmentmodel.GetCommodityType(commoditygroup_Guid).ToList();
                ViewBag.CommodityType = coGroup;
                return Json(new { json = ViewBag.CommodityType }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var coGroup = _shipmentmodel.GetNEW_CommodityDefault().ToList();
                ViewBag.CommodityType = coGroup;
                return Json(new { json = ViewBag.CommodityType }, JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult GetNewServicetype()
        {
            var coGroup = _shipmentmodel.GetShipmentype();

            return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }).OrderBy(c => c.description), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUnitList()
        {
            var coGroup = _shipmentmodel.GetUnitList();

            return Json(coGroup.Select(c => new { Guid = c.Guid, Code = c.Code }).OrderBy(c => c.Code), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetUnitListDOM()
        {
            var coGroup = _shipmentmodel.GetUnitList();

            var result = coGroup
                .Where(c => c.Guid == new Guid("34E026C6-2750-45EB-BF6E-F3A961D6BBEE") || c.Guid == new Guid("784DE1FF-BF78-4AAE-1E28-19CD6F988809"))
                .Select(c => new
                {

                    Guid = c.Guid,
                    Code = c.Code
                })
                .OrderByDescending(c => c.Code)
                .ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        //added by Priyanka
        public JsonResult GetRealeseOrderType()
        {
            var coGroup = _shipmentmodel.GetRealeseOrderType();

            return Json(coGroup.Select(c => new { ID = c.ID, Code = c.Code }).OrderBy(c => c.Code), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCustomerCodeList()
        {
            var coGroup = _shipmentmodel.GetCustomerCodeList();

            return Json(coGroup.Select(c => new { Guid = c.guid, Customer_Group_Code = c.Customer_Group_Code }).OrderBy(c => c.Customer_Group_Code), JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetCountryList()
        {
            var coGroup = _shipmentmodel.GetCountryList();

            return Json(coGroup.Select(c => new { Guid = c.guid, Name = c.name }).OrderBy(c => c.Name), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBarList()
        {
            var coGroup = _shipmentmodel.GetBarList();

            return Json(coGroup.Select(c => new { Guid = c.Guid, Code = c.Code }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCurrencyList()
        {
            var coGroup = _shipmentmodel.GetCurrencyList();

            return Json(coGroup.Select(c => new { Guid = c.Guid, Code = c.Code }).OrderBy(c => c.Code), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStatuslist(int parentid)
        {
            var coGroup = _shipmentmodel.GetStatuslist(parentid);

            return Json(coGroup.Select(c => new { statusid = c.statusid, statusname = c.statusname }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetShipmentOrigin()
        {
            var coGroup = _shipmentmodel.GetShipmentOrigin();

            return Json(coGroup.Select(c => new { shipmentid = c.shipmentid, shipmentname = c.shipmentname }), JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SearchShipmet(string statusearch, string mawbno, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                Guid Shipper = new Guid();
                Guid Consignee = new Guid();
                string Branch = SessionParam.User_BranchIDs;
                if (string.IsNullOrEmpty(mawbno))
                {
                    mawbno = "";
                }

                var data = _shipmentmodel.Search_ShipmetStatus(statusearch, mawbno, Shipper, Consignee, Branch);
                //var res = JsonConvert.SerializeObject(data);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                throw;
            }
            
        }
        [HttpPost]
        public JsonResult SearchShipmet_Status(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string isFTWZ, [DataSourceRequest] DataSourceRequest request)
        {
            if (string.IsNullOrEmpty(Shipper))
            {
                Shipper = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (string.IsNullOrEmpty(Consignee))
            {
                Consignee = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (string.IsNullOrEmpty(mawbno))
            {
                mawbno = "";
            }
            if (string.IsNullOrEmpty(Branch))
            {
                Branch = SessionParam.User_BranchIDs;
            }
            bool? isFTWZ1 = null;
            if (string.IsNullOrEmpty(isFTWZ))
            {
                isFTWZ1 = null;
            }
            else
            {
                isFTWZ1 = Convert.ToBoolean(isFTWZ);
            }
            var data = _shipmentmodel.Search_ShipmetStatus(statusearch, mawbno, Guid.Parse(Shipper), Guid.Parse(Consignee), Branch, isFTWZ1);
            //var res = JsonConvert.SerializeObject(data);
            //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            JsonResult JsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            JsonResult.MaxJsonLength = Int32.MaxValue;
            return JsonResult;
        }
        [HttpPost]
        public JsonResult SearchShipmet_StatusDomestic(string statusearch, string mawbno, string Consignee, string Branch, [DataSourceRequest] DataSourceRequest request, string FromDate, string Todate, string datetype, string RoundTrip)
        {

            if (string.IsNullOrEmpty(Consignee))
            {
                Consignee = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (string.IsNullOrEmpty(mawbno))
            {
                mawbno = "";
            }
            if (string.IsNullOrEmpty(Branch))
            {
                Branch = SessionParam.User_BranchIDs;
            }
            if (FromDate != "" && FromDate != null)
            {
                DateTime dt = Convert.ToDateTime(FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                FromDate = dt.ToString("MM/dd/yyyy");
            }
            if (Todate != "" && Todate != null)
            {
                DateTime dt = Convert.ToDateTime(Todate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                Todate = dt.ToString("MM/dd/yyyy");
            }
            var data = _shipmentmodel.Search_ShipmetStatusDomestic(statusearch, mawbno, Guid.Parse(Consignee), Branch, FromDate, Todate, datetype, RoundTrip);
            //var res = JsonConvert.SerializeObject(data);
            //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            JsonResult JsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            JsonResult.MaxJsonLength = Int32.MaxValue;
            return JsonResult;
        }

        [HttpPost]
        public JsonResult ShipmentCancel(string shipment_id, string CancelRemarks)
        {
            string result = "";
            var data = _shipmentmodel.ShipmentCancel(shipment_id, CancelRemarks, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "SUCCESSFULLY REJECTED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT ALREADY CLOSED";
            }
            else if (data == "-3")
            {
                result = "Release Order Is Created, Cannot Cancel Shipment";
            }
            else if (data == "-4")
            {
                result = "Delivery Order Is Created, Cannot Cancel Shipment";
            }
            else if (data == "-5")
            {
                result = "Vault Transfer Is Created, Cannot Cancel Shipment";
            }
            else
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult Shipmentapproved(string shipment_id)
        {
            string result = "";
            var data = _shipmentmodel.Shipmentapproved(shipment_id, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "SUCCESSFULLY APPROVED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult Shipmentapproved_DOM(string shipment_id)
        {
            string result = "";
            var data = _shipmentmodel.Shipmentapproved(shipment_id, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "SUCCESSFULLY APPROVED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult ShipmentRollBack(string shipment_id, int fromstatusid)
        {
            Guid shipmentid_Guid = new Guid(shipment_id);
            string result = "";
            int tostatusid = 0;
            if (fromstatusid == StatusSequence.Open || fromstatusid == StatusSequence.Close || fromstatusid == StatusSequence.Cancel || fromstatusid == StatusSequence.SaveAsDraft)
            {
                result = "SHIPMENT STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            //else if (fromstatusid == StatusSequence.Ready)
            //{
            //    tostatusid = StatusSequence.Open;
            //}
            //else if (fromstatusid == StatusSequence.ArrivedAtAirport)
            //{
            //    tostatusid = StatusSequence.Ready;
            //}
            //else if (fromstatusid == StatusSequence.CustomCleared)
            //{
            //    tostatusid = StatusSequence.ArrivedAtAirport;
            //}
            //else if (fromstatusid == StatusSequence.InTransit)
            //{
            //    tostatusid = StatusSequence.CustomCleared;
            //}
            //else if (fromstatusid == StatusSequence.VaultIn)
            //{
            //    tostatusid = StatusSequence.InTransit;
            //}
            //else
            //{
            //    result = "SHIPMENT STATUS IS DIFFERENT";
            //}
            //var data = "";
            //if (tostatusid != 0)
            //{
            var data = _shipmentmodel.CompleteRollbackstatus(shipmentid_Guid, fromstatusid, Convert.ToInt16(SessionParam.UserID), "Shipment Rolled Back");
            // data = _shipmentmodel.Shipmentroleback(shipment_id, fromstatusid, tostatusid, Convert.ToInt16(SessionParam.UserID));
            //}

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult CompleteShipmentRollBack(string shipment_id, int fromstatusid)
        {
            Guid shipmentid_Guid = new Guid(shipment_id);
            string result = "";
            int tostatusid = 0;
            if (fromstatusid == StatusSequence.Close || fromstatusid == StatusSequence.Cancel || fromstatusid == StatusSequence.SaveAsDraft)
            {
                result = "SHIPMENT STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            var data = _shipmentmodel.CompleteRollbackstatus(shipmentid_Guid, fromstatusid, Convert.ToInt16(SessionParam.UserID), "Shipment Rolled Back");

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "RELEASE ORDER IS CREATED";
            }
            else if (data == "-4")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-5")
            {
                result = "VAULT TRANSFER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult CompleteShipmentRollBackOB(string shipment_id, int fromstatusid)
        {
            Guid shipmentid_Guid = new Guid(shipment_id);
            string result = "";
            int tostatusid = 0;
            if (fromstatusid == StatusSequence.Close || fromstatusid == StatusSequence.Cancel || fromstatusid == StatusSequence.SaveAsDraft)
            {
                result = "SHIPMENT STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            var data = _shipmentmodel.CompleteShipmentRollBackTrackingStatusOB(shipmentid_Guid, fromstatusid, Convert.ToInt16(SessionParam.UserID), "Shipment Rolled Back");

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "RELEASE ORDER IS CREATED";
            }
            else if (data == "-4")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-5")
            {
                result = "VAULT TRANSFER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //Ashish code end

        [HttpPost]
        public JsonResult ShipmentRollBackOB(string shipment_id, int fromstatusid)
        {
            Guid shipmentid_Guid = new Guid(shipment_id);
            string result = "";
            if (fromstatusid == StatusSequence.Open || fromstatusid == StatusSequence.Close || fromstatusid == StatusSequence.Cancel || fromstatusid == StatusSequence.SaveAsDraft)
            {
                result = "SHIPMENT STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            var data = _shipmentmodel.RollBackTrackingStatusOB(shipmentid_Guid, fromstatusid, Convert.ToInt16(SessionParam.UserID), "Shipment Rolled Back");

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "RELEASE ORDER IS CREATED";
            }
            else if (data == "-4")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-5")
            {
                result = "VAULT TRANSFER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        #region--------Priyanka Hwab Details-------
        [HttpPost]
        public JsonResult Insert_HAWBDetails(List<ShipmentModel.HAWBDetails> objHAWB, string shipperid, string HAWID)
        {
            try
            {
            List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
            var res = "-1";
            Guid HAW_GUID = new Guid(HAWID);
            Guid shipmentid_Guid = new Guid(shipperid);
            foreach (var j in objHAWB)
            {
                lstHAW.Add(new InsertHAWBDetails()
                {
                    // hawbid =new Guid(j.hawbid),
                    hawbid = j.hawbid,
                    shipmentid_Guid = new Guid(j.shipmentid_Guid),
                    consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                    consignee_customer_name = j.consignee_customer_name,
                    hawbno = j.hawbno,
                    commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                    commodity_Guid = new Guid(j.commodity_Guid),
                    netweight = j.netweight,
                    grossweight = j.grossweight,
                    noofpackages = j.noofpackages,
                    contentqty = j.contentqty,
                    action = j.action
                });


            }
            if (objHAWB != null)
            {
                var dt = _shipmentmodel.CreateDataTable(lstHAW);
                res = _shipmentmodel.InsertShipmentHAW(dt, shipmentid_Guid, HAW_GUID);
            }

            List<ShipmentModel.ShipDetailModel.HAWBDetails> lst = new List<ShipmentModel.ShipDetailModel.HAWBDetails>();
            if (res != "-1")
            {
                foreach (var i in objHAWB)
                {
                    lst.Add(new ShipmentModel.ShipDetailModel.HAWBDetails()
                    {

                        hawbid = i.hawbid,
                        shipmentid_Guid = i.shipmentid_Guid,
                        consignee_customer_Guid = i.consignee_customer_Guid,
                        consignee_customer_name = i.consignee_customer_name,
                        hawbno = i.hawbno,
                        commoditygroup_Guid = i.commoditygroup_Guid,
                        commodity_Guid = i.commodity_Guid,
                        netweight = i.netweight,
                        netweight_UOM_Guid = i.netweight_UOM_Guid,
                        grossweight = i.grossweight,
                        grossweight_UOM_Guid = i.grossweight_UOM_Guid,
                        noofpackages = i.noofpackages,
                        contentqty = i.contentqty,
                        action = "UPDATE",
                        CommdityName = i.CommdityName,
                        Status = "Inserted"
                    });
                }
                //return Json(lst, JsonRequestBehavior.AllowGet);
                var jsonResult1 = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }
            foreach (var i in objHAWB)
            {
                lst.Add(new ShipmentModel.ShipDetailModel.HAWBDetails()
                {

                    hawbid = i.hawbid,
                    shipmentid_Guid = i.shipmentid_Guid,
                    consignee_customer_Guid = i.consignee_customer_Guid,
                    hawbno = i.hawbno,
                    commoditygroup_Guid = i.commoditygroup_Guid,
                    commodity_Guid = i.commodity_Guid,
                    netweight = i.netweight,
                    netweight_UOM_Guid = i.netweight_UOM_Guid,
                    grossweight = i.grossweight,
                    grossweight_UOM_Guid = i.grossweight_UOM_Guid,
                    noofpackages = i.noofpackages,
                    contentqty = i.contentqty,
                    action = "New",
                    CommdityName = i.CommdityName,
                    Status = ""
                });
            }
            //return Json(lst, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public IEnumerable<ShipmentModel.HAWBDetails> MyHAWlist(string shipmentId)
        {
            var data = _shipmentmodel.getHAWListData(shipmentId);
            return data;
        }

        public ActionResult MyHAWlist_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            return Json(MyHAWlist(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion


        #region packinglist upload
        public FileResult shipPckDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/ShipmentPackingList.xlsx"));
            string fileName = "ShipmentPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public FileResult shipPckDownloadDOM()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/ShipmentPackingListDomestic.xlsx"));
            string fileName = "ShipmentPackingListDomestic.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public FileResult OBshipPckDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/OutBoundShipmentPackingList.xlsx"));
            string fileName = "OutBoundShipmentPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        [HttpPost]
        public JsonResult importExcelData(ShipmentViewmodel model, HttpPostedFileBase fileUpload1)
        {
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];

            bool IsColoumValid = true;
            bool isEmpty = true;
            decimal netweight = 0;
            decimal gridweight = 0;
            var res = new { Result = "", Error = "" };
            DataTable dummy = new DataTable();
            try
            {
                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    if ((fileUpload != null))
                    {
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";

                        string actualfilename = fileUpload.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");

                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        string fname = Path.Combine(ServerPath, fileUpload.FileName);
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs(fname);

                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + (fname) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                                //connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + (fname) + ";Extended Properties=Excel 12.0;HDR=Yes;";
                            }

                            query = "SELECT * FROM[Sheet1$A:M]";
                            DataTable exDT = new DataTable();
                            OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                            exDA.Fill(exDT);

                            //Create the connection object
                            conn = new OleDbConnection(connString);

                            //Open connection
                            if (conn.State == ConnectionState.Closed) conn.Open();

                            //Create the command object
                            cmd = new OleDbCommand(query, conn);
                            da = new OleDbDataAdapter(cmd);
                            ds = new DataSet();

                            da.FillSchema(ds, SchemaType.Source);
                            //Changes invoice column datatype to string
                            ds.Tables[0].Columns[0].DataType = typeof(String);

                            da.Fill(ds);
                            conn.Close();
                            var packingList = Request.Form["packing_list"];
                            List<Pakcingviewmodel> grid_packing_list = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(packingList);
                            var invoiceList = Request.Form["out_bound_type"];

                        
                            var dateTimeConverter = new IsoDateTimeConverter { DateTimeFormat = "dd-mm-yyyy" };
                            List<MultipleInvoiceviewmodel> grid_invoice_list = JsonConvert.DeserializeObject<List<MultipleInvoiceviewmodel>>(invoiceList, dateTimeConverter);
                            //List<MultipleInvoiceviewmodel> grid_invoice_list = JsonConvert.DeserializeObject<List<MultipleInvoiceviewmodel>>(invoiceList);
                            List<clsInvoicePackingDetailsForImport> lstInvoicePackingDetailsForImport = new List<ShipmentModel.ShipDetailModel.clsInvoicePackingDetailsForImport>();

                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                //ViewBag.LblErrormsg = "No rows in excel";
                                //String Text = ViewBag.LblErrormsg;
                                var result = new { Result = "No rows in excel", Error = "No rows in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                //End-------------*******************
                                var id = new Guid(model.shipmentid);
                                var hawbid = new Guid(model.hwabid);
                                netweight = model.netweight;
                                gridweight = new decimal(model.brinksamount);

                                dt.Columns.Add("shipmentid_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("hawbid_Guid", typeof(Guid)).SetOrdinal(1);


                                //foreach (DataRow dr in dt.Rows)
                                //{
                                //    if (dr["invoice"].ToString() != "" || dr["commoditytype"].ToString() != "" || dr["mawbno"].ToString() != "" || dr["barno"].ToString() != "" || dr["containerno"].ToString() != "" || dr["weight"].ToString() != "" || dr["weighttype"].ToString() != "" || dr["brand"].ToString() != "" || dr["boxmark"].ToString() != "" || dr["fineness"].ToString() != "" || dr["bartype"].ToString() != "" || dr["InKgs"].ToString() != "" || dr["InOz"].ToString() != "")
                                //    {
                                //        dr["shipmentid_Guid"] = id;
                                //        dr["hawbid_Guid"] = hawbid;
                                //    }
                                //    else
                                //    {
                                //        //Delete empty rows
                                //        dr.Delete();
                                //    }
                                //}
                                //dt.AcceptChanges();

                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (i == 2 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INVOICE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Invoice'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        //  Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        // return;
                                    }
                                    if (i == 3 && dt.Columns[i].ColumnName.ToString().ToUpper() != "COMMODITYTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'CommodityType'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        //  Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        // return;
                                    }
                                    if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "MAWBNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'MAWBNo'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        //  Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        // return;
                                    }
                                    else if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarNo'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        // Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //  return;
                                    }
                                    else if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "CONTAINERNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'ContainerNo'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        // Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //  return;
                                    }

                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                        String Text = ViewBag.LblErrormsg;
                                        //Lblmsg.Visible = true;
                                        //Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        // return;

                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                        String Text = ViewBag.LblErrormsg;
                                        //Lblmsg.Visible = true;
                                        //Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        // return;
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                        String Text = ViewBag.LblErrormsg;
                                        //Lblmsg.Visible = true;
                                        //Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //return;
                                    }
                                    else if (i == 10 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                        String Text = ViewBag.LblErrormsg;
                                        //Lblmsg.Visible = true;
                                        //Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //return;
                                    }
                                    else if (i == 11 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                        String Text = ViewBag.LblErrormsg;
                                        //Lblmsg.Visible = true;
                                        //Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //return;
                                    }
                                    else if (i == 12 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        // Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //  return;
                                    }
                                    else if (i == 13 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INKGS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'InKgs'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        // Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //  return;
                                    }
                                    else if (i == 14 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INOZ")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'InOz'.";
                                        String Text = ViewBag.LblErrormsg;
                                        // Lblmsg.Visible = true;
                                        // Lblmsg.ForeColor = System.Drawing.Color.Red;
                                        //  return;
                                    }
                                }
                                if (ViewBag.LblErrormsg != null)
                                {
                                    var result = new { Result = "Uploaded Excel File is not correct", Error = "Uploaded Excel File is not correct" };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                    //return Json("Uploaded Excel File is not correct", JsonRequestBehavior.AllowGet);
                                }


                            }
                            if (dt.Columns.Count < 14)
                            {
                                //Check for atleast 9 columns in excel
                                IsColoumValid = false;
                                //Lblmsg.Visible = true;
                                ViewBag.LblErrormsg = "Uploaded Excel File is not in proper format.";
                                String Text = ViewBag.LblErrormsg;
                                var result = new { Result = "Uploaded Excel File is not in proper format.", Error = "Uploaded Excel File is not in proper format." };
                                return Json(result, JsonRequestBehavior.AllowGet);
                                //return Json("Uploaded Excel File is not in proper format.", JsonRequestBehavior.AllowGet);
                                //Lblmsg.ForeColor = System.Drawing.Color.Red;
                                //return;
                            }
                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));

                            //////////Change code to remove invoice wise validation 
                            //var commodityListWithId = _shipmentmodel.GetCommodityListOfShipmentInvoice("", model.shipmentid);
                            //for (int i = 0; i < grid_invoice_list.Count; i++)
                            //{
                            //    decimal PackingGrdWeight = 0;
                            //    var PackingGrdQty = 0;
                            //    string commodityName = "";
                            //    for (int j = 0; j < grid_packing_list.Count; j++)
                            //    {
                            //        if (grid_packing_list[j].shipment_invoice_id == grid_invoice_list[i].shipmentinvoiceid && grid_packing_list[j].shipment_commodity_id == grid_invoice_list[i].CommodityType)
                            //        {
                            //            PackingGrdQty++;
                            //            PackingGrdWeight = PackingGrdWeight + grid_packing_list[j].weight;
                            //        }
                            //    }

                            //    for (int k = 0; k < commodityListWithId.Count; k++)
                            //    {
                            //        if (commodityListWithId[k].guid == grid_invoice_list[i].CommodityType)
                            //        {
                            //            commodityName = commodityListWithId[k].description.ToString();
                            //            break;
                            //        }
                            //    }

                            //    clsInvoicePackingDetailsForImport objInvoicePackingDetails = new clsInvoicePackingDetailsForImport();
                            //    objInvoicePackingDetails.Invoice = grid_invoice_list[i].Invoice;
                            //    objInvoicePackingDetails.CommodityType = commodityName;
                            //    objInvoicePackingDetails.InvoiceQuantity = grid_invoice_list[i].quantity;
                            //    objInvoicePackingDetails.InvoiceWeight = grid_invoice_list[i].weight;
                            //    objInvoicePackingDetails.PackingGrdQuantity = PackingGrdQty;
                            //    objInvoicePackingDetails.PackingGrdWeight = PackingGrdWeight;
                            //    lstInvoicePackingDetailsForImport.Add(objInvoicePackingDetails);

                            //}
                            //////////////

                            //var errorMsg = "";
                            //for (int p = 0; p < lstInvoicePackingDetailsForImport.Count; p++)
                            //{
                            //    decimal ExcelWeight = 0;
                            //    int ExcelQty = 0;
                            //    foreach (DataRow row in dt.Rows)
                            //    {
                            //        //if (lstInvoicePackingDetailsForImport[p].Invoice == row["invoice"].ToString() && lstInvoicePackingDetailsForImport[p].CommodityType == row["commoditytype"].ToString())
                            //        //{
                            //        foreach (DataColumn col in dt.Columns)
                            //        {
                            //            var x = row[col.ColumnName].ToString();
                            //            if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                            //            {
                            //                ExcelWeight += decimal.Parse(x);
                            //                if (lstInvoicePackingDetailsForImport[p].Invoice == row["invoice"].ToString() && lstInvoicePackingDetailsForImport[p].CommodityType == row["commoditytype"].ToString())
                            //                {
                            //                    ExcelQty++;
                            //                }
                            //                if (!IsDecimal(x))
                            //                {
                            //                    var colName = col.ColumnName.ToString();
                            //                    errorMsg = errorMsg + "\n" + colName + " is numeric only";
                            //                }
                            //            }
                            //            if (string.IsNullOrEmpty(x) && col.ColumnName.ToString().ToUpper() != "PROBLEM" && col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC" && col.ColumnName.ToString() != "InOz" && col.ColumnName.ToString() != "InKgs")
                            //            {
                            //                var colName = col.ColumnName.ToString();
                            //                errorMsg = errorMsg + "\n" + colName + " is required";
                            //            }
                            //            row["problem"] = errorMsg;
                            //            if (errorMsg != "")
                            //            {
                            //                row["isproblematic"] = true;
                            //            }
                            //        }
                            //        errorMsg = "";
                            //        if (lstInvoicePackingDetailsForImport[p].Invoice == row["invoice"].ToString() && lstInvoicePackingDetailsForImport[p].CommodityType == row["commoditytype"].ToString())
                            //        {
                            //            if (lstInvoicePackingDetailsForImport[p].InvoiceQuantity < (lstInvoicePackingDetailsForImport[p].PackingGrdQuantity + ExcelQty))
                            //            {
                            //                //IsColoumValid = false;
                            //                //ViewBag.LblErrormsg = "Uploaded Quantity " + ExcelQty + " is more than " + lstInvoicePackingDetailsForImport[p].InvoiceQuantity + " Quantity of Invoice " + lstInvoicePackingDetailsForImport[p].Invoice + ".";
                            //                //String Text = ViewBag.LblErrormsg;
                            //                //TempData["Message"] = "Uploaded Quantity " + ExcelQty + " is more than " + lstInvoicePackingDetailsForImport[p].InvoiceQuantity + " Quantity of Invoice " + lstInvoicePackingDetailsForImport[p].Invoice + ".";
                            //                //var result = new { Result = "Uploaded Quantity is more than Invoice Quantity.", Error = Text };
                            //                //return Json(result, JsonRequestBehavior.AllowGet);

                            //                IsColoumValid = false;
                            //                ViewBag.LblErrormsg = "Uploaded Quantity is more than Invoice Quantity";
                            //                String Text = ViewBag.LblErrormsg;
                            //                TempData["Message"] = "Uploaded Quantity is more than Invoice Quantity";
                            //                var result = new { Result = "Uploaded Quantity is more than Invoice Quantity.", Error = Text };
                            //                return Json(result, JsonRequestBehavior.AllowGet);
                            //            }
                            //            //Removed weight validation for weight diff pop up
                            //            //else if (lstInvoicePackingDetailsForImport[p].InvoiceWeight < (lstInvoicePackingDetailsForImport[p].PackingGrdWeight + ExcelWeight))
                            //            //{
                            //            //    IsColoumValid = false;
                            //            //    ViewBag.LblErrormsg = "Uploaded Weight " + ExcelWeight + " is more than " + lstInvoicePackingDetailsForImport[p].InvoiceWeight + " Weight of Invoice " + lstInvoicePackingDetailsForImport[p].Invoice + ".";
                            //            //    String Text = ViewBag.LblErrormsg;
                            //            //    TempData["Message"] = "Uploaded Weight " + ExcelWeight + " is more than " + lstInvoicePackingDetailsForImport[p].InvoiceWeight + " Weight of Invoice " + lstInvoicePackingDetailsForImport[p].Invoice + ".";
                            //            //    var result = new { Result = "Uploaded Weight is more than Invoice Weight.", Error = Text };
                            //            //    return Json(result, JsonRequestBehavior.AllowGet);
                            //            //}
                            //        }
                            //    }
                            //}
                            
                            var Shipmentid = new Guid(model.shipmentid);
                            var Hawbid = new Guid(model.hwabid);
                            var shipmentQty = model.contentqty;
                            var errorMsg = "";
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["invoice"].ToString() != "" || row["commoditytype"].ToString() != "" || row["mawbno"].ToString() != "" || row["barno"].ToString() != "" || row["containerno"].ToString() != "" || row["weight"].ToString() != "" || row["weighttype"].ToString() != "" || row["brand"].ToString() != "" || row["boxmark"].ToString() != "" || row["fineness"].ToString() != "" || row["bartype"].ToString() != "" || row["InKgs"].ToString() != "" || row["InOz"].ToString() != "")
                                {
                                    row["shipmentid_Guid"] = Shipmentid;
                                    row["hawbid_Guid"] = Hawbid;

                                    foreach (DataColumn col in dt.Columns)
                                    {
                                        var x = row[col.ColumnName].ToString();
                                        if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                                        {
                                            if (!IsDecimal(x))
                                            {
                                                var colName = col.ColumnName.ToString();
                                                errorMsg = errorMsg + "\n" + colName + " is numeric only";
                                            }
                                        }
                                        if (string.IsNullOrEmpty(x) && col.ColumnName.ToString().ToUpper() != "PROBLEM" && col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC" && col.ColumnName.ToString() != "InOz" && col.ColumnName.ToString() != "InKgs")
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + colName + " is required";
                                        }
                                        row["problem"] = errorMsg;
                                        if (errorMsg != "")
                                        {
                                            row["isproblematic"] = true;
                                        }
                                    }
                                    errorMsg = "";
                                }
                                else
                                {
                                    //Delete empty rows
                                    row.Delete();
                                }
                            }
                            dt.AcceptChanges();


                            int numberOfRecords = dt.Select("isproblematic = 'True'").Length;
                            if (numberOfRecords == 0)
                            {
                                if(shipmentQty < (grid_packing_list.Count + dt.Rows.Count))
                                {
                                     ViewBag.LblErrormsg = "Uploaded Quantity is more than Shipment Quantity.";
                                     String Text = ViewBag.LblErrormsg;
                                     var result = new { Result = "Uploaded Quantity is more than Shipment Quantity.", Error = "Uploaded Quantity is more than Shipment Quantity." };
                                     return Json(result, JsonRequestBehavior.AllowGet);
                                }
                                else
                                {
                                    dt.Columns.Remove("problem");
                                    dt.Columns.Remove("isproblematic");
                                    var result = _shipmentmodel.importExcelData(dt, filepath, strFileName, 1);
                                    res = new { Result = JsonConvert.SerializeObject(result), Error = "" };
                                    ViewBag.ProblemeticData = result.Select(c => c.isproblematic == true);
                                    ViewBag.NonProblemeticData = result.Select(c => c.isproblematic == false);
                                }                                                  
                            }
                            else
                            {
                                res = new { Result = DataTableToJSONWithJSONNet(dt), Error = "" };
                            }
                        }
                    }
                }
                else
                {
                    var result = new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var result = new { Result = "Exception", Error = ex.Message.ToString() };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult importExcelData_DOM(ShipmentViewmodel model, HttpPostedFileBase fileUpload1)
        {
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];

            bool IsColoumValid = true;
            bool isEmpty = true;
            decimal netweight = 0;
            decimal gridweight = 0;
            var res = new { Result = "", Error = "" };
            DataTable dummy = new DataTable();
            try
            {
                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    if ((fileUpload != null))
                    {
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";

                        string actualfilename = fileUpload.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");

                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        string fname = Path.Combine(ServerPath, fileUpload.FileName);
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs(fname);

                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + (fname) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }

                            query = "SELECT * FROM[Sheet1$A:M]";
                            DataTable exDT = new DataTable();
                            OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                            exDA.Fill(exDT);

                            conn = new OleDbConnection(connString);

                            if (conn.State == ConnectionState.Closed) conn.Open();

                            cmd = new OleDbCommand(query, conn);
                            da = new OleDbDataAdapter(cmd);
                            ds = new DataSet();

                            da.FillSchema(ds, SchemaType.Source);
                            ds.Tables[0].Columns[0].DataType = typeof(String);

                            da.Fill(ds);
                            conn.Close();
                            var packingList = Request.Form["packing_list"];
                            List<Pakcingviewmodel> grid_packing_list = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(packingList);
                            var invoiceList = Request.Form["out_bound_type"];


                            var dateTimeConverter = new IsoDateTimeConverter { DateTimeFormat = "dd-mm-yyyy" };
                            List<MultipleInvoiceviewmodel> grid_invoice_list = JsonConvert.DeserializeObject<List<MultipleInvoiceviewmodel>>(invoiceList, dateTimeConverter);
                            List<clsInvoicePackingDetailsForImport> lstInvoicePackingDetailsForImport = new List<ShipmentModel.ShipDetailModel.clsInvoicePackingDetailsForImport>();

                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "No rows in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                var id = new Guid(model.shipmentid);
                                var hawbid = new Guid(model.hwabid);
                                netweight = model.netweight;
                                gridweight = new decimal(model.brinksamount);

                                dt.Columns.Add("shipmentid_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("hawbid_Guid", typeof(Guid)).SetOrdinal(1);

                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                   
                                    if (i == 2 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INVOICE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Invoice'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    if (i == 3 && dt.Columns[i].ColumnName.ToString().ToUpper() != "COMMODITYTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'CommodityType'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "MAWBNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'MAWBNo'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarNo'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "CONTAINERNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'ContainerNo'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }

                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                        String Text = ViewBag.LblErrormsg;

                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 10 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 11 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 12 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 13 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INKGS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'InKgs'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    else if (i == 14 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INOZ")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'InOz'.";
                                        String Text = ViewBag.LblErrormsg;
                                    }
                                    if (!dt.Columns.Contains("CONTAINERNO"))
                                    {
                                        DataColumn CONTAINERNO = new DataColumn("CONTAINERNO", typeof(string));
                                        CONTAINERNO.DefaultValue = "1";
                                        dt.Columns.Add(CONTAINERNO);
                                        dt.Columns["CONTAINERNO"].SetOrdinal(6);
                                    }

                                    // Add BRAND column with a hardcoded value at index 9 if it doesn't exist
                                    if (!dt.Columns.Contains("BRAND"))
                                    {
                                        DataColumn BRAND = new DataColumn("BRAND", typeof(string));
                                        BRAND.DefaultValue = "1";
                                        dt.Columns.Add(BRAND);
                                        dt.Columns["BRAND"].SetOrdinal(9);
                                    }

                                    // Add BOXMARK column with a hardcoded value at index 10 if it doesn't exist
                                    if (!dt.Columns.Contains("BOXMARK"))
                                    {
                                        DataColumn BOXMARK = new DataColumn("BOXMARK", typeof(string));
                                        BOXMARK.DefaultValue = "1";
                                        dt.Columns.Add(BOXMARK);
                                        dt.Columns["BOXMARK"].SetOrdinal(10);
                                    }

                                    //if (!dt.Columns.Contains("MAWBNO"))
                                    //{

                                    //    DataColumn MAWBNO = new DataColumn("MAWBNO", typeof(string));
                                    //    MAWBNO.DefaultValue = "1";
                                    //    dt.Columns.Add(MAWBNO);
                                    //    dt.Columns["MAWBNO"].SetOrdinal(4);

                                    //    if (i == 2 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INVOICE")
                                    //    {
                                    //        IsColoumValid = false;
                                    //        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + " should be 'Invoice'.";
                                    //        String Text = ViewBag.LblErrormsg;

                                    //        foreach (DataRow row in dt.Rows)
                                    //        {
                                    //            row["MAWBNO"] = row["AnotherColumn"].ToString();
                                    //        }
                                    //    }
                                    //}


                                }
                                if (ViewBag.LblErrormsg != null)
                                {
                                    var result = new { Result = "Uploaded Excel File is not correct", Error = "Uploaded Excel File is not correct" };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                }


                            }
                            while (dt.Columns.Count > 15)
                            {
                                dt.Columns.RemoveAt(15);
                            }
                            if (dt.Columns.Count < 14)
                            {
                                IsColoumValid = false;
                                ViewBag.LblErrormsg = "Uploaded Excel File is not in proper format.";
                                String Text = ViewBag.LblErrormsg;
                                var result = new { Result = "Uploaded Excel File is not in proper format.", Error = "Uploaded Excel File is not in proper format." };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));

                            var Shipmentid = new Guid(model.shipmentid);
                            var Hawbid = new Guid(model.hwabid);
                            var shipmentQty = model.contentqty;
                            var errorMsg = "";
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["invoice"].ToString() != "" || row["commoditytype"].ToString() != "" || row["mawbno"].ToString() != "" || row["barno"].ToString() != "" || row["containerno"].ToString() != "" || row["weight"].ToString() != "" || row["weighttype"].ToString() != "" || row["brand"].ToString() != "" || row["boxmark"].ToString() != "" || row["fineness"].ToString() != "" || row["bartype"].ToString() != "" || row["InKgs"].ToString() != "" || row["InOz"].ToString() != "")
                                {
                                    row["shipmentid_Guid"] = Shipmentid;
                                    row["hawbid_Guid"] = Hawbid;

                                    foreach (DataColumn col in dt.Columns)
                                    {
                                        var x = row[col.ColumnName].ToString();

                                        if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                                        {
                                            if (!IsDecimal(x))
                                            {
                                                var colName = col.ColumnName.ToString();
                                                errorMsg = errorMsg + "\n" + colName + " is numeric only";
                                            }
                                        }

                                        if (string.IsNullOrEmpty(x) &&
                                            col.ColumnName.ToString().ToUpper() != "PROBLEM" &&
                                            col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC" &&
                                            col.ColumnName.ToString().ToUpper() != "INOZ" &&   
                                            col.ColumnName.ToString().ToUpper() != "INKGS" &&
                                            col.ColumnName.ToString().ToUpper() != "FINENESS")    
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + colName + " is required";
                                        }

                                        row["problem"] = errorMsg;

                                        if (errorMsg != "")
                                        {
                                            row["isproblematic"] = true;
                                        }
                                    }

                                    errorMsg = "";
                                }
                                else
                                {
                                    row.Delete();
                                }
                            }
                            dt.AcceptChanges();


                            int numberOfRecords = dt.Select("isproblematic = 'True'").Length;
                            if (numberOfRecords == 0)
                            {
                                if (shipmentQty < (grid_packing_list.Count + dt.Rows.Count))
                                {
                                    ViewBag.LblErrormsg = "Uploaded Quantity is more than Shipment Quantity.";
                                    String Text = ViewBag.LblErrormsg;
                                    var result = new { Result = "Uploaded Quantity is more than Shipment Quantity.", Error = "Uploaded Quantity is more than Shipment Quantity." };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                }
                                else
                                {
                                    dt.Columns.Remove("problem");
                                    dt.Columns.Remove("isproblematic");
                                    var result = _shipmentmodel.importExcelDataDOM(dt, filepath, strFileName, 1);
                                    res = new { Result = JsonConvert.SerializeObject(result), Error = "" };
                                    ViewBag.ProblemeticData = result.Select(c => c.isproblematic == true);
                                    ViewBag.NonProblemeticData = result.Select(c => c.isproblematic == false);
                                }
                            }
                            else
                            {
                                res = new { Result = DataTableToJSONWithJSONNet(dt), Error = "" };
                            }
                        }
                    }
                }
                else
                {
                    var result = new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var result = new { Result = "Exception", Error = ex.Message.ToString() };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public static bool IsInteger(string input)
        {
            return Regex.IsMatch(input, @"^[0-9]{1,6}$");
        }
        public static bool IsDecimal(string input)
        {
            return Regex.IsMatch(input, @"^[0-9]*(?:\.[0-9]*)?$");
        }
        #endregion

        #region--Ashish Flight Under shipment---
        [HttpPost]
        public JsonResult FlightList_ShipmentID(string shipid)
        {

            var data = _shipmentmodel.FlightList_ShipmentID(shipid);


            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        #endregion

        #region-----Document Upload-------
        public JsonResult Insert_Ship_document(TblShipmentDocument obj)
        {
            try
            {
            ShipmentModel.ShipDetailModel.TblShipmentDocument filelist = new TblShipmentDocument();
            List<ShipmentModel.ShipDetailModel.TblShipmentDocument> shipfilelist = new List<TblShipmentDocument>();
            string FileName = "";
            string fileextension = "";
            string fname;
            HttpFileCollectionBase files = Request.Files;
            string docTypesNew = Request.Form["docTypes"];
            DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);
            var result = _shipmentmodel.ShipmentDocumentLog(obj.shipmentid_Guid, Convert.ToInt32(SessionParam.UserID));
            for (int i = 0; i < files.Count; i++)
            {
                //string path = AppDomain.CurrentDomain.BaseDirectory + "Uploads/";    
                //string filename = Path.GetFileName(Request.Files[i].FileName);    

                HttpPostedFileBase file = files[i];


                // Checking for Internet Explorer    
                if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {
                    fileextension = file.FileName;
                    // fname = DateTime.Now.ToString("ddMMyyyyHHmmss") + file.FileName;
                    fname = file.FileName;
                    FileName = file.FileName;
                }
                string name = fname;
                name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

                fname = name;
                FileName = name;

                //string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "&", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
                //string[] chars1 = new string[] { "" };
                ////Iterate the number of times based on the String array length.
                //for (int j = 0; j < chars.Length; j++)
                //{
                //    if (fname.Contains(chars[j]))
                //    {
                //        fname = fname.Replace(chars[j], "");
                //        FileName = fname;
                //    }
                //}

                string UpdatedFileName = fname;
                // string path = Server.MapPath("~/App_Data/");
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                // Get the complete folder path and store the file inside it.    
                fname = Path.Combine(path, fname);
                // filelist.document_type = fileextension;
                filelist.filename = FileName;
                filelist.path = fname;

                if (!string.IsNullOrEmpty(obj.remarks))
                {
                    filelist.remarks = obj.remarks;
                }
                else
                {
                    filelist.remarks = "";
                }

                if (obj.individual_consolidate == "Consolidated")
                {
                    filelist.document_type = dtdoc.Rows[0].Field<string>(0);
                }
                else
                {
                    filelist.document_type = dtdoc.Rows[i].Field<string>(0); //obj.document_type;
                }

                filelist.shipmentid_Guid = (System.Guid)(obj.shipmentid_Guid);
                filelist.CreatedBy = Convert.ToInt32(SessionParam.UserID);
                filelist.individual_consolidate = obj.individual_consolidate;
                var res = _shipmentmodel.Insert_Ship_document(filelist);
                file.SaveAs(fname);
                shipfilelist.Add(new TblShipmentDocument
                {
                    document_type = filelist.document_type,
                    filename = UpdatedFileName,
                    remarks = filelist.remarks
                });
            }
            var ress = JsonConvert.SerializeObject(shipfilelist);
            //return Json(ress, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(ress, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

                //return 0;
            }
            catch (Exception ex)
            {
            return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public FileResult Ship_DcoDownload(string Filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];

            return File(new FileStream(path + "\\" + Filename, FileMode.Open), "multipart/form-data", Filename);
        }


        #endregion

        #region---------Common button -------
        public JsonResult Insert_SaveDarftShipment()
        {
            try
            {
            var shipment1 = Request.Form["shipment"];
            var objHAWB1 = Request.Form["objHAWB"];
            string shipperid = Request.Form["shipperid"]; ;
            string HAWID = Request.Form["HAWID"];
            var obj1 = Request.Form["obj"];


            ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment = JsonConvert.DeserializeObject<ShipmentViewmodel>(shipment1);
            List<ShipmentModel.HAWBDetails> objHAWB = JsonConvert.DeserializeObject<List<ShipmentModel.HAWBDetails>>(objHAWB1);
            List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);
            //Shipment header
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();

            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblShipmentMaster();
            List<ShipmentModel.MultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.MultipleInvoiceviewmodel>();

            string res = "";
            var ship = shipment;
            var commlist = shipment._commodityList;
            shipobj.Is_FTWZ = shipment.Is_FTWZ;
            if (!shipment.Is_FTWZ)
            {
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                shipobj.FTWZ_Guid = Guid.Parse(shipment.FTWZ_Guid);
            }
            if (shipment.FPDid != null && shipment.FPDid != "")
            {
                shipobj.FPDid = Guid.Parse(shipment.FPDid);
            }
            else
            {
                shipobj.FPDid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (shipperid != "")
            {
                shipobj.shipmentid = Guid.Parse(shipperid);
            }
            else
            {
                shipobj.shipmentid = Guid.NewGuid();

            }


            string shipid = Convert.ToString(shipobj.shipmentid);

            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "NEW"

                        });
                    }

                }
            }

            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            //foreach (var item in commlist)
            //{
            //    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            //    {
            //        shipmentcommodityid = Guid.NewGuid(),
            //        commodityid = (System.Guid)(item.CommodityTypeID),
            //        shipmentid = new Guid(shipid),
            //        action = "A"
            //    });
            //}

            //var comdt = _shipmentmodel.CreateDataTable(clist);
            Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
            var milist = shipment.multiple_invoice_list;
            foreach (var item in milist)
            {
                string actionInvoice = "New";
                if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    invoiceNoWithGUID[item.Invoice] = item.shipmentinvoiceid;
                }
                Guid _shipmentinvoiceid = new Guid();
                if (invoiceNoWithGUID.ContainsKey(item.Invoice))
                {
                    _shipmentinvoiceid = invoiceNoWithGUID[item.Invoice];
                    actionInvoice = "Update";
                }
                else
                {
                    _shipmentinvoiceid = Guid.NewGuid();
                    invoiceNoWithGUID[item.Invoice] = _shipmentinvoiceid;
                }
                Guid _shipmentinvoicecommodityid = new Guid();
                string actionCommodity = "New";
                if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    _shipmentinvoicecommodityid = item.shipmentInvocecommodityid;
                    actionCommodity = "Update";
                }
                else
                {
                    _shipmentinvoicecommodityid = Guid.NewGuid();
                }
                multipleInvoiceList.Add(new MultipleInvoiceviewmodel()
                {
                    shipmentinvoiceid = _shipmentinvoiceid,
                    shipmentid = new Guid(shipid),
                    shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                    Invoice = (item.Invoice),
                    InvoiceDate = item.InvoiceDate.Year == 1 ? DateTime.Now : item.InvoiceDate,
                    InvoiceValue = item.InvoiceValue,
                    CommodityType = (System.Guid)(item.CommodityType),
                    quantity = item.quantity,
                    weight = item.weight,
                    InvoiceValue_Unit = (item.InvoiceValue_Unit),
                    CommodityWT_Unit = (item.CommodityWT_Unit),
                    action = actionCommodity,
                    InvoiceDateDisplay = actionInvoice,
                    finnessid = item.finnessid
                });
            }
            var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

            if (!string.IsNullOrEmpty(shipment.shipmenttypeid))
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.billofentry = shipment.billofentry;
            if (!string.IsNullOrEmpty(shipment.pickup_customer_Guid))
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.pickup_site_Guid))
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_customer_guid))
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_site_Guid))
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.origin_site_Guid))
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.destination_site_Guid))
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (!string.IsNullOrEmpty(shipment.carrier_guid))
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.servicetype_Guid))
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.LiabilityCurrency_Guid))
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.netweight_UOM_Guid))
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            //shipobj.modeoftransportid = new Guid(shipment.transportid);
            shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            //shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
            shipobj.invoiceno = shipment.invoiceno;
            //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = shipment.destination_duty_tax;
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;

            DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");

            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.shipmentcontroller_Guid))
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }


            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "NEW";
            shipobj.vesselno = shipment.vesselno;
            shipobj.voyageno = shipment.voyageno;
            if (shipment.hdn_dischargeport_code != null && shipment.hdn_dischargeport_code != "")
            {
                shipobj.seaportid = new Guid(shipment.hdn_dischargeport_code);
            }
            else
            {
                shipobj.seaportid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.netwtinoz = shipment.netweightinoz;
            if (shipment.Netunitinozguid != null && shipment.Netunitinozguid != "")
            {
                shipobj.netwtinozguid = new Guid(shipment.Netunitinozguid);
            }
            else
            {
                shipobj.netwtinozguid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.kgtoozcrate = shipment.kgtoozcrate;
                shipobj.Network_Type = shipment.Network_Type;
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);
                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObjectNew(shipobj, ShipmentColumnOrder);

                //Hwab details

                List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
            if (objHAWB != null && objHAWB.Count != 0)
            {
                foreach (var j in objHAWB)
                {
                    lstHAW.Add(new InsertHAWBDetails()
                    {
                        // hawbid =new Guid(j.hawbid),
                        hawbid = j.hawbid,
                        shipmentid_Guid = new Guid(j.shipmentid_Guid),
                        consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                        hawbno = j.hawbno,
                        commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                        commodity_Guid = new Guid(j.commodity_Guid == null ? "00000000-0000-0000-0000-000000000000" : j.commodity_Guid),
                        netweight = j.netweight,
                        grossweight = j.grossweight,
                        noofpackages = j.noofpackages,
                        contentqty = j.contentqty,
                        action = j.action
                    });


                }
            }
            int statusid = Convert.ToInt32(2);
            var dthwab = _shipmentmodel.CreateDataTable(lstHAW);

            //Packing List 


            var dt_pack = _shipmentmodel.CreateDataTable(obj);

            if (dt_pack != null)
            {
                dt_pack.Columns.Remove("weight_UOM_Guid");
                dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                dt_pack.Columns.Remove("shipment_commodity_id");
                foreach (DataRow dr in dt_pack.Rows)
                {
                    dr["shipmentid_Guid"] = shipperid;
                    dr["hawbid_Guid"] = HAWID;
                }
            }

            //dt_pack.Columns.Remove("dbStatus");

            //TODO: Save the data in database  


            //    List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();


            res = _shipmentmodel.Insert_SaveDarftShipment(dtshipment, multipleInvoicedt, fdt, dthwab, dt_pack, shipperid, HAWID, statusid, null, "");

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Insert_SubmitShipment()
        {
            try
            {
            var shipment1 = Request.Form["shipment"];
            var objHAWB1 = Request.Form["objHAWB"];
            string shipperid = Request.Form["shipperid"]; ;
            string HAWID = Request.Form["HAWID"];
            var obj1 = Request.Form["obj"];
            var weightdifference1 = Request.Form["weightdifference"];
            weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
            decimal weightdifference = Convert.ToDecimal(weightdifference1);
            var weightdifferenceremark = Request.Form["weightdifferenceremark"];
            weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

            ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment = JsonConvert.DeserializeObject<ShipmentViewmodel>(shipment1);
            List<ShipmentModel.HAWBDetails> objHAWB = JsonConvert.DeserializeObject<List<ShipmentModel.HAWBDetails>>(objHAWB1);
            List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);
            //Shipment header
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();


            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblShipmentMaster();
            List<ShipmentModel.MultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.MultipleInvoiceviewmodel>();

            string res = "";
            string shipid = "";
            var ship = shipment;
            var commlist = shipment._commodityList;
            shipobj.Is_FTWZ = shipment.Is_FTWZ;
            if (!shipment.Is_FTWZ)
            {
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                shipobj.FTWZ_Guid = Guid.Parse(shipment.FTWZ_Guid);
            }
            if (shipment.FPDid != null && shipment.FPDid != "")
            {
                shipobj.FPDid = Guid.Parse(shipment.FPDid);
            }
            else
            {
                shipobj.FPDid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if ((shipment.shipmentid) != null)
            {
                shipid = shipment.shipmentid;
                shipobj.shipmentid = new Guid(shipment.shipmentid);
            }
            else
            {
                shipobj.shipmentid = Guid.NewGuid();
            }


            // shipid = Convert.ToString(shipobj.shipmentid);

            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "NEW"

                        });
                    }

                }
            }

            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            //foreach (var item in commlist)
            //{
            //    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            //    {
            //        shipmentcommodityid = Guid.NewGuid(),
            //        commodityid = (System.Guid)(item.CommodityTypeID),
            //        shipmentid = new Guid(shipid),
            //        action = "A"
            //    });
            //}

            //var comdt = _shipmentmodel.CreateDataTable(clist);
            Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
            var milist = shipment.multiple_invoice_list;
            foreach (var item in milist)
            {
                string actionInvoice = "New";
                if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    invoiceNoWithGUID[item.Invoice] = item.shipmentinvoiceid;
                }
                Guid _shipmentinvoiceid = new Guid();
                if (invoiceNoWithGUID.ContainsKey(item.Invoice))
                {
                    _shipmentinvoiceid = invoiceNoWithGUID[item.Invoice];
                    actionInvoice = "Update";
                }
                else
                {
                    _shipmentinvoiceid = Guid.NewGuid();
                    invoiceNoWithGUID[item.Invoice] = _shipmentinvoiceid;
                }
                Guid _shipmentinvoicecommodityid = new Guid();
                string actionCommodity = "New";
                if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    _shipmentinvoicecommodityid = item.shipmentInvocecommodityid;
                    actionCommodity = "Update";
                }
                else
                {
                    _shipmentinvoicecommodityid = Guid.NewGuid();
                }
                multipleInvoiceList.Add(new MultipleInvoiceviewmodel()
                {
                    shipmentinvoiceid = _shipmentinvoiceid,
                    shipmentid = new Guid(shipid),
                    shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                    Invoice = (item.Invoice),
                    InvoiceDate = item.InvoiceDate.Year == 1 ? DateTime.Now : item.InvoiceDate,
                    InvoiceValue = item.InvoiceValue,
                    CommodityType = (System.Guid)(item.CommodityType),
                    quantity = item.quantity,
                    weight = item.weight,
                    InvoiceValue_Unit = (item.InvoiceValue_Unit),
                    CommodityWT_Unit = (item.CommodityWT_Unit),
                    action = actionCommodity,
                    InvoiceDateDisplay = actionInvoice,
                    finnessid = (item.finnessid)
                });
            }
            var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

            if (!string.IsNullOrEmpty(shipment.shipmenttypeid))
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.billofentry = shipment.billofentry;
            if (!string.IsNullOrEmpty(shipment.pickup_customer_Guid))
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.pickup_site_Guid))
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_customer_guid))
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_site_Guid))
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.origin_site_Guid))
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.destination_site_Guid))
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (!string.IsNullOrEmpty(shipment.carrier_guid))
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.servicetype_Guid))
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.LiabilityCurrency_Guid))
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            //shipobj.modeoftransportid = new Guid(shipment.transportid);
            shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            //shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
            shipobj.invoiceno = shipment.invoiceno;
            //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = shipment.destination_duty_tax;
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;

            DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");

            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.shipmentcontroller_Guid))
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.netweight_UOM_Guid))
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "NEW";
            shipobj.vesselno = shipment.vesselno;
            shipobj.voyageno = shipment.voyageno;
            if (shipment.hdn_dischargeport_code != null && shipment.hdn_dischargeport_code != "")
            {
                shipobj.seaportid = new Guid(shipment.hdn_dischargeport_code);
            }
            else
            {
                shipobj.seaportid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.netwtinoz = shipment.netweightinoz;
            if (shipment.Netunitinozguid != null && shipment.Netunitinozguid != "")
            {
                shipobj.netwtinozguid = new Guid(shipment.Netunitinozguid);
            }
            else
            {
                shipobj.netwtinozguid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.kgtoozcrate = shipment.kgtoozcrate;
                shipobj.Network_Type = shipment.Network_Type;
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);
                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObjectNew(shipobj, ShipmentColumnOrder);

                //Hwab details

                List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
            if (objHAWB != null)
            {

                foreach (var j in objHAWB)
                {
                    lstHAW.Add(new InsertHAWBDetails()
                    {
                        // hawbid =new Guid(j.hawbid),
                        hawbid = j.hawbid,
                        shipmentid_Guid = new Guid(j.shipmentid_Guid),
                        consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                        hawbno = j.hawbno,
                        commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                        commodity_Guid = new Guid(j.commodity_Guid == null ? "00000000-0000-0000-0000-000000000000" : j.commodity_Guid),
                        netweight = j.netweight,
                        grossweight = j.grossweight,
                        noofpackages = j.noofpackages,
                        contentqty = j.contentqty,
                        action = j.action
                    });


                }
            }
            int statusid = Convert.ToInt32(3);
            var dthwab = _shipmentmodel.CreateDataTable(lstHAW);

            //Packing List 


            var dt_pack = _shipmentmodel.CreateDataTable(obj);
            if (dt_pack != null)
            {

                dt_pack.Columns.Remove("weight_UOM_Guid");
                dt_pack.Columns.Remove("shipment_commodity_id");
                dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                foreach (DataRow dr in dt_pack.Rows)
                {
                    dr["shipmentid_Guid"] = shipperid;
                    dr["hawbid_Guid"] = HAWID;
                }
            }

            //dt_pack.Columns.Remove("dbStatus");

            //TODO: Save the data in database  


            //    List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();



            res = _shipmentmodel.Insert_SaveDarftShipment(dtshipment, multipleInvoicedt, fdt, dthwab, dt_pack, shipid, HAWID, statusid, weightdifference, weightdifferenceremark);

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Insert_SubmitAndApprovedShipment()
        {
            try
            {
            var shipment1 = Request.Form["shipment"];
            var objHAWB1 = Request.Form["objHAWB"];
            string shipperid = Request.Form["shipperid"]; ;
            string HAWID = Request.Form["HAWID"];
            var obj1 = Request.Form["obj"];
            var weightdifference1 = Request.Form["weightdifference"];
            weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
            decimal weightdifference = Convert.ToDecimal(weightdifference1);
            var weightdifferenceremark = Request.Form["weightdifferenceremark"];
            weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

            ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment = JsonConvert.DeserializeObject<ShipmentViewmodel>(shipment1);
            List<ShipmentModel.HAWBDetails> objHAWB = JsonConvert.DeserializeObject<List<ShipmentModel.HAWBDetails>>(objHAWB1);
            List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);

            //Shipment header
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();

            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblShipmentMaster();
            List<ShipmentModel.MultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.MultipleInvoiceviewmodel>();


            string res = "";
            string shipid = "";
            var ship = shipment;
            var commlist = shipment._commodityList;

            shipobj.Is_FTWZ = shipment.Is_FTWZ;
            if (!shipment.Is_FTWZ)
            {
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                shipobj.FTWZ_Guid = Guid.Parse(shipment.FTWZ_Guid);
            }
            if (shipment.FPDid != null && shipment.FPDid != "")
            {
                shipobj.FPDid = Guid.Parse(shipment.FPDid);
            }
            else
            {
                shipobj.FPDid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if ((shipment.shipmentid) != null)
            {
                shipid = shipment.shipmentid;
                shipobj.shipmentid = new Guid(shipment.shipmentid);
            }
            else
            {
                shipobj.shipmentid = new Guid(shipment.shipmentid);
            }


            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "NEW"

                        });
                    }

                }
            }

            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            //foreach (var item in commlist)
            //{
            //    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            //    {
            //        shipmentcommodityid = Guid.NewGuid(),
            //        commodityid = (System.Guid)(item.CommodityTypeID),
            //        shipmentid = new Guid(shipid),
            //        action = "A"
            //    });
            //}

            //var comdt = _shipmentmodel.CreateDataTable(clist);
            Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
            var milist = shipment.multiple_invoice_list;
            foreach (var item in milist)
            {
                string actionInvoice = "New";
                if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    invoiceNoWithGUID[item.Invoice] = item.shipmentinvoiceid;
                }
                Guid _shipmentinvoiceid = new Guid();
                if (invoiceNoWithGUID.ContainsKey(item.Invoice))
                {
                    _shipmentinvoiceid = invoiceNoWithGUID[item.Invoice];
                    actionInvoice = "Update";
                }
                else
                {
                    _shipmentinvoiceid = Guid.NewGuid();
                    invoiceNoWithGUID[item.Invoice] = _shipmentinvoiceid;
                }
                Guid _shipmentinvoicecommodityid = new Guid();
                string actionCommodity = "New";
                if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    _shipmentinvoicecommodityid = item.shipmentInvocecommodityid;
                    actionCommodity = "Update";
                }
                else
                {
                    _shipmentinvoicecommodityid = Guid.NewGuid();
                }
                multipleInvoiceList.Add(new MultipleInvoiceviewmodel()
                {
                    shipmentinvoiceid = _shipmentinvoiceid,
                    shipmentid = new Guid(shipid),
                    shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                    Invoice = (item.Invoice),
                    InvoiceDate = item.InvoiceDate.Year == 1 ? DateTime.Now : item.InvoiceDate,
                    InvoiceValue = item.InvoiceValue,
                    CommodityType = (System.Guid)(item.CommodityType),
                    quantity = item.quantity,
                    weight = item.weight,
                    InvoiceValue_Unit = (item.InvoiceValue_Unit),
                    CommodityWT_Unit = (item.CommodityWT_Unit),
                    action = actionCommodity,
                    InvoiceDateDisplay = actionInvoice,
                    finnessid = (item.finnessid)
                });
            }
            var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

            if (!string.IsNullOrEmpty(shipment.shipmenttypeid))
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.billofentry = shipment.billofentry;
            if (!string.IsNullOrEmpty(shipment.pickup_customer_Guid))
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.pickup_site_Guid))
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_customer_guid))
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_site_Guid))
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.origin_site_Guid))
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.destination_site_Guid))
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (!string.IsNullOrEmpty(shipment.carrier_guid))
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.servicetype_Guid))
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.LiabilityCurrency_Guid))
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.netweight_UOM_Guid))
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            //shipobj.modeoftransportid = new Guid(shipment.transportid);
            shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            //shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
            shipobj.invoiceno = shipment.invoiceno;
            //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = shipment.destination_duty_tax;
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;

            DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");

            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.shipmentcontroller_Guid))
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }


            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "NEW";
            shipobj.vesselno = shipment.vesselno;
            shipobj.voyageno = shipment.voyageno;
            if (shipment.hdn_dischargeport_code != null && shipment.hdn_dischargeport_code != "")
            {
                shipobj.seaportid = new Guid(shipment.hdn_dischargeport_code);
            }
            else
            {
                shipobj.seaportid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.netwtinoz = shipment.netweightinoz;
            if (shipment.Netunitinozguid != null && shipment.Netunitinozguid != "")
            {
                shipobj.netwtinozguid = new Guid(shipment.Netunitinozguid);
            }
            else
            {
                shipobj.netwtinozguid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.kgtoozcrate = shipment.kgtoozcrate;
                shipobj.Network_Type = shipment.Network_Type;
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);

                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObjectNew(shipobj, ShipmentColumnOrder);

                //Hwab details

                List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
            if (objHAWB != null)
            {

                foreach (var j in objHAWB)
                {
                    lstHAW.Add(new InsertHAWBDetails()
                    {
                        // hawbid =new Guid(j.hawbid),
                        hawbid = j.hawbid,
                        shipmentid_Guid = new Guid(j.shipmentid_Guid),
                        consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                        hawbno = j.hawbno,
                        commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                        commodity_Guid = new Guid(j.commodity_Guid == null ? "00000000-0000-0000-0000-000000000000" : j.commodity_Guid),
                        netweight = j.netweight,
                        grossweight = j.grossweight,
                        noofpackages = j.noofpackages,
                        contentqty = j.contentqty,
                        action = j.action
                    });


                }
            }
            int statusid = Convert.ToInt32(4);
            var dthwab = _shipmentmodel.CreateDataTable(lstHAW);

            //Packing List 


            var dt_pack = _shipmentmodel.CreateDataTable(obj);
            if (dt_pack != null)
            {

                dt_pack.Columns.Remove("weight_UOM_Guid");
                dt_pack.Columns.Remove("shipment_commodity_id");
                dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                foreach (DataRow dr in dt_pack.Rows)
                {
                    dr["shipmentid_Guid"] = shipperid;
                    dr["hawbid_Guid"] = HAWID;
                }
            }
            //dt_pack.Columns.Remove("dbStatus");

            //TODO: Save the data in database  


            //    List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();


            res = _shipmentmodel.Insert_SaveDarftShipment(dtshipment, multipleInvoicedt, fdt, dthwab, dt_pack, shipid, HAWID, statusid, weightdifference, weightdifferenceremark);

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Insert_ApprovedShipment()
        {
            try
            {
            var shipment1 = Request.Form["shipment"];
            var objHAWB1 = Request.Form["objHAWB"];
            string shipperid = Request.Form["shipperid"]; ;
            string HAWID = Request.Form["HAWID"];
            var obj1 = Request.Form["obj"];
            var weightdifference1 = Request.Form["weightdifference"];
            weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
            decimal weightdifference = Convert.ToDecimal(weightdifference1);
            var weightdifferenceremark = Request.Form["weightdifferenceremark"];
            weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

            ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment = JsonConvert.DeserializeObject<ShipmentViewmodel>(shipment1);
            List<ShipmentModel.HAWBDetails> objHAWB = JsonConvert.DeserializeObject<List<ShipmentModel.HAWBDetails>>(objHAWB1);
            List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);

            //Shipment header
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();

            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblShipmentMaster();
            List<ShipmentModel.MultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.MultipleInvoiceviewmodel>();

            string res = "";
            var ship = shipment;
            var commlist = shipment._commodityList;

            shipobj.shipmentid = Guid.NewGuid();

            string shipid = Convert.ToString(shipobj.shipmentid);

            shipobj.Is_FTWZ = shipment.Is_FTWZ;
            if (!shipment.Is_FTWZ)
            {
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                shipobj.FTWZ_Guid = Guid.Parse(shipment.FTWZ_Guid);
            }
            if (shipment.FPDid != null && shipment.FPDid != "")
            {
                shipobj.FPDid = Guid.Parse(shipment.FPDid);
            }
            else
            {
                shipobj.FPDid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if ((shipment.shipmentid) != null)
            {
                shipid = shipment.shipmentid;
                shipobj.shipmentid = new Guid(shipment.shipmentid);
            }
            else
            {
                shipobj.shipmentid = Guid.NewGuid();
            }

            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "NEW"

                        });
                    }

                }
            }

            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            //foreach (var item in commlist)
            //{
            //    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
            //    {
            //        shipmentcommodityid = Guid.NewGuid(),
            //        commodityid = (System.Guid)(item.CommodityTypeID),
            //        shipmentid = new Guid(shipid),
            //        action = "A"
            //    });
            //}

            //var comdt = _shipmentmodel.CreateDataTable(clist);
            Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
            var milist = shipment.multiple_invoice_list;
            foreach (var item in milist)
            {
                string actionInvoice = "New";
                if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    invoiceNoWithGUID[item.Invoice] = item.shipmentinvoiceid;
                }
                Guid _shipmentinvoiceid = new Guid();
                if (invoiceNoWithGUID.ContainsKey(item.Invoice))
                {
                    _shipmentinvoiceid = invoiceNoWithGUID[item.Invoice];
                    actionInvoice = "Update";
                }
                else
                {
                    _shipmentinvoiceid = Guid.NewGuid();
                    invoiceNoWithGUID[item.Invoice] = _shipmentinvoiceid;
                }
                Guid _shipmentinvoicecommodityid = new Guid();
                string actionCommodity = "New";
                if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                {
                    _shipmentinvoicecommodityid = item.shipmentInvocecommodityid;
                    actionCommodity = "Update";
                }
                else
                {
                    _shipmentinvoicecommodityid = Guid.NewGuid();
                }
                multipleInvoiceList.Add(new MultipleInvoiceviewmodel()
                {
                    shipmentinvoiceid = _shipmentinvoiceid,
                    shipmentid = new Guid(shipid),
                    shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                    Invoice = (item.Invoice),
                    InvoiceDate = item.InvoiceDate.Year == 1 ? DateTime.Now : item.InvoiceDate,
                    InvoiceValue = item.InvoiceValue,
                    CommodityType = (System.Guid)(item.CommodityType),
                    quantity = item.quantity,
                    weight = item.weight,
                    InvoiceValue_Unit = (item.InvoiceValue_Unit),
                    CommodityWT_Unit = (item.CommodityWT_Unit),
                    action = actionCommodity,
                    InvoiceDateDisplay = actionInvoice,
                    finnessid = (item.finnessid)
                });
            }
            var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

            if (!string.IsNullOrEmpty(shipment.shipmenttypeid))
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.billofentry = shipment.billofentry;
            if (!string.IsNullOrEmpty(shipment.pickup_customer_Guid))
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.pickup_site_Guid))
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_customer_guid))
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_site_Guid))
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.origin_site_Guid))
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.destination_site_Guid))
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (!string.IsNullOrEmpty(shipment.carrier_guid))
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.servicetype_Guid))
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.LiabilityCurrency_Guid))
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.netweight_UOM_Guid))
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            //shipobj.modeoftransportid = new Guid(shipment.transportid);
            shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            //shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
            shipobj.invoiceno = shipment.invoiceno;
            //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = shipment.destination_duty_tax;
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;

            DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");

            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.shipmentcontroller_Guid))
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }


            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue; //Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "NEW";
            shipobj.vesselno = shipment.vesselno;
            shipobj.voyageno = shipment.voyageno;
            if (shipment.hdn_dischargeport_code != null && shipment.hdn_dischargeport_code != "")
            {
                shipobj.seaportid = new Guid(shipment.hdn_dischargeport_code);
            }
            else
            {
                shipobj.seaportid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.netwtinoz = shipment.netweightinoz;
            if (shipment.Netunitinozguid != null && shipment.Netunitinozguid != "")
            {
                shipobj.netwtinozguid = new Guid(shipment.Netunitinozguid);
            }
            else
            {
                shipobj.netwtinozguid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            shipobj.kgtoozcrate = shipment.kgtoozcrate;
                shipobj.Network_Type = shipment.Network_Type;
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);
                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObjectNew(shipobj, ShipmentColumnOrder);

                //Hwab details

                List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
            if (objHAWB != null)
            {

                foreach (var j in objHAWB)
                {
                    lstHAW.Add(new InsertHAWBDetails()
                    {
                        // hawbid =new Guid(j.hawbid),
                        hawbid = j.hawbid,
                        shipmentid_Guid = new Guid(j.shipmentid_Guid),
                        consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                        hawbno = j.hawbno,
                        commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                        commodity_Guid = new Guid(j.commodity_Guid == null ? "00000000-0000-0000-0000-000000000000" : j.commodity_Guid),
                        netweight = j.netweight,
                        grossweight = j.grossweight,
                        noofpackages = j.noofpackages,
                        contentqty = j.contentqty,
                        action = j.action
                    });


                }
            }
            int statusid = Convert.ToInt32(4);
            var dthwab = _shipmentmodel.CreateDataTable(lstHAW);

            //Packing List 


            var dt_pack = _shipmentmodel.CreateDataTable(obj);
            if (dt_pack != null)
            {

                dt_pack.Columns.Remove("weight_UOM_Guid");
                dt_pack.Columns.Remove("shipment_commodity_id");
                dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                foreach (DataRow dr in dt_pack.Rows)
                {
                    dr["shipmentid_Guid"] = shipperid;
                    dr["hawbid_Guid"] = HAWID;
                }
            }
            //dt_pack.Columns.Remove("dbStatus");

            //TODO: Save the data in database  


            //    List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();


            res = _shipmentmodel.Insert_SaveDarftShipment(dtshipment, multipleInvoicedt, fdt, dthwab, dt_pack, shipid, HAWID, statusid, weightdifference, weightdifferenceremark);

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region---------Out Bound Common button -------
        public JsonResult Insert_SaveDarftOutBoundShipment()
        {
            try
            {
            var shipment1 = Request.Form["shipment"];
            var objHAWB1 = Request.Form["objHAWB"];
            string shipperid = Request.Form["shipperid"];
            string HAWID = Request.Form["HAWID"];
            var obj1 = Request.Form["obj"];
            string original_shipment_Guid1 = Request.Form["original_shipment_Guid"];
            string parent_shipment_Guid1 = Request.Form["parent_shipment_Guid"];
            string shipmentCode = Request.Form["shipmentCode"];
            string shipmentMode = Request.Form["shipmentMode"];
            string outboundshipment_Guid1 = Request.Form["outboundshipment_Guid"];
            var outBoundshipmentInvoiceList = Request.Form["outBoundshipmentInvoiceList"];
                string DOTNo = Request.Form["DOTNo"];
            var weightdifference1 = Request.Form["weightdifference"];
            weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
            decimal weightdifference = Convert.ToDecimal(weightdifference1);
            var weightdifferenceremark = Request.Form["weightdifferenceremark"];
            weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

            Guid outboundshipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            if (!string.IsNullOrEmpty(outboundshipment_Guid1))
            {
                outboundshipment_Guid = Guid.Parse(outboundshipment_Guid1);
            }
            else
            {
                outboundshipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            Guid original_shipment_Guid = Guid.Parse(original_shipment_Guid1);
            Guid parent_shipment_Guid = Guid.Parse(parent_shipment_Guid1);

            ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment = JsonConvert.DeserializeObject<ShipmentViewmodel>(shipment1);
            List<ShipmentModel.HAWBDetails> objHAWB = JsonConvert.DeserializeObject<List<ShipmentModel.HAWBDetails>>(objHAWB1);
            List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);
            //Shipment header
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();

            DataTable flightdte = new DataTable();
            List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
            List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
            ShipmentModel.ShipDetailModel.TblOutBoundShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblOutBoundShipmentMaster();
            List<MultipleInboundForOutboundViewModel> multipleInboundForOutboundList = JsonConvert.DeserializeObject<List<MultipleInboundForOutboundViewModel>>(outBoundshipmentInvoiceList);
            string res = "";
            var ship = shipment;
            var commlist = shipment._commodityList;

            //if (shipperid != "")
            //{
            //    shipobj.shipmentid = Guid.Parse(shipperid);
            //}
            //else
            //{
            //    shipobj.shipmentid = Guid.NewGuid();

            //}



            shipobj.shipmentid = Guid.NewGuid();
            shipobj.branchid = shipment.branchid;

            string shipid = Convert.ToString(shipobj.shipmentid);

            if (!string.IsNullOrEmpty(shipment.flightguid))
            {
                string st = shipment.flightguid.ToString();
                string[] ft = st.Split(' ');
                foreach (string wd in ft)
                {
                    if (wd != "")
                    {
                        flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                        {
                            Guid = Guid.NewGuid(),
                            shipmentid_Guid = new Guid(shipid),
                            flight_Guid = wd,
                            action = "NEW"

                        });
                    }

                }
            }


            List<ShipmentInvoiceDetailViewModel> ShipmentInvoicelist = new List<ShipmentInvoiceDetailViewModel>();
            ///Rahul
            if (outboundshipment_Guid1 != "00000000-0000-0000-0000-000000000000" && outboundshipment_Guid1 != "")
            {
                //Edit
                //var invoiceGuid = Guid.NewGuid();

                for (int i = 0; i < multipleInboundForOutboundList.Count(); i++)
                {
                    ShipmentInvoiceDetailViewModel model = new ShipmentInvoiceDetailViewModel();
                    if (multipleInboundForOutboundList[i].IOMapping != new Guid("00000000-0000-0000-0000-000000000000"))
                    {
                        // model.shipmentinvoiceid = invoiceGuid;
                        //model.shipmentid =new Guid(outboundshipment_Guid1);
                        model.Invoice = shipment.invoiceno;
                        model.shipmentinvoiceid = multipleInboundForOutboundList[i].OutBoundInvoiceId;
                        if (ShipmentInvoicelist.Select(m => m.CommodityType).Contains(multipleInboundForOutboundList[i].commoditytypeid))
                        {
                            for (int j = 0; j < ShipmentInvoicelist.Count(); j++)
                            {
                                if (ShipmentInvoicelist[j].CommodityType == multipleInboundForOutboundList[i].commoditytypeid)
                                {
                                    ShipmentInvoicelist[j].quantity = ShipmentInvoicelist[j].quantity + multipleInboundForOutboundList[i].SelectedQuantity;
                                    ShipmentInvoicelist[j].weight = ShipmentInvoicelist[j].weight + multipleInboundForOutboundList[i].SelectedWeight;
                                }
                            }

                            model.shipmentInvocecommodityid = multipleInboundForOutboundList[i].OutBoundInvoiceCommodityId;
                            model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                            model.weight = multipleInboundForOutboundList[i].SelectedWeight;
                            model.InvoiceValue = 0;
                            model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityTypeDisplay = "";
                            model.shipmentid = new Guid(outboundshipment_Guid1); // multipleInboundForOutboundList[i].ShipmentGuid;
                            model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.InvoiceDate = DateTime.Now;
                            model.action = "Update";
                            ShipmentInvoicelist.Add(model);
                        }
                        else
                        {
                            if (multipleInboundForOutboundList[i].OutBoundInvoiceCommodityId != new Guid("00000000-0000-0000-0000-000000000000"))
                            {
                                model.shipmentInvocecommodityid = multipleInboundForOutboundList[i].OutBoundInvoiceCommodityId;
                                model.action = "Update";
                            }
                            else
                            {
                                model.shipmentInvocecommodityid = Guid.NewGuid();
                                model.action = "New";
                            }
                            model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                            model.weight = multipleInboundForOutboundList[i].SelectedWeight;
                            model.InvoiceValue = 0;
                            model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityTypeDisplay = "";
                            model.shipmentid = new Guid(outboundshipment_Guid1); // multipleInboundForOutboundList[i].ShipmentGuid;
                            model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.InvoiceDate = DateTime.Now;

                            ShipmentInvoicelist.Add(model);
                        }

                    }
                }
                //For New Record in edit mode
                for (int i = 0; i < multipleInboundForOutboundList.Count(); i++)
                {
                    ShipmentInvoiceDetailViewModel model = new ShipmentInvoiceDetailViewModel();
                    if (multipleInboundForOutboundList[i].IOMapping == new Guid("00000000-0000-0000-0000-000000000000"))
                    {
                        // model.shipmentinvoiceid = invoiceGuid;
                        //model.shipmentid =new Guid(outboundshipment_Guid1);
                        model.Invoice = shipment.invoiceno;
                        model.shipmentinvoiceid = multipleInboundForOutboundList[i].OutBoundInvoiceId;
                        if (ShipmentInvoicelist.Select(m => m.CommodityType).Contains(multipleInboundForOutboundList[i].commoditytypeid))
                        {
                            for (int j = 0; j < ShipmentInvoicelist.Count(); j++)
                            {
                                if (ShipmentInvoicelist[j].CommodityType == multipleInboundForOutboundList[i].commoditytypeid)
                                {
                                    ShipmentInvoicelist[j].quantity = ShipmentInvoicelist[j].quantity + multipleInboundForOutboundList[i].SelectedQuantity;
                                    ShipmentInvoicelist[j].weight = ShipmentInvoicelist[j].weight + multipleInboundForOutboundList[i].SelectedWeight;
                                }
                            }

                        }
                        else
                        {
                            model.shipmentInvocecommodityid = Guid.NewGuid();
                            model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                            model.weight = multipleInboundForOutboundList[i].SelectedWeight;

                            model.InvoiceValue = 0;
                            model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityTypeDisplay = "";
                            model.shipmentid = new Guid(outboundshipment_Guid1); // multipleInboundForOutboundList[i].ShipmentGuid;
                            model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.InvoiceDate = DateTime.Now;
                            model.action = "New";
                            ShipmentInvoicelist.Add(model);
                        }

                    }
                }
            }
            else
            {
                //Add
                var invoiceGuid = Guid.NewGuid();

                for (int i = 0; i < multipleInboundForOutboundList.Count(); i++)
                {

                    ShipmentInvoiceDetailViewModel model = new ShipmentInvoiceDetailViewModel();
                    model.shipmentinvoiceid = invoiceGuid;
                    //model.shipmentid =new Guid(outboundshipment_Guid1);
                    model.Invoice = shipment.invoiceno;
                    if (i == 0)
                    {
                        model.InvoiceDateDisplay = "New";
                    }
                    if (ShipmentInvoicelist.Select(m => m.CommodityType).Contains(multipleInboundForOutboundList[i].commoditytypeid))
                    {
                        for (int j = 0; j < ShipmentInvoicelist.Count(); j++)
                        {
                            if (ShipmentInvoicelist[j].CommodityType == multipleInboundForOutboundList[i].commoditytypeid)
                            {
                                ShipmentInvoicelist[j].quantity = ShipmentInvoicelist[j].quantity + multipleInboundForOutboundList[i].SelectedQuantity;
                                ShipmentInvoicelist[j].weight = ShipmentInvoicelist[j].weight + multipleInboundForOutboundList[i].SelectedWeight;
                            }
                        }

                    }
                    else
                    {
                        model.shipmentInvocecommodityid = Guid.NewGuid();
                        model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                        model.weight = multipleInboundForOutboundList[i].SelectedWeight;

                        model.InvoiceValue = 0;
                        model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                        model.CommodityTypeDisplay = "";
                        model.shipmentid = new Guid(shipid); // multipleInboundForOutboundList[i].ShipmentGuid;
                        model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                        model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                        model.InvoiceDate = DateTime.Now;
                        model.action = "New";
                        ShipmentInvoicelist.Add(model);
                    }


                }
            }
            //Mapping
            List<MultipleInboundForOutboundViewModel> multipleInboundobj = new List<MultipleInboundForOutboundViewModel>();
            if (outboundshipment_Guid1 != "00000000-0000-0000-0000-000000000000" && outboundshipment_Guid1 != "")
            {
                //Edit
                foreach (var item in multipleInboundForOutboundList)
                {
                    MultipleInboundForOutboundViewModel model = new MultipleInboundForOutboundViewModel();
                    if (item.IOMapping == new Guid("00000000-0000-0000-0000-000000000000"))
                    {
                        model = item;
                        model.outbound_inbound_invoice_mapping_guid = Guid.NewGuid();
                        model.OutboundShipmentGuid = new Guid(outboundshipment_Guid1);
                        multipleInboundobj.Add(model);
                    }
                    else
                    {
                        model = item;
                        model.OutboundShipmentGuid = new Guid(outboundshipment_Guid1);
                        multipleInboundobj.Add(model);
                    }

                }
                TempData["OutboundShipmentGuid"] = new Guid(outboundshipment_Guid1);
                Session["OutboundShipmentGuid"] = new Guid(outboundshipment_Guid1);
            }
            else
            {
                //Add  
                foreach (var item in multipleInboundForOutboundList)
                {
                    MultipleInboundForOutboundViewModel model = new MultipleInboundForOutboundViewModel();
                    model = item;
                    model.outbound_inbound_invoice_mapping_guid = Guid.NewGuid();
                    model.OutboundShipmentGuid = new Guid(shipid);
                    multipleInboundobj.Add(model);
                }
                TempData["OutboundShipmentGuid"] = new Guid(shipid);
                Session["OutboundShipmentGuid"] = new Guid(shipid);
            }


            var multipleInboundDatatable = _shipmentmodel.CreateDataTable(multipleInboundobj);
            var ShipmentInvoicelistDatatable = _shipmentmodel.CreateDataTable(ShipmentInvoicelist);


            var fdt = _shipmentmodel.CreateDataTable(flightlist);

            if (commlist != null)
            {
                foreach (var item in commlist)
                {
                    clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
                    {
                        shipmentcommodityid = Guid.NewGuid(),
                        commodityid = (System.Guid)(item.CommodityTypeID),
                        shipmentid = new Guid(shipid),
                        action = "A"
                    });
                }
            }

            var comdt = _shipmentmodel.CreateDataTable(clist);
            if (!string.IsNullOrEmpty(shipment.shipmenttypeid))
            {
                shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
            }
            else
            {
                shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
            {
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
            }
            else
            {
                shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
            {
                shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
            }
            else
            {
                shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            shipobj.billofentry = shipment.billofentry;
            if (!string.IsNullOrEmpty(shipment.pickup_customer_Guid))
            {
                shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
            }
            else
            {
                shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.pickup_site_Guid))
            {
                shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
            }
            else
            {
                shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_customer_guid))
            {
                shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
            }
            else
            {
                shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.delivery_site_Guid))
            {
                shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
            }
            else
            {
                shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.origin_site_Guid))
            {
                shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
            }
            else
            {
                shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.destination_site_Guid))
            {
                shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
            }
            else
            {
                shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }


            //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

            //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


            shipobj.mawbno = shipment.mawbno;
            if (!string.IsNullOrEmpty(shipment.carrier_guid))
            {
                shipobj.carrier_guid = new Guid(shipment.carrier_guid);
            }
            else
            {
                shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (!string.IsNullOrEmpty(shipment.servicetype_Guid))
            {
                shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
            }
            else
            {
                shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.LiabilityCurrency_Guid))
            {
                shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
            }
            else
            {
                shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
            {
                shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
            }
            else
            {
                shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
            {
                shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
            }
            else
            {
                shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
            {
                shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
            }
            else
            {
                shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.netweight_UOM_Guid))
            {
                shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
            }
            else
            {
                shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            //shipobj.modeoftransportid = new Guid(shipment.transportid);
            if (shipment.modeoftransportid != null)
            {
                shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
            }
            //shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
            shipobj.invoiceno = shipment.invoiceno;
            //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
            //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
            shipobj.trackingno = shipment.trackingno;
            shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
            shipobj.brinksliablity = shipment.brinksliablity;
            shipobj.netweight = Convert.ToDecimal(shipment.netweight);
            shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
            shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
            shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
            shipobj.destination_duty_tax = Convert.ToInt32(shipment.destination_duty_tax);
            shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
            shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
            shipobj.chaname = shipment.chaname;
            shipobj.remarks = shipment.remarks;
            shipobj.ispackinglistrequired = shipment.CONODNotifications;
            shipobj.statusid = shipment.statusid;
                //shipobj.DOTNo = shipment.DOTNo;
            if (!string.IsNullOrEmpty(shipment.executiondate))
            {
                DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.executiondate = "";
            }


            if (!string.IsNullOrEmpty(shipment.invoice_date))
            {
                DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
            }
            else
            {
                shipobj.invoicedate = "";
            }

            if (!string.IsNullOrEmpty(shipment.schedule_arrival_date))
            {
                DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");
            }
            else
            {
                shipobj.schedule_arrival_date = "";
            }

            //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
            //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
            if (shipment.commoditygroup_Guid != null)
            {
                shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
            }
            else
            {
                shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(shipment.shipmentcontroller_Guid))
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
            }
            else
            {
                shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }


            shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
            shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
            shipobj.hawbno = "12345";
            shipobj.action = "NEW";
            shipobj.Is_FTWZ = true;
            //shipobj.FTWZ_Guid = Guid.NewGuid();
            shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            shipobj.InBound_OutBound = "Out Bound";
            shipobj.out_bound_type = shipment.out_bound_type;
            shipobj.packing_list = shipment.packing_list;

            if (!string.IsNullOrEmpty(shipment.country_Guid))
            {
                shipobj.country_Guid = Convert.ToString(shipment.country_Guid);
            }
            else
            {
                shipobj.country_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
            }
            //JavaScriptSerializer js = new JavaScriptSerializer();
            //string shipjson = js.Serialize(shipobj);
            DataTable dtshipment = new DataTable();
            //dtshipment = ConvertJsonToDatatable(shipjson);
            dtshipment = CreateDataTableFromObject(shipobj);

            //Hwab details

            List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
            if (objHAWB != null && objHAWB.Count != 0)
            {
                foreach (var j in objHAWB)
                {
                    lstHAW.Add(new InsertHAWBDetails()
                    {
                        // hawbid =new Guid(j.hawbid),
                        hawbid = j.hawbid,
                        shipmentid_Guid = new Guid(j.shipmentid_Guid),
                        consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                        hawbno = j.hawbno,
                        commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                        commodity_Guid = new Guid(j.commodity_Guid),
                        netweight = j.netweight,
                        grossweight = j.grossweight,
                        noofpackages = j.noofpackages,
                        contentqty = j.contentqty,
                        action = j.action
                    });


                }
            }
            //int statusid = Convert.ToInt32(2);
            int statusid = Convert.ToInt32(shipment.statusid);
            var dthwab = _shipmentmodel.CreateDataTable(lstHAW);

            //Packing List 


            var dt_pack = _shipmentmodel.CreateDataTable(obj);

            if (dt_pack != null)
            {
                dt_pack.Columns.Remove("weight_UOM_Guid");
                dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                foreach (DataRow dr in dt_pack.Rows)
                {
                    dr["shipmentid_Guid"] = shipperid;
                    dr["hawbid_Guid"] = HAWID;
                }
            }

            //dt_pack.Columns.Remove("dbStatus");

            //TODO: Save the data in database  


            //    List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();
            //Test purpose
            //          shipment.tolocation_Guid = new Guid("00000000 - 0000 - 0000 - 0000 - 000000000000");
            res = _shipmentmodel.Insert_SaveDarftOutBoundShipment(dtshipment, comdt, fdt, dthwab, dt_pack, shipperid, HAWID, statusid, shipobj.shipmentid, shipobj.FTWZ_Guid, shipobj.out_bound_type, shipobj.packing_list, shipobj.country_Guid, shipment.tolocation_Guid, shipobj.branchid, original_shipment_Guid, parent_shipment_Guid, shipmentCode, shipmentMode, outboundshipment_Guid, multipleInboundDatatable, ShipmentInvoicelistDatatable, weightdifference, weightdifferenceremark);

            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
        public ActionResult selectedShipmentOfIO(string[] shipmentIdList, [DataSourceRequest] DataSourceRequest request)
        {
            //Session["OutboundShipmentGuid"] = null;
            var branchid = SessionParam.User_BranchIDs;//get from session
            var Customer_Group_Guid = Session["Customer_Group_Guid"];
            List<ShipmentForOutBound> list = new List<ShipmentForOutBound>();
            for (int i = 0; i < shipmentIdList.Length; i++)
            {
                var resp = _deliverymodel.getInBoundBoundShipmentForOutBound(branchid, Customer_Group_Guid.ToString()).Where(c => c.shipmentid_Guid == new Guid(shipmentIdList[i]));
                list.Add(resp.FirstOrDefault());
            }


            return Json(list.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #region /*--status tracker code--*/
        public ActionResult StatusTracker(int shipmentID)
        {
            return View();
        }

        #endregion


        public JsonResult GetShipment_Count(string statusearch, string mawbno)
        {
            var data = _shipmentmodel.Search_ShipmetStatus("3", mawbno, Guid.Parse("00000000 - 0000 - 0000 - 0000 - 000000000000"), Guid.Parse("00000000-0000-0000-0000-000000000000"), null);
            var res = JsonConvert.SerializeObject(data);
            RedirectToAction("ShipmentCreation", "Shipment");
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        [HttpGet]
        public DataSet GetTableCount()
        {
            DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();
            // List<string> list = new List<string>();
            var res = _deliverymodel.GetTableCount();
            return res;
        }

        public ActionResult OwnerShip()
        {
            return View();
        }
        public ActionResult OwnershipNewRequest()
        {
            return View();
        }


        [HttpPost]
        public JsonResult ShipStatus(string shipid)
        {
            var data = _shipmentmodel.ShipStatus(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult ShipStatus_DOM(string shipid)
        {
            var data = _shipmentmodel.ShipStatus_DOM(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult ShipStatusInBound(string shipid)
        {
            var data = _shipmentmodel.ShipStatusInBound(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult ShipStatusOutBound(string shipid)
        {
            var data = _shipmentmodel.ShipStatusOutBound(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult ShipStatusDeliveredOutBound(string shipid)
        {
            var data = _shipmentmodel.ShipStatusDeliveredOutBound(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult GetBranchwiseAccessToTracking(string shipid)
        {
            var data = _shipmentmodel.GetBranchwiseAccessToTracking(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult GetBranchwiseAccessToTrackingOB(string shipid)
        {
            var data = _shipmentmodel.GetBranchwiseAccessToTrackingOB(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public JsonResult InsertTrackingStatus(List<ShipmentModel.ShipDetailModel.TblShipTrackStatus> status, string shipmentid, int statusid, string Remark, string VaultOut, string OBTruckNumber, string OBAWBNumber, string ModeOfTransport, string TruckNumber, string AilrLinename, string AWBNumber, string typeofvehicle, string vendorname, string DocketNumber, string Bankrefno)
        {
            List<ShipmentModel.ShipDetailModel.TblShipTrackStatus> lststat = new List<ShipmentModel.ShipDetailModel.TblShipTrackStatus>();
            var res = "-1";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid shipmentid_Guid = new Guid(shipmentid);
            DataTable dt = null;
            if (status != null)
            {
                foreach (var j in status)
                {
                    lststat.Add(new ShipmentModel.ShipDetailModel.TblShipTrackStatus()
                    {
                        ShipmentId = new Guid(shipmentid),
                        status = j.status,
                        StatusDate = DateTime.ParseExact(j.StatusDatenew, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                        AddedBy = userId
                    });
                }
                dt = _shipmentmodel.CreateDataTable(lststat);
                dt.Columns.Remove("StatusDatenew");
            }
            VaultOut = VaultOut == null ? "false" : VaultOut;
            OBTruckNumber = OBTruckNumber == null ? "" : OBTruckNumber;
            OBAWBNumber = OBAWBNumber == null ? "" : OBAWBNumber;
            ModeOfTransport = ModeOfTransport == null ? "" : ModeOfTransport;
            TruckNumber = TruckNumber == null ? "" : TruckNumber;
            AilrLinename = AilrLinename == null ? "" : AilrLinename;
            AWBNumber = AWBNumber == null ? "" : AWBNumber;
            typeofvehicle = typeofvehicle == null ? "" : typeofvehicle;
            vendorname = vendorname == null ? "" : vendorname;
            DocketNumber = DocketNumber == null ? "" : DocketNumber;
            Bankrefno = Bankrefno == null ? "" : Bankrefno;
            res = _shipmentmodel.InsertTrackingStatus(dt, shipmentid_Guid, statusid, userId, Remark, VaultOut, OBTruckNumber, OBAWBNumber, ModeOfTransport, TruckNumber, AilrLinename, AWBNumber, typeofvehicle, vendorname, DocketNumber, Bankrefno);
            return Json("", JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RollBackTrackingStatus(string shipmentId, int statusid, string remark)
        {
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid shipmentid_Guid = new Guid(shipmentId);
            if (shipmentId != "")
            {
                data = _shipmentmodel.CompleteShipmentRollBackTrackingStatusOB(shipmentid_Guid, statusid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult RollBackTrackingStatusOB(string shipmentId, int statusid, string remark)
        {
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid shipmentid_Guid = new Guid(shipmentId);
            if (shipmentId != "")
            {
                data = _shipmentmodel.RollBackTrackingStatusOB(shipmentid_Guid, statusid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "RELEASE ORDER IS CREATED";
            }
            else if (data == "-4")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-5")
            {
                result = "VAULT TRANSFER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult GetBranchListPartialView([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetBranch().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }


        public ActionResult GetBranchList_Reader([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetBranchDataList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public IEnumerable<BranchList_ViewModel> GetBranchList()
        {

            var list = _shipmentmodel.GetBranchList();
            return list;
        }

        public IEnumerable<BranchList_ViewModel> GetBranchDataList()
        {
            string branchId = SessionParam.User_BranchIDs;
            var list = _shipmentmodel.GetBranchDataList(branchId);
            return list;
        }


        public IEnumerable<BranchList_ViewModel> GetBranch()
        {
            string branchId = SessionParam.User_BranchIDs;
            //string eoddate = SessionParam.User_EodDate;
            var list = _shipmentmodel.GetBranch(branchId);
            return list;
        }
        [HttpPost]
        public JsonResult packingListDetails(List<ShipmentModel.Pakcingviewmodel> obj)
        {

            List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();
            foreach (var i in obj)
            {
                lst.Add(new Pakcingviewmodel()
                {
                    barno = i.barno,
                    boxmark = i.boxmark,
                    brand = i.brand,
                    dbStatus = "",
                    fineness = i.fineness,
                    hawbid_Guid = i.hawbid_Guid,
                    packinglistid = i.packinglistid,
                    shipmentid_Guid = i.shipmentid_Guid,
                    statusid = i.statusid,
                    weight = i.weight,
                    weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                    bar_type_Guid = i.bar_type_Guid,
                    action = i.action,
                    containerno = i.containerno,
                    InKgs = i.InKgs,
                    InOz = i.InOz,
                });
            }
            //return Json(lst, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult Checkit(List<ShipmentModel.Pakcingviewmodel> CheckData, List<ShipmentModel.Pakcingviewmodel> packingList)
        {
            var DeleteDT = _shipmentmodel.CreateDataTable(CheckData);
            var OriginalDT = _shipmentmodel.CreateDataTable(packingList);
            DataTable dtOutput = new DataTable();
            List<string> res = new List<string>();
            try
            {
                //dtOutput = OriginalDT.Rows.OfType<DataRow>().Where(a => OriginalDT.Rows.OfType<DataRow>().Select(k => Convert.ToInt32(k["barno"])).Except(DeleteDT.Rows.OfType<DataRow>().Select(k => Convert.ToInt32(k["barno"])).ToList()).Contains(Convert.ToInt32(a["barno"]))).CopyToDataTable();
                dtOutput = OriginalDT.AsEnumerable().Where(ra => !DeleteDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
            }
            catch (Exception ex)
            {

            }

            res.Add(DataTableToJSONWithJSONNet(dtOutput));
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult GetOBBranchDataList([DataSourceRequest] DataSourceRequest request)
        {
            return Json(_shipmentmodel.GetOBBranchDataList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult AddDataCheck()
        {
            var CheckData = Request.Form["CheckData"];
            List<Pakcingviewmodel> SelectedpckList = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(CheckData);

            var packingList = Request.Form["packingList"];
            List<Pakcingviewmodel> grid = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(packingList);

            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable gridDT = _shipmentmodel.CreateDataTable(grid);
            DataTable OutDT = new DataTable();
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;

            List<string> res = new List<string>();
            try
            {
                if (gridDT != null)
                {
                    duplicateDataDT = gridDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
            }

            if (duplicateDataDT == null)
            {
                if (gridDT == null)
                {
                    gridDT = SelectedpckListDT.Copy();
                }
                else
                {
                    gridDT.Merge(SelectedpckListDT);
                }
                res.Add(DataTableToJSONWithJSONNet(gridDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }

        public ActionResult PackingListExcelUpload()
        {
            return PartialView("_PackingListExcelUpload");
        }
        public ActionResult PackingListExcelUploadDOM()
        {
            return PartialView("_PackingListExcelUploadDOM");
        }
        public ActionResult OutboundNewRequest(string id)
        {
            ViewBag.response = id;
            return View();
        }
        public ActionResult ViewOutboundNewRequest(string id)
        {
            ViewBag.response = id;
            return View();
        }
        public ActionResult MyOBSearch_Read(string Customer_Group_Guid)
        {
            return Json(GetOBSearchField(Customer_Group_Guid), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetOutBoundDetailsEdit(string OB_Guid)
        {
            try
            {
            List<string> res = new List<string>();
            //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
            var obj = _deliverymodel.GetOBDetailForEDIT(OB_Guid);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
             TempData["OutboundShipmentGuid"] = obj.Tables[1].Rows[0][0].ToString();
             Session["OutboundShipmentGuid"] = obj.Tables[1].Rows[0][0].ToString();
                //    TempData["Customer_Group_Guid"] = obj.Tables[4].Rows[0][0];
             Session["Customer_Group_Guid"] = obj.Tables[4].Rows[0][0];
          
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public IEnumerable<ShipmentForOutBound> GetOBSearchField(string Customer_Group_Guid)
        {
            Session["OutboundShipmentGuid"] = null;
            var branchid = SessionParam.User_BranchIDs;//get from session
            Session["Customer_Group_Guid"] = Customer_Group_Guid;
            var data = _deliverymodel.getInBoundBoundShipmentForOutBound(branchid, Customer_Group_Guid);
            return data;
        }
        public JsonResult GetFTWZList()
        {
            var coGroup = _shipmentmodel.GetFTWZList();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetFPDList()
        {
            var coGroup = _shipmentmodel.GetFPDList();
            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetShipmentListForOutbound()
        {
            var ShipmentListForOutbound = _shipmentmodel.GetShipmentListForOutbound();
            var jsonResult = Json(ShipmentListForOutbound.Select(c => new { Shipper_Guid = c.Shipper_Guid, Shipper_Name = c.Shipper_Name }).OrderBy(c => c.Shipper_Name), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult MyOutBoundPackinglist(string shipmentId, string hawbid, string outboundshipment_Guid)
        {
            try
            {
            List<string> list = new List<string>();
            var res = _deliverymodel.getOutBoundPackingListData(shipmentId, hawbid, outboundshipment_Guid);
            if (res != null)
            {
                for (int i = 0; i < res.Tables.Count; i++)
                {
                    list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
                }
            }
            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult OBPackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];

            List<Pakcingviewmodel> SelectedpckList = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(SelectData);
            var RightData = Request.Form["pckListRIGHT"];
            List<Pakcingviewmodel> pckListRIGHT = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(RightData);
            string shipmentId = Request.Form["shipmentId"];
            string hawbid = Request.Form["hawbid"];
            string outboundshipment_Guid = Request.Form["outboundshipment_Guid"];
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataSet res1 = _deliverymodel.getOutBoundPackingListData(shipmentId, hawbid, outboundshipment_Guid);
            DataTable pckListLEFTDT = res1.Tables[0];
            DataTable pckListLEFTOutDT = new DataTable();
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;
            List<string> res = new List<string>();
            try
            {
                if (pckListRIGHTDT != null)
                {
                    duplicateDataDT = pckListRIGHTDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
            }
            if (duplicateDataDT == null)
            {
                if (pckListRIGHTDT == null)
                {
                    pckListRIGHTDT = SelectedpckListDT.Copy();
                }
                else
                {
                    pckListRIGHTDT.Merge(SelectedpckListDT);
                }
                try
                {
                    pckListLEFTOutDT = pckListLEFTDT.AsEnumerable().Where(ra => !pckListRIGHTDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                }
                res.Add(DataTableToJSONWithJSONNet(pckListLEFTOutDT));
                res.Add(DataTableToJSONWithJSONNet(pckListRIGHTDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }

        [HttpPost]
        public int CheckOutboundShipmentCreatedForMAWB(Guid shipmentId)
        {
            return _shipmentmodel.checkOutboundShipmentCreatedForMAWB(shipmentId);
        }

        [HttpPost]
        public JsonResult ShipmentOutboundCancel(string shipment_id,string CancelRemarks)
        {
            string result = "";
            var data = _shipmentmodel.ShipmentOutboundCancel(shipment_id, CancelRemarks, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "SUCCESSFULLY REJECTED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT ALREADY CLOSED";
            }
            else if (data == "-3")
            {
                result = "Release Order Is Created, Cannot Cancel Shipment";
            }
            else if (data == "-4")
            {
                result = "Delivery Order Is Created, Cannot Cancel Shipment";
            }
            else if (data == "-5")
            {
                result = "Vault Transfer Is Created, Cannot Cancel Shipment";
            }
            else
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        ///////////////// Multiple Invoice multiple sub commodity type changes
        [HttpPost]
        public JsonResult CheckMultipleInvoiceDelete(List<ShipmentModel.MultipleInvoiceviewmodel> CheckData, List<ShipmentModel.MultipleInvoiceviewmodel> invoiceList)
        {
            var DeleteDT = _shipmentmodel.CreateDataTable(CheckData);
            var OriginalDT = _shipmentmodel.CreateDataTable(invoiceList);
            DataTable dtOutput = new DataTable();
            List<string> res = new List<string>();
            try
            {
                //dtOutput = OriginalDT.Rows.OfType<DataRow>().Where(a => OriginalDT.Rows.OfType<DataRow>().Select(k => Convert.ToInt32(k["barno"])).Except(DeleteDT.Rows.OfType<DataRow>().Select(k => Convert.ToInt32(k["barno"])).ToList()).Contains(Convert.ToInt32(a["barno"]))).CopyToDataTable();
                dtOutput = OriginalDT.AsEnumerable().Where(ra => !DeleteDT.AsEnumerable().Any(rb => rb.Field<string>("Invoice") == ra.Field<string>("Invoice") && rb.Field<Guid>("CommodityType") == ra.Field<Guid>("CommodityType"))).CopyToDataTable();
            }
            catch (Exception ex)
            { }

            res.Add(DataTableToJSONWithJSONNet(dtOutput));
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult getMultipleInvoiceShipmentData(string shipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            Guid Shipmentid = new Guid(shipmentId);
            List<string> list = new List<string>();
            var res = _shipmentmodel.getMultipleInvoiceShipmentData(Shipmentid);
            return Json(res.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult getMultipleInvoiceShipmentDataOB(string shipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            Guid Shipmentid = new Guid(shipmentId);
            List<string> list = new List<string>();
            var res = _shipmentmodel.getMultipleInvoiceShipmentDataOB(Shipmentid);
            return Json(res.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        //Get Invoice list for shipment packing list dropdown
        public JsonResult GetInvoiceListOfShipment(Guid shipmentid)
        {
            var coGroup = _shipmentmodel.GetInvoiceListOfShipment(shipmentid);
            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        //Get commodity list for shipment packing list dropdown
        public JsonResult GetCascadCommodityGroupPackingListInvoice(string packinglistInvoice_Guid, string shipmentid)
        {

            var coGroup = _shipmentmodel.GetCommodityListOfShipmentInvoice(packinglistInvoice_Guid, shipmentid).ToList();
            return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }).OrderBy(c => c.description), JsonRequestBehavior.AllowGet);

        }

        //Open detail
        public IEnumerable<ShipmentModel.MultipleInvoiceviewmodel> MyInvoicelist(string shipmentId)
        {
            var data = _shipmentmodel.getInvoiceListData(shipmentId);
            return data;
        }
        //Get multiple invoive data in open detail
        public ActionResult MyMultipleInvoiceGrid_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            //return Json(MyPackinglist(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            var jsonResult = Json(MyInvoicelist(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult MyMultipleInvoiceGrid_ReadDOM([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            var jsonResult = Json(MyInvoicelistDOM(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult ChildInboundShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid, [DataSourceRequest] DataSourceRequest request)
        {

            //if (releaseid_Guid == null)
            //{
            //    releaseid_Guid = (string)TempData["ReleaseOrder_Guid"];
            //}
            if (string.IsNullOrEmpty(OutboundShipmentGuid))
            {
                //OutboundShipmentGuid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
                if (Session["OutboundShipmentGuid"] != null)
                {
                    OutboundShipmentGuid = Session["OutboundShipmentGuid"].ToString();
                }
                else
                {
                    OutboundShipmentGuid = "00000000-0000-0000-0000-000000000000";
                }
            }
            var jsonResult = Json(_shipmentmodel.ChildInboundShipmentRead(InboundShipmentGuid, OutboundShipmentGuid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }




        public ActionResult EditingInlineOutBound_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.MultipleInboundForOutboundViewModel outbound)
        {
            List<MultipleInboundForOutboundViewModel> outboundList = new List<MultipleInboundForOutboundViewModel>();
            outboundList.Add(outbound);

            return Json(new[] { outbound }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInlineOutBound_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.MultipleInboundForOutboundViewModel outbound)
        {
            return Json(new[] { outbound }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinnessList()
        {
            var coGroup = _shipmentmodel.GetFinnessList();
            return Json(coGroup.Select(c => new { finnessid = c.finnessid, Finness = c.Finness }).OrderBy(c => c.Finness), JsonRequestBehavior.AllowGet);
        }
        //AnithaByval-Jul2023 : Load Finness based on Commodity group
        public JsonResult GetFinnessListByCommodityGroup(string CommodityGroupGuid, string CommodityTypeGuid)
        {
            var coGroup = _shipmentmodel.GetFinnessList(CommodityGroupGuid, CommodityTypeGuid);
            if (coGroup.Count == 0)
                coGroup = _shipmentmodel.GetFinnessList("00000000-0000-0000-0000-000000000000", "00000000-0000-0000-0000-000000000000");
            return Json(coGroup.Select(c => new { finnessid = c.finnessid, Finness = c.Finness }).OrderBy(c => c.Finness), JsonRequestBehavior.AllowGet);
        }

        public ActionResult OBPackingListExcelUpload()
        {
            return PartialView("_OBPackingListExcelUpload");
        }
        //Delete selected packing list bars
        [HttpPost]
        public JsonResult DeleteSelectedPackingListBarsFromShipment(List<ShipmentModel.ShipDetailModel.PackingListBarList> PackingListBarList, string shipmentid)
        {
            try
            {
            string res = "";
            var packingListBarList = _shipmentmodel.CreateDataTable(PackingListBarList);
            res = _shipmentmodel.DeleteSelectedPackingListBarsFromShipment(packingListBarList, shipmentid);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        //Delete all bars of packing list
        [HttpPost]
        public JsonResult DeleteAllPackingListBarsFromShipment(string shipmentid)
        {
            try
            {
            string res = "";
            res = _shipmentmodel.DeleteAllPackingListBarsFromShipment(shipmentid);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public Action DownloadPackingList(string MawbNo)
        {
            return null;
        }

        public JsonResult EodDataCancel(int headerid)
        {
            try
            {
                //int branchidForSP = Int32.Parse(headerid);
                //int branchidForSP = 14;
                //var data = _deliverymodel.EODProcessMandatory(branchidForSP, EODDate);

                int userid = Convert.ToInt16(SessionParam.UserID);
                var data = _shipmentmodel.EodDataCancel(headerid, userid);
                //var mesg = data["Retmessage"];
                //var res = JsonConvert.SerializeObject(data);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                //Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        //[HttpGet]
        public ActionResult GeneratedViewEOD(int headerid, string EodDate, string BranchName)
        {

            try
            {



                ViewBag.HID = headerid;
                ViewBag.EDate = EodDate;
                ViewBag.BID = BranchName;

                ;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            return View();
        }
        [HttpPost]
        public ActionResult GeneratedViewEODData(int headerid, [DataSourceRequest] DataSourceRequest request)
        {

            var data = _shipmentmodel.GeneratedViewEOD(headerid);
            // jsonResult.MaxJsonLength = int.MaxValue;
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDirectDeliveryShipDoc(string shipmentId)
        {
            try
            {
                List<string> res = new List<string>();
                var obj = _shipmentmodel.GetDirectDeliveryShipDoc(shipmentId);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception)
            {
                return null;
            }
        }

        //Added for WMS Domestic shipment

        // GET: Shipment
        public ActionResult Domestic(string id)
        {
            ViewBag.response = id;
            ShipmentModel.ShipDetailModel.ShipmentViewmodel md = new ShipmentModel.ShipDetailModel.ShipmentViewmodel();
            DynamicdropdownDOM obj = new DynamicdropdownDOM();


            obj.Tblshipmentcontrollers = obj.Tblshipmentcontrollerss.ToList();
            obj.Tblcarriers = obj.Tblcarrierss.ToList();
            obj.Tblshipmentypes = obj.Tblshipmentypess.ToList();
            obj.ModeTransfers = obj.ModeTransferss.ToList();

            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            ViewBag.Transport = _shipmentmodel.TransportType();
            ViewBag.commodity = _shipmentmodel.GetCommodityGroup();
            ViewBag.NetWeightType = _shipmentmodel.GetUnitList();
            ViewBag.RealeseType = _shipmentmodel.GetRealeseOrderType();
            ViewBag.BarType = _shipmentmodel.GetBarList();
            ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            ViewBag.Currency = _shipmentmodel.GetCurrencyList();
            ViewBag.Finness = _shipmentmodel.GetFinnessList();
            ViewBag.Branch = _shipmentmodel.GetBranchIdsList();
            if (id == "" || id == null)
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse("00000000-0000-0000-0000-000000000000"));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
            }
            else
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse(id));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
            }

            GetNEWCascadCommodityGroup(null);
            return View(obj);
        }

        [NoDirectAccessAttribute]
        public ActionResult ShipmentCreationDomestic()
        {
            TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Open;
            var res = GetTableCount();
            if (res != null)
            {
                ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
                ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
                ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
                ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
                ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
                ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            }
            var lst = _shipmentmodel.getServiceType();
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        public ActionResult GetDropdownData()
        {
            ShipmentModel.ShipDetailModel.ShipmentViewmodel md = new ShipmentModel.ShipDetailModel.ShipmentViewmodel();
            Dynamicdropdown obj = new Dynamicdropdown();
            var dropdownData = new
            {
                shipmentControllers = obj.Tblshipmentcontrollerss.ToList()
            };
            ViewBag.Transport = _shipmentmodel.TransportType();
            ViewBag.commodity = _shipmentmodel.GetCommodityGroup();
            ViewBag.NetWeightType = _shipmentmodel.GetUnitList();
            ViewBag.RealeseType = _shipmentmodel.GetRealeseOrderType();
            ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            ViewBag.Currency = _shipmentmodel.GetCurrencyList();
            ViewBag.Branch = _shipmentmodel.GetBranchIdsList();

            return Json(dropdownData, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SearchShipmetDomestic(string statusearch, string mawbno, [DataSourceRequest] DataSourceRequest request, string Fromdate, string Todate, string Datetype, string RoundTrip)
        {
            try
            {
                Guid Shipper = new Guid();
                Guid Consignee = new Guid();
                string Branch = SessionParam.User_BranchIDs;
                if (string.IsNullOrEmpty(mawbno))
                {
                    mawbno = "";
                }

                var data = _shipmentmodel.Search_ShipmetStatusDomestic(statusearch, mawbno, Shipper, Consignee, Branch, Fromdate, Todate, Datetype, RoundTrip);
                //var res = JsonConvert.SerializeObject(data);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public JsonResult Insert_packingListDetailsDomestic()
        {
            try
            {
                var header = Request.Form["Header"];
                DataTable DataTable = JsonConvert.DeserializeObject<DataTable>(header);
                DataRow DataRow = DataTable.Rows[0];
                string shipmentid = DataRow["shipmentid_Guid"].ToString();
                String hawbid = DataRow["hawbid_Guid"].ToString();

                var dataa = Request.Form["data"];
                List<PakcingviewmodelDomestic> obj = JsonConvert.DeserializeObject<List<PakcingviewmodelDomestic>>(dataa);
                var res = -1;
                // convert model in dataset
                if (obj != null)
                {

                    var dt = _shipmentmodel.CreateDataTable(obj);
                    dt.Columns.Remove("dbStatus");
                    //added by shaihzeb
                    dt.Columns.Remove("weight_UOM_Guid");
                    dt.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                    //dt.Columns.Remove("weight_Unit");
                    dt.Columns.Remove("Code");
                    dt.Columns.Remove("Barname");
                    dt.Columns.Remove("invoiceno");
                    dt.Columns.Remove("shipment_commodity_id");
                    dt.Columns.Remove("CommodityName");
                    dt.Columns.Remove("MawbNo");
                    try
                    {
                        dt.Columns.Remove("inbound_invoice_no");
                    }
                    catch (Exception) { }
                    foreach (DataRow dr in dt.Rows)
                    {
                        dr["shipmentid_Guid"] = shipmentid;
                        dr["hawbid_Guid"] = hawbid;
                    }
                    //end
                    //TODO: Save the data in database  
                    res = _shipmentmodel.insetPackingListDataDOM(dt, Convert.ToInt16(SessionParam.UserID), shipmentid);
                }
                List<PakcingviewmodelDomestic> lst = new List<PakcingviewmodelDomestic>();
                if (res == 0)
                {

                    foreach (var i in obj)
                    {
                        lst.Add(new PakcingviewmodelDomestic()
                        {
                            barno = i.barno,
                            boxmark = i.boxmark,
                            brand = i.brand,
                            dbStatus = "inserted",
                            fineness = i.fineness,
                            hawbid_Guid = i.hawbid_Guid,
                            packinglistid = i.packinglistid,
                            shipmentid_Guid = i.shipmentid_Guid,
                            statusid = 2,
                            weight = i.weight,
                            weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                            weight_UOM_Guid = i.weight_UOM_Guid,
                            bar_type_Guid = i.bar_type_Guid,
                            action = "UPDATE",
                            shipment_invoice_commodity_id = i.shipment_invoice_commodity_id,
                            shipment_invoice_id = i.shipment_invoice_id,
                            shipment_commodity_id = i.shipment_commodity_id,
                            containerno = i.containerno,
                            InKgs = i.InKgs,
                            InOz = i.InOz
                        });
                    }
                    //return Json(lst, JsonRequestBehavior.AllowGet);
                    var jsonResult1 = Json(lst, JsonRequestBehavior.AllowGet);
                    jsonResult1.MaxJsonLength = int.MaxValue;
                    return jsonResult1;
                }
                foreach (var i in obj)
                {
                    lst.Add(new PakcingviewmodelDomestic()
                    {
                        barno = i.barno,
                        boxmark = i.boxmark,
                        brand = i.brand,
                        dbStatus = "",
                        fineness = i.fineness,
                        hawbid_Guid = i.hawbid_Guid,
                        packinglistid = i.packinglistid,
                        shipmentid_Guid = i.shipmentid_Guid,
                        statusid = i.statusid,
                        weight = i.weight,
                        weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                        weight_UOM_Guid = i.weight_UOM_Guid,
                        bar_type_Guid = i.bar_type_Guid,
                        action = "NEW",
                        shipment_invoice_commodity_id = i.shipment_invoice_commodity_id,
                        shipment_invoice_id = i.shipment_invoice_id,
                        shipment_commodity_id = i.shipment_commodity_id,
                        containerno = i.containerno,
                        InKgs = i.InKgs,
                        InOz = i.InOz,
                    });
                }
                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Insert_SubmitShipmentDomestic()
        {
            try
            {
                var shipment1 = Request.Form["shipment"];
                var objHAWB1 = Request.Form["objHAWB"];
                string shipperid = Request.Form["shipperid"]; ;
                string HAWID = Request.Form["HAWID"];
                var obj1 = Request.Form["obj"];
                var weightdifference1 = Request.Form["weightdifference"];
                weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
                decimal weightdifference = Convert.ToDecimal(weightdifference1);
                var weightdifferenceremark = Request.Form["weightdifferenceremark"];
                weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

                ShipmentModel.ShipDetailModel.DomesticShipmentViewmodel shipment = JsonConvert.DeserializeObject<DomesticShipmentViewmodel>(shipment1);
                List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);
                //Shipment header

                ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster();
                List<ShipmentModel.DomesticMultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.DomesticMultipleInvoiceviewmodel>();

                string res = "";
                string shipid = "";
                var ship = shipment;
                var commlist = shipment._commodityList;

                if (shipperid != "")
                {
                    shipobj.shipmentid = Guid.NewGuid();
                }
                else
                {
                    shipobj.shipmentid = Guid.NewGuid();
                }

                shipobj.shipmentid = Guid.NewGuid();

                Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();

                var milist = shipment.multiple_invoice_list;
                foreach (var item in milist)
                {

                    string actionInvoice = "New";
                    if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        invoiceNoWithGUID[item.invoiceno] = item.shipmentinvoiceid;
                    }
                    Guid _shipmentinvoiceid = new Guid();
                    if (invoiceNoWithGUID.ContainsKey(item.invoiceno))
                    {
                        _shipmentinvoiceid = invoiceNoWithGUID[item.invoiceno];
                        actionInvoice = "Update";
                    }
                    else
                    {
                        _shipmentinvoiceid = Guid.NewGuid();
                        invoiceNoWithGUID[item.invoiceno] = _shipmentinvoiceid;
                    }
                    Guid _shipmentinvoicecommodityid = new Guid();
                    string actionCommodity = "New";
                    if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        _shipmentinvoicecommodityid = item.commoditytypied;
                        actionCommodity = "Update";
                    }
                    else
                    {
                        _shipmentinvoicecommodityid = Guid.NewGuid();
                    }
                    multipleInvoiceList.Add(new DomesticMultipleInvoiceviewmodel()
                    {
                        shipmentinvoiceid = _shipmentinvoiceid,
                        commoditytypied = item.commoditytypied,

                        invoiceno = item.invoiceno,
                        invoicedate = item.invoicedate.Year == 1 ? DateTime.Now : item.invoicedate,
                        invoicedate1 = item.invoicedate1,
                        invoicevalue = item.invoicevalue,
                        commodityQtyType = item.commodityQtyType,
                        noofqty = item.noofqty,
                        netweight = item.netweight,
                        modeoftransport_domestic = item.modeoftransport_domestic,
                        delivery_customer_gstnno = item.delivery_customer_gstnno,
                        delivery_Address = item.delivery_Address,
                        delivery_customer_guid = item.delivery_customer_guid,
                        Delivery_Destination_VaultIn_Branchid = item.Delivery_Destination_VaultIn_Branchid,
                        Transitbranch = item.Transitbranch,
                        hsncode = item.hsncode,
                        Typeofdelivery = item.Typeofdelivery,
                        vehicleno = item.vehicleno,
                        delivery_customer_name = item.delivery_customer_name,
                        DeliveryCity = item.DeliveryCity,
                        shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                        contentqty = 1,
                        action = actionInvoice,
                    });
                }
                var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

                if (shipment.shipper_customer_Guid != null)
                {
                    shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                }
                else
                {
                    shipobj.shipper_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
                }
                if (shipment.consignee_customer_Guid != null)
                {
                    shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
                }
                else
                {
                    shipobj.consignee_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
                }

                shipobj.billofentry = shipment.billofentry;
                if (shipment.pickup_customer_Guid != null)
                {
                    shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
                }
                else
                {
                    shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.pickup_site_Guid != null)
                {
                    shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
                }
                else
                {
                    shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.delivery_customer_guid != null)
                {
                    shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
                }
                else
                {
                    shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.delivery_site_Guid != null)
                {
                    shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
                }
                else
                {
                    shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.origin_site_Guid != null)
                {
                    shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
                }
                else
                {
                    shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.destination_site_Guid != null)
                {
                    shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
                }
                else
                {
                    shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.mawbno = shipment.mawbno;
                if (shipment.carrier_guid != null)
                {
                    shipobj.carrier_guid = new Guid(shipment.carrier_guid);
                }
                else
                {
                    shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.servicetype_Guid != null)
                {
                    shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
                }
                else
                {
                    shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.primaryGuid == null || shipment.primaryGuid == "")
                {
                    shipobj.primaryGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.primaryGuid = shipment.primaryGuid;
                }


                shipobj.branchid = shipment.branchid;
                shipobj.mawbno = shipment.mawbno;
                shipobj.invoiceno = shipment.invoiceno;
                shipobj.mawbdate = shipment.date_of_req;
                shipobj.pickupdate = shipment.collectionDate;

                shipobj.netweight = Convert.ToDecimal(shipment.netweight);
                shipobj.contentqty = shipment.contentqty;
                shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
                shipobj.noofpackages = shipment.noofpackages;

                shipobj.commoditygroup_Guid = shipment.commoditygroup_Guid;
                //shipobj.routeno_pickup = shipment.routeno;
                shipobj.custodian1name_domestic = shipment.Custodian;
                shipobj.vehicleno = shipment.vehicle;
                shipobj.customevalue = shipment.shipmentvalue;
                shipobj.sealno = shipment.sealno;
                shipobj.liablitycoverdby = shipment.Liability;
                shipobj.invoicetype = shipment.invoicetype;
                shipobj.remarks = shipment.remarks;
                shipobj.shipperaddress = shipment.shipperaddress;
                shipobj.primarypickup = shipment.primarypickup;
                shipobj.primarypickupbranchid = shipment.primarypickupbranchid;
                shipobj.Docketno = shipment.docketno;
                shipobj.ispackinglistrequired = shipment.ispackinglistrequired;
                shipobj.wetrequired = shipment.wetrequired;
                shipobj.isThisRoundTrip = shipment.isThisRoundTrip;
                // shipobj.primaryGuid = shipment.primaryGuid;
                shipobj.isthisclubmovement = shipment.isthisclubmovement; //added by priyanka on 11-07-2024 for club movement
                //added by priyanka on 11-07-2024 for club movement
                if (shipment.ClubGuid == null || shipment.ClubGuid == "")
                {
                    shipobj.ClubGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.ClubGuid = shipment.ClubGuid;
                }
                //end
                if (shipment.routeno == null || shipment.routeno == "")
                {
                    shipobj.routeno_pickup = "0";
                }
                else
                {
                    shipobj.routeno_pickup = shipment.routeno;
                }
                DateTime dtdateofreq = DateTime.ParseExact(shipment.date_of_req, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.executiondate = dtdateofreq.ToString("MM'/'dd'/'yyyy");

                DateTime dtcollectionDate = DateTime.ParseExact(shipment.collectionDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.pickupdate = dtcollectionDate.ToString("MM'/'dd'/'yyyy");

                DateTime invoicedate;
                if (!string.IsNullOrEmpty(shipment.invoicedate))
                {
                    invoicedate = DateTime.ParseExact(shipment.invoicedate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.mawbdate = invoicedate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.mawbdate = "";
                }


                DateTime dtbrinkssealDate;
                if (!string.IsNullOrEmpty(shipment.billEntryDate))
                {
                    dtbrinkssealDate = DateTime.ParseExact(shipment.billEntryDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.billEntryDate = dtbrinkssealDate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.billEntryDate = "";
                }

                // Updated on 18/06/2024
                if (shipment.grossweight_UOM_Guid != null)
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.netweight_UOM_Guid != null)
                {
                    shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
                }
                else
                {
                    shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.BillToCustomer != null)
                {
                    shipobj.BillToCustomer = new Guid(shipment.BillToCustomer);
                }
                else
                {
                    shipobj.BillToCustomer = new Guid("00000000-0000-0000-0000-000000000000");
                }


                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
                shipobj.hawbno = "12345";
                shipobj.action = "NEW";
            
                DataTable dtshipment = new DataTable();
                dtshipment = CreateDataTableFromObject(shipobj);

                int statusid = Convert.ToInt32(3);

                var dt_pack = _shipmentmodel.CreateDataTable(obj);
                if (dt_pack != null)
                {

                    dt_pack.Columns.Remove("weight_UOM_Guid");
                    dt_pack.Columns.Remove("shipment_commodity_id");
                    dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                    foreach (DataRow dr in dt_pack.Rows)
                    {
                        dr["shipmentid_Guid"] = shipperid;
                        dr["hawbid_Guid"] = HAWID;
                    }
                }

                var data = _shipmentmodel.Insert_SaveDarftShipmentDomestic(shipperid, shipment.branchid, shipobj.mawbno, shipobj.invoiceno, shipobj.mawbdate, shipobj.pickupdate, shipobj.netweight, shipobj.contentqty, shipobj.customevalue, shipobj.grossweight, shipobj.noofpackages, shipobj.commoditygroup_Guid, shipobj.routeno_pickup, shipobj.custodian1name_domestic, shipobj.vehicleno, shipobj.sealno, shipobj.liablitycoverdby, shipobj.billofentry, shipobj.invoicetype, shipobj.remarks, shipobj.shipper_customer_Guid, shipobj.netweight_UOM_Guid, shipobj.grossweight_UOM_Guid, shipobj.BillToCustomer, shipobj.shipperaddress, shipobj.primarypickup, shipobj.primarypickupbranchid, shipobj.gstno, shipobj.Docketno, shipobj.billEntryDate, shipobj.ispackinglistrequired, shipobj.wetrequired, shipobj.isThisRoundTrip, shipobj.primaryGuid, shipobj.executiondate, multipleInvoicedt, dt_pack, statusid);

                if (data["ReturnStatus"] == "Success")
                {

                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }

                //res = _shipmentmodel.Insert_SaveDarftShipmentDomestic(dtshipment, multipleInvoicedt, dthwab, dt_pack, shipid, HAWID, statusid, weightdifference, weightdifferenceremark);

                //var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                //jsonResult.MaxJsonLength = int.MaxValue;
                //return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateShipment_Domestic(ShipmentModel.ShipDetailModel.DomesticShipmentViewmodel shipment)
        {
            try
            {
                List<ShipmentModel.ShipDetailModel.DomesticTblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.DomesticTblShipmentCommodityDetail>();
                ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster();
                List<ShipmentModel.DomesticMultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.DomesticMultipleInvoiceviewmodel>();

                string res = "";
                var ship = shipment;
                var commlist = shipment._commodityList;

                shipobj.shipmentid = new Guid(shipment.shipmentid);

                string shipid = Convert.ToString(shipobj.shipmentid);

                string shipperid = Request.Form["shipperid"];



                var comdt = _shipmentmodel.CreateDataTable(clist);

                Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
                var milist = shipment.multiple_invoice_list;
                foreach (var item in milist)
                {
                    string actionInvoice = "New";
                    if (item.invoiceno == null)
                    {
                        item.invoiceno = "";
                    }
                    if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        invoiceNoWithGUID[item.invoiceno] = item.shipmentinvoiceid;
                    }
                    Guid _shipmentinvoiceid = new Guid();
                    if (invoiceNoWithGUID.ContainsKey(item.invoiceno))
                    {
                        _shipmentinvoiceid = invoiceNoWithGUID[item.invoiceno];
                        actionInvoice = "Update";
                    }
                    else
                    {
                        _shipmentinvoiceid = Guid.NewGuid();
                        if (item.invoiceno == null)
                        {
                            invoiceNoWithGUID[""] = _shipmentinvoiceid;
                        }
                        else
                        {
                            invoiceNoWithGUID[item.invoiceno] = _shipmentinvoiceid;
                        }
                    }

                    Guid _shipmentinvoicecommodityid = new Guid();
                    string actionCommodity = "New";
                    if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        _shipmentinvoicecommodityid = item.commoditytypied;
                        actionCommodity = "Update";
                    }
                    else
                    {
                        _shipmentinvoicecommodityid = Guid.NewGuid();
                    }

                    multipleInvoiceList.Add(new DomesticMultipleInvoiceviewmodel()
                    {

                        shipmentinvoiceid = _shipmentinvoiceid,
                        commoditytypied = item.commoditytypied,

                        invoiceno = item.invoiceno,
                        invoicedate = item.invoicedate.Year == 1 ? DateTime.Now : item.invoicedate,
                        invoicedate1 = item.invoicedate1,
                        invoicevalue = item.invoicevalue,
                        commodityQtyType = item.commodityQtyType,
                        noofqty = item.noofqty,
                        netweight = item.netweight,
                        modeoftransport_domestic = item.modeoftransport_domestic,
                        delivery_customer_gstnno = item.delivery_customer_gstnno,
                        delivery_Address = item.delivery_Address,
                        delivery_customer_guid = item.delivery_customer_guid,
                        Delivery_Destination_VaultIn_Branchid = item.Delivery_Destination_VaultIn_Branchid,
                        Transitbranch = item.Transitbranch,
                        hsncode = item.hsncode,
                        Typeofdelivery = item.Typeofdelivery,
                        vehicleno = item.vehicleno,
                        delivery_customer_name = item.delivery_customer_name,
                        contentqty = 1,
                        shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                        action = actionCommodity,
                        DeliveryCity = item.DeliveryCity

                    });
                }
                var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

                if (shipment.shipper_customer_Guid != null)
                {
                    shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                }
                else
                {
                    shipobj.shipper_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
                }

                if (shipment.consignee_customer_Guid != null)
                {
                    shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
                }
                else
                {
                    shipobj.consignee_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
                }

                shipobj.billofentry = shipment.billofentry;
                if (shipment.pickup_customer_Guid != null)
                {
                    shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
                }
                else
                {
                    shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.pickup_site_Guid != null)
                {
                    shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
                }
                else
                {
                    shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.delivery_customer_guid != null)
                {
                    shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
                }
                else
                {
                    shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.delivery_site_Guid != null)
                {
                    shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
                }
                else
                {
                    shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.origin_site_Guid != null)
                {
                    shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
                }
                else
                {
                    shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.destination_site_Guid != null)
                {
                    shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
                }
                else
                {
                    shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.mawbno = shipment.mawbno;
                if (shipment.carrier_guid != null)
                {
                    shipobj.carrier_guid = new Guid(shipment.carrier_guid);
                }
                else
                {
                    shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.servicetype_Guid != null)
                {
                    shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
                }
                else
                {
                    shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                //shipobj.modeoftransportid = new Guid(shipment.transportid);
                if (shipment.modeoftransportid != null)
                {
                    shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
                }
                else
                {
                    shipobj.modeoftransportid = new Guid("00000000-0000-0000-0000-000000000000");
                }


                // shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
                if (shipment.destination_site_Guid != null)
                {
                    shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
                }
                else
                {
                    shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.LiabilityCurrency_Guid != null)
                {
                    shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
                }
                else
                {
                    shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.InvoiceCurrency_Guid != null)
                {
                    shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
                }
                else
                {
                    shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.customvalue_currency_Guid != null)
                {
                    shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
                }
                else
                {
                    shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                // Updated on 18/06/2024
                if (shipment.grossweight_UOM_Guid != null)
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.grossweight_UOM_Guid != null)
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.netweight_UOM_Guid != null)
                {
                    shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
                }
                else
                {
                    shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.BillToCustomer != null)
                {
                    shipobj.BillToCustomer = new Guid(shipment.BillToCustomer);
                }
                else
                {
                    shipobj.BillToCustomer = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.invoiceno = shipment.invoiceno;
                shipobj.trackingno = shipment.trackingno;
                shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
                shipobj.brinksliablity = shipment.brinksliablity;
                shipobj.netweight = Convert.ToDecimal(shipment.netweight);
                shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
                shipobj.noofpackages = Convert.ToString(shipment.noofpackages);
                shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
                shipobj.destination_duty_tax = shipment.destination_duty_tax;
                shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
                shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
                shipobj.remarks = shipment.remarks;
                shipobj.ispackinglistrequired = shipment.ispackinglistrequired;
                shipobj.statusid = shipment.statusid;
                shipobj.shipperaddress = shipment.address;
                shipobj.customevalue = shipment.shipmentvalue;
                shipobj.invoicetype = shipment.invoicetype;
                shipobj.liablitycoverdby = shipment.Liability;
                shipobj.sealno = shipment.sealno;
                shipobj.Docketno = shipment.docketno;
                shipobj.primarypickup = shipment.primarypickup;
                shipobj.ispackinglistrequired = shipment.ispackinglistrequired;
                shipobj.wetrequired = shipment.wetrequired;
                shipobj.isThisRoundTrip = shipment.isThisRoundTrip;
                shipobj.isthisclubmovement = shipment.isthisclubmovement; //added by priyanka on 11-07-2024 for club movement
                shipobj.primaryGuid = shipment.primaryGuid;
                //added by priyanka on 11-07-2024 for club movement
                if (shipment.ClubGuid == null || shipment.ClubGuid == "")
                {
                    shipobj.ClubGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.ClubGuid = shipment.ClubGuid;
                }
                //end

                DateTime dtdateofreq = DateTime.ParseExact(shipment.date_of_req, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.executiondate = dtdateofreq.ToString("MM'/'dd'/'yyyy");

                DateTime dtcollectionDate = DateTime.ParseExact(shipment.collectionDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.pickupdate = dtcollectionDate.ToString("MM'/'dd'/'yyyy");

                DateTime invoicedate;
                if (!string.IsNullOrEmpty(shipment.invoicedate))
                {
                    invoicedate = DateTime.ParseExact(shipment.invoicedate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.mawbdate = invoicedate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.mawbdate = "";
                }


                DateTime dtbrinkssealDate;
                if (!string.IsNullOrEmpty(shipment.billEntryDate))
                {
                    dtbrinkssealDate = DateTime.ParseExact(shipment.billEntryDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.billEntryDate = dtbrinkssealDate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.billEntryDate = "";
                }


                if (shipment.commoditygroup_Guid != null)
                {
                    shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
                }
                else
                {
                    shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.shipmentcontroller_Guid != null)
                {
                    shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
                }
                else
                {
                    shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
                }


                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
              
                shipobj.hawbno = "12345";
                shipobj.action = "UPDATE";

                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObject(shipobj);

                try
                {
                    ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse(shipid));
                    ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", shipid);
                }
                catch (Exception ex) { }
                // Updated On 18/06/2024
                var data = _shipmentmodel.UpdateShipmentDomestic(shipperid, shipment.branchid, shipobj.mawbno, shipobj.invoiceno, shipobj.mawbdate, shipobj.pickupdate, shipobj.netweight, shipobj.contentqty, shipobj.customevalue, shipobj.grossweight, shipobj.noofpackages, shipobj.commoditygroup_Guid, shipobj.routeno_pickup, shipobj.custodian1name_domestic, shipobj.vehicleno, shipobj.sealno, shipobj.liablitycoverdby, shipobj.billofentry, shipobj.invoicetype, shipobj.remarks, shipobj.shipper_customer_Guid, shipobj.netweight_UOM_Guid, shipobj.grossweight_UOM_Guid, shipobj.BillToCustomer, shipobj.shipperaddress, shipobj.primarypickup, shipobj.primarypickupbranchid, shipobj.gstno, shipid, shipobj.statusid, shipobj.Docketno, shipobj.billEntryDate, shipobj.ispackinglistrequired, shipobj.wetrequired, shipobj.isThisRoundTrip, shipobj.primaryGuid, shipobj.executiondate, multipleInvoicedt);

                if (data["ReturnStatus"] == "Success")
                {

                    return Json(data["RetShipmentGuid"], JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult InsertShipmentDomestic(ShipmentModel.ShipDetailModel.DomesticShipmentViewmodel shipment)
        {
            var obj1 = Request.Form["obj"];

            try
            {
                ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster();
                List<ShipmentModel.DomesticMultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.DomesticMultipleInvoiceviewmodel>();

                string shipperid = Request.Form["shipperid"];
                string res = "";
                var ship = shipment;
                var commlist = shipment._commodityList;

                if (shipperid != "")
                {
                    shipobj.shipmentid = Guid.NewGuid();
                }
                else
                {
                    shipobj.shipmentid = Guid.NewGuid();
                }

                shipobj.shipmentid = Guid.NewGuid();

                string shipid = Convert.ToString(shipobj.shipmentid);

                Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();


                var milist = shipment.multiple_invoice_list;
                foreach (var item in milist)
                {
                    Guid _shipmentinvoiceid = new Guid();
                    string _action = "New";
                    if (invoiceNoWithGUID.ContainsKey(item.invoiceno))
                    {
                        _shipmentinvoiceid = invoiceNoWithGUID[item.invoiceno];
                        _action = "Update";
                    }
                    else
                    {
                        _shipmentinvoiceid = Guid.NewGuid();
                        invoiceNoWithGUID[item.invoiceno] = _shipmentinvoiceid;
                    }

                    Guid _shipmentinvoicecommodityid = new Guid();
                    string actionCommodity = "New";
                    if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        _shipmentinvoicecommodityid = item.commoditytypied;
                        actionCommodity = "Update";
                    }
                    else
                    {
                        _shipmentinvoicecommodityid = Guid.NewGuid();
                    }

                    multipleInvoiceList.Add(new DomesticMultipleInvoiceviewmodel()
                    {
                        shipmentinvoiceid = _shipmentinvoiceid,
                        commoditytypied = item.commoditytypied,

                        invoiceno = item.invoiceno,
                        invoicedate = item.invoicedate.Year == 1 ? DateTime.Now : item.invoicedate,
                        invoicedate1 = item.invoicedate1,
                        invoicevalue = item.invoicevalue,
                        commodityQtyType = item.commodityQtyType,
                        noofqty = item.noofqty,
                        netweight = item.netweight,
                        modeoftransport_domestic = item.modeoftransport_domestic,
                        delivery_customer_gstnno = item.delivery_customer_gstnno,
                        delivery_Address = item.delivery_Address,
                        delivery_customer_guid = item.delivery_customer_guid,
                        Delivery_Destination_VaultIn_Branchid = item.Delivery_Destination_VaultIn_Branchid,
                        Transitbranch = item.Transitbranch,
                        hsncode = item.hsncode,
                        Typeofdelivery = item.Typeofdelivery,
                        vehicleno = item.vehicleno,
                        delivery_customer_name = item.delivery_customer_name,
                        contentqty = 1,
                        shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                        DeliveryCity = item.DeliveryCity ,
                        action = _action,
                    });
                }
                var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);
                foreach (DataColumn col in multipleInvoicedt.Columns)
                {
                    Console.WriteLine(col.ColumnName + " : " + col.DataType);
                }
                if (shipment.shipper_customer_Guid != null)
                {
                    shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                }
                else
                {
                    shipobj.shipper_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
                }
                if (shipment.consignee_customer_Guid != null)
                {
                    shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
                }
                else
                {
                    shipobj.consignee_customer_Guid = new Guid("B8C494A4-7055-493A-84F3-00DB74C583F5");
                }

                shipobj.billofentry = shipment.billofentry;
                if (shipment.pickup_customer_Guid != null)
                {
                    shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
                }
                else
                {
                    shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.pickup_site_Guid != null)
                {
                    shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
                }
                else
                {
                    shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.delivery_customer_guid != null)
                {
                    shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
                }
                else
                {
                    shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.delivery_site_Guid != null)
                {
                    shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
                }
                else
                {
                    shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.origin_site_Guid != null)
                {
                    shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
                }
                else
                {
                    shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.destination_site_Guid != null)
                {
                    shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
                }
                else
                {
                    shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.mawbno = shipment.mawbno;
                if (shipment.carrier_guid != null)
                {
                    shipobj.carrier_guid = new Guid(shipment.carrier_guid);
                }
                else
                {
                    shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                // Updated on 18/06/2024
                if (shipment.grossweight_UOM_Guid != null)
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.netweight_UOM_Guid != null)
                {
                    shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
                }
                else
                {
                    shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (shipment.BillToCustomer != null)
                {
                    shipobj.BillToCustomer = new Guid(shipment.BillToCustomer);
                }
                else
                {
                    shipobj.BillToCustomer = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.branchid = shipment.branchid;
                shipobj.mawbno = shipment.mawbno;
                shipobj.invoiceno = shipment.invoiceno;
                shipobj.mawbdate = shipment.invoicedate;
                shipobj.pickupdate = shipment.collectionDate;
                shipobj.executiondate = shipment.executiondate;

                shipobj.netweight = Convert.ToDecimal(shipment.netweight);
                shipobj.contentqty = shipment.contentqty;
                shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
                shipobj.noofpackages = shipment.noofpackages;

                shipobj.commoditygroup_Guid = shipment.commoditygroup_Guid;
                //shipobj.routeno_pickup = shipment.routeno;
                shipobj.custodian1name_domestic = shipment.Custodian;
                shipobj.vehicleno = shipment.vehicle;
                shipobj.customevalue = shipment.shipmentvalue;
                shipobj.sealno = shipment.sealno;
                shipobj.liablitycoverdby = shipment.Liability;
                shipobj.invoicetype = shipment.invoicetype;
                shipobj.remarks = shipment.remarks;
                shipobj.shipperaddress = shipment.shipperaddress;
                shipobj.primarypickup = shipment.primarypickup;
                shipobj.wetrequired = shipment.wetrequired;
                shipobj.primarypickupbranchid = shipment.primarypickupbranchid;
                shipobj.gstno = shipment.gstno;
                shipobj.Docketno = shipment.docketno;
                shipobj.ispackinglistrequired = shipment.ispackinglistrequired;
                shipobj.wetrequired = shipment.wetrequired;
                shipobj.isThisRoundTrip = shipment.isThisRoundTrip;
                shipobj.isthisclubmovement = shipment.isthisclubmovement; //added by priyanka on 11-07-2024 for club movement
                shipobj.primaryGuid = shipment.primaryGuid;
                //added by priyanka on 11-07-2024 for club movement
                if (shipment.ClubGuid == null || shipment.ClubGuid == "")
                {
                    shipobj.ClubGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.ClubGuid = shipment.ClubGuid;
                }
                if (shipment.routeno == null || shipment.routeno == "")
                {
                    shipobj.routeno_pickup = "0";
                }
                else
                {
                    shipobj.routeno_pickup = shipment.routeno;
                }
                //end
                DateTime dtdateofreq = DateTime.ParseExact(shipment.date_of_req, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.executiondate = dtdateofreq.ToString("MM'/'dd'/'yyyy");

                DateTime dtcollectionDate = DateTime.ParseExact(shipment.collectionDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.pickupdate = dtcollectionDate.ToString("MM'/'dd'/'yyyy");

                DateTime invoicedate;
                if (!string.IsNullOrEmpty(shipment.invoicedate))
                {
                    invoicedate = DateTime.ParseExact(shipment.invoicedate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.mawbdate = invoicedate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.mawbdate = "";
                }

                DateTime dtbrinkssealDate;
                if (!string.IsNullOrEmpty(shipment.billEntryDate))
                {
                    dtbrinkssealDate = DateTime.ParseExact(shipment.billEntryDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.billEntryDate = dtbrinkssealDate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.billEntryDate = "";
                }

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
                shipobj.hawbno = "12345";
                shipobj.action = "NEW";
             
                DataTable dtshipment = new DataTable();
                dtshipment = CreateDataTableFromObject(shipobj);

                int statusid = Convert.ToInt32(2);

                var data = _shipmentmodel.InsertShipmentDomestic(shipperid, shipment.branchid, shipobj.mawbno, shipobj.invoiceno, shipobj.mawbdate, shipobj.pickupdate, shipobj.netweight, shipobj.contentqty, shipobj.customevalue, shipobj.grossweight, shipobj.noofpackages, shipobj.commoditygroup_Guid, shipobj.routeno_pickup, shipobj.custodian1name_domestic, shipobj.vehicleno, shipobj.sealno, shipobj.liablitycoverdby, shipobj.billofentry, shipobj.invoicetype, shipobj.remarks, shipobj.shipper_customer_Guid, shipobj.netweight_UOM_Guid, shipobj.grossweight_UOM_Guid, shipobj.BillToCustomer, shipobj.shipperaddress, shipobj.primarypickup, shipobj.primarypickupbranchid, shipobj.gstno, statusid, shipobj.Docketno, shipobj.ispackinglistrequired, shipobj.wetrequired, shipobj.isThisRoundTrip, shipobj.primaryGuid, shipobj.executiondate, shipobj.billEntryDate, multipleInvoicedt);
                if (data["ReturnStatus"] == "Success")
                {

                    return Json(data["RetShipmentGuid"], JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(data["ReturnStatus"], JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Insert_SaveDarftShipmentDomestic()
        {
            try
            {
                var shipment1 = Request.Form["shipment"];
                string shipperid = Request.Form["shipperid"]; ;
                string HAWID = Request.Form["HAWID"];
                var obj1 = Request.Form["obj"];

                shipment1 = shipment1.Replace("\"delivery_customer_guid\":\"\"", "\"delivery_customer_guid\":\"" + Guid.Empty.ToString() + "\"");


                ShipmentModel.ShipDetailModel.DomesticShipmentViewmodel shipment = JsonConvert.DeserializeObject<DomesticShipmentViewmodel>(shipment1);
                ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster();
                List<ShipmentModel.DomesticMultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.DomesticMultipleInvoiceviewmodel>();
                List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);


                string res = "";
                var ship = shipment;
                var commlist = shipment._commodityList;

                if (shipperid != "")
                {
                    shipobj.shipmentid = Guid.Parse(shipperid);
                }
                else
                {
                    shipobj.shipmentid = Guid.NewGuid();
                }

                string shipid = Convert.ToString(shipobj.shipmentid);

                Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
                var milist = shipment.multiple_invoice_list;
                foreach (var item in milist)
                {
                    string actionInvoice = "New";
                    if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        invoiceNoWithGUID[item.invoiceno] = item.shipmentinvoiceid;
                    }
                    Guid _shipmentinvoiceid = new Guid();
                    if (invoiceNoWithGUID.ContainsKey(item.invoiceno))
                    {
                        _shipmentinvoiceid = invoiceNoWithGUID[item.invoiceno];
                        actionInvoice = "Update";
                    }
                    else
                    {
                        _shipmentinvoiceid = Guid.NewGuid();
                        invoiceNoWithGUID[item.invoiceno] = _shipmentinvoiceid;
                    }
                    Guid _shipmentinvoicecommodityid = new Guid();
                    string actionCommodity = "New";
                    if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        _shipmentinvoicecommodityid = item.commoditytypied;
                        actionCommodity = "Update";
                    }
                    else
                    {
                        _shipmentinvoicecommodityid = Guid.NewGuid();
                    }
                    multipleInvoiceList.Add(new DomesticMultipleInvoiceviewmodel()
                    {
                        shipmentinvoiceid = _shipmentinvoiceid,
                        commoditytypied = item.commoditytypied,

                        invoiceno = item.invoiceno,
                        invoicedate = item.invoicedate.Year == 1 ? DateTime.Now : item.invoicedate,
                        invoicedate1 = item.invoicedate1,
                        invoicevalue = item.invoicevalue,
                        commodityQtyType = item.commodityQtyType,
                        noofqty = item.noofqty,
                        netweight = item.netweight,
                        modeoftransport_domestic = item.modeoftransport_domestic,
                        delivery_customer_gstnno = item.delivery_customer_gstnno,
                        delivery_Address = item.delivery_Address,
                        delivery_customer_guid = item.delivery_customer_guid,
                        Delivery_Destination_VaultIn_Branchid = item.Delivery_Destination_VaultIn_Branchid,
                        Transitbranch = item.Transitbranch,
                        hsncode = item.hsncode,
                        Typeofdelivery = item.Typeofdelivery,
                        vehicleno = item.vehicleno,
                        delivery_customer_name = item.delivery_customer_name,
                        DeliveryCity = item.DeliveryCity,
                        contentqty = 1,
                        shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                        action = actionInvoice,

                    });
                }
                var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);

                shipobj.billofentry = shipment.billofentry;

                shipobj.branchid = shipment.branchid;
                shipobj.mawbno = shipment.mawbno;
                shipobj.invoiceno = shipment.invoiceno;
                shipobj.mawbdate = shipment.date_of_req;
                shipobj.pickupdate = shipment.collectionDate;

                shipobj.netweight = Convert.ToDecimal(shipment.netweight);
                shipobj.contentqty = shipment.contentqty;
                shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
                shipobj.noofpackages = shipment.noofpackages;

                shipobj.commoditygroup_Guid = shipment.commoditygroup_Guid;
                //shipobj.routeno_pickup = shipment.routeno;
                shipobj.custodian1name_domestic = shipment.Custodian;
                shipobj.vehicleno = shipment.vehicle;
                shipobj.customevalue = shipment.shipmentvalue;
                shipobj.sealno = shipment.sealno;
                shipobj.liablitycoverdby = shipment.Liability;
                shipobj.billofentry = shipment.billofentry;
                shipobj.invoicetype = shipment.invoicetype;
                shipobj.remarks = shipment.remarks;
                shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                shipobj.shipperaddress = shipment.shipperaddress;
                shipobj.primarypickup = shipment.primarypickup;
                shipobj.primarypickupbranchid = shipment.primarypickupbranchid;
                shipobj.gstno = shipment.gstno;
                shipobj.Docketno = shipment.docketno;
                shipobj.ispackinglistrequired = shipment.ispackinglistrequired;
                shipobj.wetrequired = shipment.wetrequired;
                shipobj.isThisRoundTrip = shipment.isThisRoundTrip;
                shipobj.isthisclubmovement = shipment.isthisclubmovement; //added by priyanka on 11-07-2024 for club movement

                if (shipment.routeno == null || shipment.routeno == "")
                {
                    shipobj.routeno_pickup = "0";
                }
                else
                {
                    shipobj.routeno_pickup = shipment.routeno;
                }
                if (shipment.primaryGuid == null || shipment.primaryGuid == "")
                {
                    shipobj.primaryGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.primaryGuid = shipment.primaryGuid;
                }
                //added by priyanka on 11-07-2024 for club movement
                if (shipment.ClubGuid == null || shipment.ClubGuid == "")
                {
                    shipobj.ClubGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.ClubGuid = shipment.ClubGuid;
                }
                //end
                if (shipment.shipper_customer_Guid != null && shipment.shipper_customer_Guid != "")
                {
                    shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                }
                else
                {
                    shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }


                DateTime dtdateofreq = DateTime.ParseExact(shipment.date_of_req, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.executiondate = dtdateofreq.ToString("MM'/'dd'/'yyyy");

                DateTime dtcollectionDate = DateTime.ParseExact(shipment.collectionDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.pickupdate = dtcollectionDate.ToString("MM'/'dd'/'yyyy");

                //DateTime invoicedate = DateTime.ParseExact(shipment.invoicedate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                //shipobj.mawbdate = invoicedate.ToString("MM'/'dd'/'yyyy");

                DateTime invoicedate;
                if (!string.IsNullOrEmpty(shipment.invoicedate))
                {
                    invoicedate = DateTime.ParseExact(shipment.invoicedate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.mawbdate = invoicedate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.mawbdate = "";
                }

                DateTime dtbrinkssealDate;
                if (!string.IsNullOrEmpty(shipment.billEntryDate))
                {
                    dtbrinkssealDate = DateTime.ParseExact(shipment.billEntryDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.billEntryDate = dtbrinkssealDate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.billEntryDate = "";
                }

                // Updated on 18/06/2024
                if (shipment.grossweight_UOM_Guid != null)
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.netweight_UOM_Guid != null)
                {
                    shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
                }
                else
                {
                    shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.BillToCustomer != null)
                {
                    shipobj.BillToCustomer = new Guid(shipment.BillToCustomer);
                }
                else
                {
                    shipobj.BillToCustomer = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
                shipobj.hawbno = "12345";
                shipobj.action = "NEW";
              
                DataTable dtshipment = new DataTable();
                dtshipment = CreateDataTableFromObject(shipobj);

                var dt_pack = _shipmentmodel.CreateDataTable(obj);

                if (dt_pack != null)
                {
                    dt_pack.Columns.Remove("weight_UOM_Guid");
                    dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                    dt_pack.Columns.Remove("shipment_commodity_id");
                    foreach (DataRow dr in dt_pack.Rows)
                    {
                        dr["shipmentid_Guid"] = shipperid;
                        dr["hawbid_Guid"] = HAWID;
                    }
                }
                int statusid = Convert.ToInt32(2);

                var data = _shipmentmodel.Insert_SaveDarftShipmentDomestic(shipperid, shipment.branchid, shipobj.mawbno, shipobj.invoiceno, shipobj.mawbdate, shipobj.pickupdate, shipobj.netweight, shipobj.contentqty, shipobj.customevalue, shipobj.grossweight, shipobj.noofpackages, shipobj.commoditygroup_Guid, shipobj.routeno_pickup, shipobj.custodian1name_domestic, shipobj.vehicleno, shipobj.sealno, shipobj.liablitycoverdby, shipobj.billofentry, shipobj.invoicetype, shipobj.remarks, shipobj.shipper_customer_Guid, shipobj.netweight_UOM_Guid, shipobj.grossweight_UOM_Guid, shipobj.BillToCustomer, shipobj.shipperaddress, shipobj.primarypickup, shipobj.primarypickupbranchid, shipobj.gstno, shipobj.Docketno, shipobj.billEntryDate, shipobj.ispackinglistrequired, shipobj.wetrequired, shipobj.isThisRoundTrip, shipobj.primaryGuid, shipobj.executiondate, multipleInvoicedt, dt_pack, statusid);

                if (data["ReturnStatus"] == "Success")
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Insert_ApprovedShipmentDomestic()
        {
            try
            {
                var shipment1 = Request.Form["shipment"];
                var objHAWB1 = Request.Form["objHAWB"];
                string shipperid = Request.Form["shipperid"]; ;
                string HAWID = Request.Form["HAWID"];
                var obj1 = Request.Form["obj"];
                var weightdifference1 = Request.Form["weightdifference"];
                weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
                decimal weightdifference = Convert.ToDecimal(weightdifference1);
                var weightdifferenceremark = Request.Form["weightdifferenceremark"];
                weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

                ShipmentModel.ShipDetailModel.DomesticShipmentViewmodel shipment = JsonConvert.DeserializeObject<DomesticShipmentViewmodel>(shipment1);
                List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);

                ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.DomesticTblShipmentMaster();
                List<ShipmentModel.DomesticMultipleInvoiceviewmodel> multipleInvoiceList = new List<ShipmentModel.DomesticMultipleInvoiceviewmodel>();

                string res = "";
                var ship = shipment;

                shipobj.shipmentid = Guid.NewGuid();

                string shipid = Convert.ToString(shipobj.shipmentid);


                if ((shipment.shipmentid) != null)
                {
                    shipid = shipment.shipmentid;
                    shipobj.shipmentid = new Guid(shipment.shipmentid);
                }
                else
                {
                    shipobj.shipmentid = Guid.NewGuid();
                }




                Dictionary<string, Guid> invoiceNoWithGUID = new Dictionary<string, Guid>();
                var milist = shipment.multiple_invoice_list;
                foreach (var item in milist)
                {
                    string actionInvoice = "New";
                    if (item.shipmentinvoiceid.ToString() != "" && item.shipmentinvoiceid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        invoiceNoWithGUID[item.invoiceno] = item.shipmentinvoiceid;
                    }
                    Guid _shipmentinvoiceid = new Guid();
                    if (invoiceNoWithGUID.ContainsKey(item.invoiceno))
                    {
                        _shipmentinvoiceid = invoiceNoWithGUID[item.invoiceno];
                        actionInvoice = "Update";
                    }
                    else
                    {
                        _shipmentinvoiceid = Guid.NewGuid();
                        invoiceNoWithGUID[item.invoiceno] = _shipmentinvoiceid;
                    }
                    Guid _shipmentinvoicecommodityid = new Guid();
                    string actionCommodity = "New";
                    if (item.shipmentInvocecommodityid.ToString() != "" && item.shipmentInvocecommodityid.ToString() != "00000000-0000-0000-0000-000000000000")
                    {
                        _shipmentinvoicecommodityid = item.shipmentInvocecommodityid;
                        actionCommodity = "Update";
                    }
                    else
                    {
                        _shipmentinvoicecommodityid = Guid.NewGuid();
                    }
                    multipleInvoiceList.Add(new DomesticMultipleInvoiceviewmodel()
                    {
                        shipmentinvoiceid = _shipmentinvoiceid,
                        commoditytypied = item.commoditytypied,

                        invoiceno = item.invoiceno,
                        invoicedate = item.invoicedate.Year == 1 ? DateTime.Now : item.invoicedate,
                        invoicedate1 = item.invoicedate1,
                        invoicevalue = item.invoicevalue,
                        commodityQtyType = item.commodityQtyType,
                        noofqty = item.noofqty,
                        netweight = item.netweight,
                        modeoftransport_domestic = item.modeoftransport_domestic,
                        delivery_customer_gstnno = item.delivery_customer_gstnno,
                        delivery_Address = item.delivery_Address,
                        delivery_customer_guid = item.delivery_customer_guid,
                        Delivery_Destination_VaultIn_Branchid = item.Delivery_Destination_VaultIn_Branchid,
                        Transitbranch = item.Transitbranch,
                        hsncode = item.hsncode,
                        Typeofdelivery = item.Typeofdelivery,
                        vehicleno = item.vehicleno,
                        delivery_customer_name = item.delivery_customer_name,
                        DeliveryCity = item.DeliveryCity,
                        shipmentInvocecommodityid = _shipmentinvoicecommodityid,
                        contentqty = 1,
                        action = actionInvoice,
                    });
                }
                var multipleInvoicedt = _shipmentmodel.CreateDataTable(multipleInvoiceList);





                if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
                {
                    shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                }
                else
                {
                    shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
                {
                    shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
                }
                else
                {
                    shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.billofentry = shipment.billofentry;


                shipobj.mawbno = shipment.mawbno;

                if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
                {
                    shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
                }
                else
                {
                    shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
                {
                    shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
                }
                else
                {
                    shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                //if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
                //{
                //    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                //}
                //else
                //{
                //    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                //}
                if (shipment.primaryGuid == null || shipment.primaryGuid == "")
                {
                    shipobj.primaryGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.primaryGuid = shipment.primaryGuid;
                }

                shipobj.branchid = shipment.branchid;
                shipobj.mawbno = shipment.mawbno;
                shipobj.invoiceno = shipment.invoiceno;
                shipobj.mawbdate = shipment.date_of_req;
                shipobj.pickupdate = shipment.collectionDate;

                shipobj.netweight = Convert.ToDecimal(shipment.netweight);
                shipobj.contentqty = shipment.contentqty;
                shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
                shipobj.noofpackages = shipment.noofpackages;

                shipobj.commoditygroup_Guid = shipment.commoditygroup_Guid;
                //shipobj.routeno_pickup = shipment.routeno;
                shipobj.custodian1name_domestic = shipment.Custodian;
                shipobj.vehicleno = shipment.vehicle;
                shipobj.customevalue = shipment.shipmentvalue;
                shipobj.sealno = shipment.sealno;
                shipobj.liablitycoverdby = shipment.Liability;
                shipobj.invoicetype = shipment.invoicetype;
                shipobj.remarks = shipment.remarks;
                shipobj.shipperaddress = shipment.shipperaddress;
                shipobj.primarypickup = shipment.primarypickup;
                shipobj.primarypickupbranchid = shipment.primarypickupbranchid;
                shipobj.Docketno = shipment.docketno;
                shipobj.ispackinglistrequired = shipment.ispackinglistrequired;
                shipobj.wetrequired = shipment.wetrequired;
                shipobj.isThisRoundTrip = shipment.isThisRoundTrip;
                // shipobj.primaryGuid = shipment.primaryGuid;
                shipobj.isthisclubmovement = shipment.isthisclubmovement; //added by priyanka on 11-07-2024 for club movement

                if (shipment.routeno == null || shipment.routeno == "")
                {
                    shipobj.routeno_pickup = "0";
                }
                else
                {
                    shipobj.routeno_pickup = shipment.routeno;
                }
                if (shipment.primaryGuid == null || shipment.primaryGuid == "")
                {
                    shipobj.primaryGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.ClubGuid = shipment.ClubGuid;
                }
                //added by priyanka on 11-07-2024 for club movement
                if (shipment.ClubGuid == null || shipment.ClubGuid == "")
                {
                    shipobj.ClubGuid = "00000000-0000-0000-0000-000000000000";
                }
                else
                {
                    shipobj.ClubGuid = shipment.ClubGuid;
                }
                //end

                DateTime dtdateofreq = DateTime.ParseExact(shipment.date_of_req, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.executiondate = dtdateofreq.ToString("MM'/'dd'/'yyyy");

                DateTime dtcollectionDate = DateTime.ParseExact(shipment.collectionDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                shipobj.pickupdate = dtcollectionDate.ToString("MM'/'dd'/'yyyy");

                DateTime invoicedate;
                if (!string.IsNullOrEmpty(shipment.invoicedate))
                {
                    invoicedate = DateTime.ParseExact(shipment.invoicedate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.mawbdate = invoicedate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.mawbdate = "";
                }


                DateTime dtbrinkssealDate;
                if (!string.IsNullOrEmpty(shipment.billEntryDate))
                {
                    dtbrinkssealDate = DateTime.ParseExact(shipment.billEntryDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.billEntryDate = dtbrinkssealDate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.billEntryDate = "";
                }

                // Updated on 18/06/2024
                if (shipment.grossweight_UOM_Guid != null)
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.netweight_UOM_Guid != null)
                {
                    shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
                }
                else
                {
                    shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (shipment.BillToCustomer != null)
                {
                    shipobj.BillToCustomer = new Guid(shipment.BillToCustomer);
                }
                else
                {
                    shipobj.BillToCustomer = new Guid("00000000-0000-0000-0000-000000000000");
                }
                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.invoicevalue = shipment.invoicevalue; //Convert.ToDouble(0);
                shipobj.hawbno = "12345";
                shipobj.action = "NEW";
               
                DataTable dtshipment = new DataTable();
                dtshipment = CreateDataTableFromObject(shipobj);

                int statusid = Convert.ToInt32(4);

                //Packing List 


                var dt_pack = _shipmentmodel.CreateDataTable(obj);
                if (dt_pack != null)
                {

                    dt_pack.Columns.Remove("weight_UOM_Guid");
                    dt_pack.Columns.Remove("shipment_commodity_id");
                    dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                    foreach (DataRow dr in dt_pack.Rows)
                    {
                        dr["shipmentid_Guid"] = shipperid;
                        dr["hawbid_Guid"] = HAWID;
                    }
                }


                var data = _shipmentmodel.Insert_SaveDarftShipmentDomestic(shipperid, shipment.branchid, shipobj.mawbno, shipobj.invoiceno, shipobj.mawbdate, shipobj.pickupdate, shipobj.netweight, shipobj.contentqty, shipobj.customevalue, shipobj.grossweight, shipobj.noofpackages, shipobj.commoditygroup_Guid, shipobj.routeno_pickup, shipobj.custodian1name_domestic, shipobj.vehicleno, shipobj.sealno, shipobj.liablitycoverdby, shipobj.billofentry, shipobj.invoicetype, shipobj.remarks, shipobj.shipper_customer_Guid, shipobj.netweight_UOM_Guid, shipobj.grossweight_UOM_Guid, shipobj.BillToCustomer, shipobj.shipperaddress, shipobj.primarypickup, shipobj.primarypickupbranchid, shipobj.gstno, shipobj.Docketno, shipobj.billEntryDate, shipobj.ispackinglistrequired, shipobj.wetrequired, shipobj.isThisRoundTrip, shipobj.primaryGuid, shipobj.executiondate, multipleInvoicedt, dt_pack, statusid);

                if (data["ReturnStatus"] == "Success")
                {
                    var emailBody = new StringBuilder();

                    foreach (var item in multipleInvoiceList)
                    {
                        MailMessage mailMessage = new MailMessage();
                        var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                        var to = ConfigurationManager.AppSettings["ToEmailId"].ToString();

                        mailMessage.From = new MailAddress(from);
                        mailMessage.To.Add(to);

                        string greeting = "Dear Customer,";

                        string InvoiceDate = item.invoicedate.ToString("dd-MM-yyyy");

                        string mailBody = greeting + "\n\n";
                        mailBody += "Shipment has been created and approved.\n\n";
                        mailBody += "Invoice Number : " + item.invoiceno + "\n";
                        mailBody += "Invoice Date : " + InvoiceDate + "\n";
                        mailBody += "Invoice Value : " + item.invoicevalue + "\n";
                        mailBody += "Commodity Type : " + weightdifferenceremark + "\n";
                        mailBody += "Sub Commodity : " + item.commodityQtyType + "\n\n";
                        mailBody += " Weight :" + item.netweight + "\n";
                        mailBody += " Quantity :" + item.noofqty + "\n\n";
                        mailBody += "Regards,\nBrinks India Pvt. Ltd.\n\nThis is an automatically generated email – please do not reply to it.";

                        mailMessage.Subject = "Shipment Inv. No " + item.invoiceno + " / " + InvoiceDate + " - Created";
                        mailMessage.Body = mailBody;

                        string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                        SmtpClient Smtp_Server = new SmtpClient();
                        System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                        Smtp_Server.UseDefaultCredentials = false;
                        Smtp_Server.Host = smtpServer;
                        Smtp_Server.Port = 25;
                        Smtp_Server.EnableSsl = false;
                        Smtp_Server.Timeout = 1000000;

                        try
                        {
                            Smtp_Server.Send(mailMessage);
                            Console.WriteLine("Email sent successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error sending email: " + ex.Message);
                        }
                    }

                    return Json(data["RetShipmentGuid"], JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(data["ReturnStatus"], JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult getMultipleInvoiceShipmentDataOBDomestic(string shipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            Guid Shipmentid = new Guid(shipmentId);
            List<string> list = new List<string>();
            var res = _shipmentmodel.getMultipleInvoiceShipmentDataOBDOM(Shipmentid);
            return Json(res.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        //WMSDOM
        public ActionResult getMultipleInvoiceShipmentDataDomestic(string shipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            Guid Shipmentid = new Guid(shipmentId);
            List<string> list = new List<string>();
            var res = _shipmentmodel.getMultipleInvoiceShipmentDataDOM(Shipmentid);
            return Json(res.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public IEnumerable<ShipmentModel.DomesticMultipleInvoiceviewmodel> MyInvoicelistDOM(string shipmentId)
        {
            var data = _shipmentmodel.getInvoiceListDataDOM(shipmentId);
            return data;
        }
        public JsonResult GetRoutelist(string collectionDate, string branchId)
        {
            DateTime dt = Convert.ToDateTime(collectionDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            collectionDate = dt.ToString("MM/dd/yyyy");
            try
            {
                if (collectionDate != "Invalid Date")
                {

                }
                else
                {

                    collectionDate = DateTime.Now.ToString("MM'/'dd'/'yyyy");
                }
                //string branchId = SessionParam.User_BranchIDs;
                //var route = _deliverymodel.GetRouteList(branchid);
                //return Json(route.Select(c => new { routeid = c.routeid, routeno = c.routeno }), JsonRequestBehavior.AllowGet);
                string urlParameters = "?branchId=" + branchId + "&runDate=" + collectionDate;
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIURL"].ToString() + "eRouting/GetRouteWMS");

                client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = client.GetAsync(urlParameters).Result;
                if (response.IsSuccessStatusCode)
                {
                    var dataObjects = response.Content.ReadAsStringAsync().Result;
                    List<RouteList> businessunits = JsonConvert.DeserializeObject<List<RouteList>>(dataObjects);
                    client.Dispose();
                    RouteList a = new RouteList()
                    {
                        routeid = "00000000-0000-0000-0000-000000000000",
                        routeno = "0"
                    };
                    businessunits.Add(a);

                    return Json(businessunits.Select(c => new { routeid = c.routeid, routeno = c.routeno }).OrderBy(c => Convert.ToInt32(c.routeno)), JsonRequestBehavior.AllowGet);
                    //return Json(dataObjects, JsonRequestBehavior.AllowGet);
                }
                return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult getShipmentDetailsDOM(string shipmentID)
        {
            try
            {
                List<string> res = new List<string>();
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _shipmentmodel.GetShipmentDetailForEDITDOM(shipmentID);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                //JsonResult jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                //jsonResult.MaxJsonLength = 8675309;
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);

            }
        }

        //domestic customer creation 
        public ActionResult DomesticCustomerCreation()
        {
            return View();
        }

        public ActionResult GetBranchForEOD([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetBranchDetailEOD().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public IEnumerable<BranchList_ViewModel> GetBranchDetailEOD()
        {
            string branchId = SessionParam.User_BranchIDs;
            var list = _shipmentmodel.GetBranchDetailEOD(branchId);
            return list;
        }

        [HttpPost]
        public JsonResult ShipStatusExport(string shipid)
        {
            var data = _shipmentmodel.ShipStatusExport(shipid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult Status_ExportShipment()
        {
            return View();
        }
        public FileResult PODDownloadForExportShipment(string filename, string path)
        {
            // string path = ConfigurationManager.AppSettings["UploadFilePath"];
            //string fname = Path.Combine(path, filename);
            byte[] fileBytes = System.IO.File.ReadAllBytes(path);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
        public ActionResult ShipmentDeals()
        {
            var res = GetTableCount();
            if (res != null)
            {
                ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
                ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
                ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
                ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
                ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
                ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            }
            return View();
        }
        public ActionResult ShipmentDealCreation(string dealId, string ETFShipmentID)
        {
            ViewBag.DealId = dealId;
            ViewBag.ETFShipmentID = ETFShipmentID;
            return View();
        }
        public ActionResult GenerateQRCodeETF()
        {
            return View();
        }
        public JsonResult GetMutualFund()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblMutualFund();
                return Json(coGroup.Select(c => new { guid = c.guid, MutualFund_Code = c.MutualFund_Code, MutualFund_Name = c.MutualFund_Name }).OrderBy(c => c.MutualFund_Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult GetByPalletBox(Guid MutualFund, int branchId)
        {
            List<PalletBoxModel> GetDataPalletBoxETF = new List<PalletBoxModel>();
            GetDataPalletBoxETF = _shipmentmodel.GetPalletBoxETFDetail(MutualFund, branchId);
            var res = Json(GetDataPalletBoxETF, JsonRequestBehavior.AllowGet);
            res.MaxJsonLength = int.MaxValue;
            return res;
        }
        public ActionResult GetByRack(Guid MutualFund, int branchId)
        {
            List<RackModelcs> GetDataRackETF = new List<RackModelcs>();
            GetDataRackETF = _shipmentmodel.GetrackETFDetail(MutualFund, branchId);
            var res = Json(GetDataRackETF, JsonRequestBehavior.AllowGet);
            res.MaxJsonLength = int.MaxValue;
            return res;
        }
        public ActionResult GetQRCodeTypes()
        {
            var qrCodeTypes = new List<SelectListItem>
            {
                    new SelectListItem { Text = "By Rack", Value = "rdbRack" },
                    new SelectListItem { Text = "By Pallet/Box", Value = "rdbPalletbox" }
            };

            return Json(qrCodeTypes, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShipmentDealsOut()
        {
            var res = GetTableCount();
            if (res != null)
            {
                ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
                ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
                ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
                ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
                ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
                ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            }
            return View();
        }
        public JsonResult GetCommoList(int? branchid, string custodianId, string MumutualfundId)
        {
            try
            {
                int branchIdValue = branchid ?? 0;
                string custodianIdValue = string.IsNullOrEmpty(custodianId) ? null : custodianId;
                string mutualFundIdValue = string.IsNullOrEmpty(MumutualfundId) ? null : MumutualfundId;
                var coGroup = _shipmentmodel.GetTblCommodity(branchIdValue, custodianIdValue, mutualFundIdValue);
                return Json(coGroup.Select(c => new { guid = c.guid, Name = c.Name }).OrderBy(c => c.Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetAuParty()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblAuParty();
                var jsonResult = Json(coGroup.Select(c => new { guid = c.guid, Customer_Code = c.Customer_Code, Customer_Name = c.Customer_Name }), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetCustodian()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblCustodians();
                return Json(coGroup.Select(c => new { guid = c.guid, Custodian_Code = c.Custodian_Code, Custodian_Name = c.Custodian_Name }).OrderBy(c => c.Custodian_Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult ShipmentDealOutCreation(string DealId)
        {
            ViewBag.response = DealId;

            return View();
        }
        public ActionResult ViewRack_pallet()
        {
            return View();
        }
        public ActionResult ViewOrNewPalletRack()
        {
            List<ViewOrNewPalletModel> PalletListData = new List<ViewOrNewPalletModel>();
            PalletListData = GetPalletRackData();
            var jsonResult = Json(PalletListData, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public List<ViewOrNewPalletModel> GetPalletRackData()
        {
            List<ViewOrNewPalletModel> PalletListData = new List<ViewOrNewPalletModel>();
            PalletListData.Add(new ViewOrNewPalletModel
            {
                Pallet_Guid = Guid.NewGuid(),
                custodian = "SBI SG",
                mutualfund = "KOTAK",
                Athrizeparty = "AUGMENT",
                Rack_Number = "Rack001",
                Pallet_Number = "Pallet01",
                rackweight = "2500 KG",
                Available_Weight = 83,
                pallet_weight = "1 Tones",
                pallet_qty = "33"

            });
            PalletListData.Add(new ViewOrNewPalletModel
            {
                Pallet_Guid = Guid.NewGuid(),
                custodian = "SBI SG",
                mutualfund = "KOTAK",
                Athrizeparty = "AUGMENT",
                Rack_Number = "Rack002",
                Pallet_Number = "Pallet02",
                rackweight = "500 KG",
                Available_Weight = 83,
                pallet_weight = "1 Tones",
                pallet_qty = "33"
            });
            PalletListData.Add(new ViewOrNewPalletModel
            {
                Pallet_Guid = Guid.NewGuid(),
                custodian = "SBI SG",
                mutualfund = "KOTAK",
                Athrizeparty = "AUGMENT",
                Rack_Number = "Rack003",
                Pallet_Number = "Pallet03",
                rackweight = "2500 KG",
                Available_Weight = 83,
                pallet_weight = "500 KG",
                pallet_qty = "17"
            });
            PalletListData.Add(new ViewOrNewPalletModel
            {
                Pallet_Guid = Guid.NewGuid(),
                custodian = "SBI SG",
                mutualfund = "KOTAK",
                Athrizeparty = "AUGMENT",
                Rack_Number = "Rack004",
                Pallet_Number = "Pallet04",
                rackweight = "500 KG",
                Available_Weight = 83,
                pallet_weight = "500 KG",
                pallet_qty = "17"
            });
            PalletListData.Add(new ViewOrNewPalletModel
            {
                Pallet_Guid = Guid.NewGuid(),
                custodian = "SBI SG",
                mutualfund = "KOTAK",
                Athrizeparty = "AUGMENT",
                Rack_Number = "Rack005",
                Pallet_Number = "Pallet05",
                rackweight = "2500 KG",
                Available_Weight = 83,
                pallet_weight = "500 KG",
                pallet_qty = "17"
            });

            return PalletListData;
        }

        public ActionResult DomesticClubShipment()
        {
            return View();
        }
        public JsonResult GetClubListing([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                List<ClubShpmentListing> ClubListing = new List<ClubShpmentListing>();
                ClubListing.Add(new ClubShpmentListing
                {
                    Customer = "ICICI BANK",
                    NoOfInvoiceClubbed = 2,
                    ClubbedOn = "20:00",
                    ClubbedBy = "Archna"
                });
                ClubListing.Add(new ClubShpmentListing
                {
                    Customer = "ICICI BANK",
                    NoOfInvoiceClubbed = 3,
                    ClubbedOn = "20:20",
                    ClubbedBy = "Archna"
                });
                var jsonResult = Json(ClubListing.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public ActionResult ClubShipment(string headerid)
        {
            ViewBag.clubHeaderId = headerid;
            return View();
        }
       

        public ActionResult AuthPartyDetailearch()
        {
            return View();
        }

        public ActionResult GetCustomerListClubMovemet(string CustomerName)
        {
            List<string> res = new List<string>();

            var data = _shipmentmodel.GetCustomerListClubbedMovementDOM(CustomerName);
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult AuthPartyDetailearchDO()
        {
            return View();
        }

        public ActionResult DealDeleteWindow(string dealsList)
        {
            List<string> dealListData = new List<string>();

            if (!string.IsNullOrEmpty(dealsList))
            {
                try
                {
                    var dealArray = JsonConvert.DeserializeObject<JArray>(dealsList);

                    if (dealArray != null && dealArray.Count > 0)
                    {
                        var dealObj = dealArray[0];

                        dealListData.Add(dealObj["dealid"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Custodian"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Mfname"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Commodity"]?.ToString() ?? "");
                        dealListData.Add(dealObj["dealno"]?.ToString() ?? "");
                        dealListData.Add(dealObj["dealdate"]?.ToString() ?? "");
                        dealListData.Add(dealObj["qty"]?.ToString() ?? "");
                        dealListData.Add(dealObj["weight"]?.ToString() ?? "");
                        dealListData.Add(dealObj["branchname"]?.ToString() ?? "");
                        dealListData.Add(dealObj["SubCommodity"]?.ToString() ?? "");
                    }
                }
                catch (Exception ex)
                {
                    // Handle any deserialization errors
                    dealListData.Add("Error: " + ex.Message);
                }
            }

            ViewBag.DealLsit = dealListData;
            return View();
        }
        public JsonResult GetDeletRejectReason()
        {
            try
            {
                var coGroup = _shipmentmodel.GetReason();
                var jsonResult = Json(coGroup.Select(c => new { reasonid = c.reasonid, reason = c.reason }), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult DeleteDealRecord()
        {
            try
            {

                string DealId1 = Request.Form["DealId"];
                Guid DealId = Guid.Parse(DealId1);
                string Reason1 = Request.Form["Reason"];
                int Reason = int.Parse(Reason1);
                string Reamrks = Request.Form["Reamrks"];

                var Data = _shipmentmodel.DeleteDealInRecord(DealId, Reason, Reamrks);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }

        }
        public ActionResult DealCancelWindow(string dealsList)
        {
            List<string> dealListData = new List<string>();

            if (!string.IsNullOrEmpty(dealsList))
            {
                try
                {
                    var dealArray = JsonConvert.DeserializeObject<JArray>(dealsList);

                    if (dealArray != null && dealArray.Count > 0)
                    {
                        var dealObj = dealArray[0];

                        dealListData.Add(dealObj["dealid"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Custodian"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Mfname"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Commodity"]?.ToString() ?? "");
                        dealListData.Add(dealObj["dealno"]?.ToString() ?? "");
                        dealListData.Add(dealObj["dealdate"]?.ToString() ?? "");
                        dealListData.Add(dealObj["qty"]?.ToString() ?? "");
                        dealListData.Add(dealObj["weight"]?.ToString() ?? "");
                        dealListData.Add(dealObj["branchname"]?.ToString() ?? "");
                        dealListData.Add(dealObj["SubCommodity"]?.ToString() ?? "");
                    }
                }
                catch (Exception ex)
                {
                    // Handle any deserialization errors
                    dealListData.Add("Error: " + ex.Message);
                }
            }

            ViewBag.DealLsit = dealListData;
            return View();
        }
        public JsonResult GetCancelRejectReason()
        {
            try
            {
                var coGroup = _shipmentmodel.GetCancelReason();
                var jsonResult = Json(coGroup.Select(c => new { reasonid = c.reasonid, reason = c.reason }), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult DealRejectWindow(string dealsList)
        {
            List<string> dealListData = new List<string>();

            if (!string.IsNullOrEmpty(dealsList))
            {
                try
                {
                    var dealArray = JsonConvert.DeserializeObject<JArray>(dealsList);

                    if (dealArray != null && dealArray.Count > 0)
                    {
                        var dealObj = dealArray[0];

                        dealListData.Add(dealObj["dealid"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Custodian"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Mfname"]?.ToString() ?? "");
                        dealListData.Add(dealObj["Commodity"]?.ToString() ?? "");
                        dealListData.Add(dealObj["dealno"]?.ToString() ?? "");
                        dealListData.Add(dealObj["dealdate"]?.ToString() ?? "");
                        dealListData.Add(dealObj["qty"]?.ToString() ?? "");
                        dealListData.Add(dealObj["weight"]?.ToString() ?? "");
                        dealListData.Add(dealObj["branchname"]?.ToString() ?? "");
                        dealListData.Add(dealObj["SubCommodity"]?.ToString() ?? "");
                    }
                }
                catch (Exception ex)
                {
                    // Handle any deserialization errors
                    dealListData.Add("Error: " + ex.Message);
                }
            }

            ViewBag.DealLsit = dealListData;
            return View();
        }
        public JsonResult GetRejectReason()
        {
            try
            {
                var coGroup = _shipmentmodel.GetRejectReason();
                var jsonResult = Json(coGroup.Select(c => new { reasonid = c.reasonid, reason = c.reason }), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetReprtType([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                string custodianid = Request.Form["custodianid"];
                string InventoryDate = Request.Form["InventoryDate"];
                DateTime dt = Convert.ToDateTime(InventoryDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryDate = dt.ToString("MM/dd/yyyy");
                string ReportType = Request.Form["ReportType"];

                var data = _shipmentmodel.GetReportType(custodianid, InventoryDate, ReportType);

                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult SendReport_ETF()
        {
            return View();
        }
        public JsonResult SearchClubShipDOMnDetails(ClubMovementSearchDOM obj, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {

                if (string.IsNullOrEmpty(obj.FromDate))
                {
                    obj.FromDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    DateTime dt = Convert.ToDateTime(obj.FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.FromDate = dt.ToString("dd/MM/yyyy");
                }


                if (string.IsNullOrEmpty(obj.ToDate))
                {
                    obj.ToDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    DateTime dt = Convert.ToDateTime(obj.ToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.ToDate = dt.ToString("dd/MM/yyyy");
                }

                if (obj.StatusId != null && obj.StatusId.ToUpper() == "ALL")
                {
                    obj.StatusId = "ALL";
                }
                else if (string.IsNullOrEmpty(obj.StatusId))
                {
                    obj.StatusId = "ALL";
                }

                var data = _shipmentmodel.GetSerachClubbedMovement(obj);
                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult clientDetailsCSearch()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GetClubbedShipHeaderDataEdit(long clubmovementheaderid)
        {
            try
            {
                List<string> res = new List<string>();
                var obj = _shipmentmodel.GetShipmentDataClubShip(clubmovementheaderid);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNetForDateFormate(obj.Tables[i]));
                }

                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);

            }
        }
        public string DataTableToJSONWithJSONNetForDateFormate(DataTable table)
        {
            var settings = new JsonSerializerSettings
            {
                DateFormatString = "dd-MM-yyyy",
                Converters = new List<JsonConverter> { new IsoDateTimeConverter { DateTimeFormat = "dd-MM-yyyy" } }
            };

            var rows = new List<Dictionary<string, object>>();

            foreach (DataRow row in table.Rows)
            {
                var fields = new Dictionary<string, object>();
                foreach (DataColumn col in table.Columns)
                {
                    var value = row[col];
                    if (value != DBNull.Value && value is DateTime)
                    {
                        fields[col.ColumnName] = ((DateTime)value).ToString("dd-MM-yyyy");
                    }
                    else
                    {
                        fields[col.ColumnName] = value == DBNull.Value ? null : value;
                    }
                }
                rows.Add(fields);
            }

            return JsonConvert.SerializeObject(rows, settings);
        }
        [HttpPost]
        public JsonResult ClubbedMovement([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                string clubmovementheaderid_edit1 = Request.Form["clubmovementheaderid"];
                long clubmovementheaderid;

                if (!long.TryParse(clubmovementheaderid_edit1, out clubmovementheaderid))
                {
                    return Json(new { ReturnStatus = "Failed", Retmessage = "Invalid clubmovementheaderid format" });
                }

                var data = _shipmentmodel.GetClubMovement(clubmovementheaderid);

                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult SearchClubShipmentDetails(ClubShipSearch obj, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {

                if (obj.ShipmentDate != "" && obj.ShipmentDate != null)
                {
                    DateTime dt = Convert.ToDateTime(obj.ShipmentDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.ShipmentDate = dt.ToString("MM/dd/yyyy");
                }

                if (obj.Type == null)
                {
                    obj.Type = "ALL";
                }

                if (obj.BillToCustGuid == Guid.Empty)
                {
                    obj.BillToCustGuid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                var data = _shipmentmodel.GetSerachClubShip(obj);

                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult clientDetailsCSForBillingCust()
        {
            //ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            return View();
        }
        public ActionResult clientDetailsCS()
        {
            //ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            return View();
        }
        public JsonResult InsertClubShipMovement()
        {
            try
            {
                string clubmovementheaderid_edit1 = Request.Form["clubmovementheaderid_edit"];
                long clubmovementheaderid_edit = 0;

                if (!string.IsNullOrEmpty(clubmovementheaderid_edit1))
                {
                    if (!long.TryParse(clubmovementheaderid_edit1, out clubmovementheaderid_edit))
                    {
                        return Json(new { result = "Invalid Club movement header ID format", message = "Error" }, JsonRequestBehavior.AllowGet);
                    }
                }

                string DeliverOrderIDForClubShipment1 = Request.Form["DeliverOrderIDForClubShipment"];
                List<ShipmentModel.gridDeliveryOrderIDClubMovement> RT = JsonConvert.DeserializeObject<List<ShipmentModel.gridDeliveryOrderIDClubMovement>>(DeliverOrderIDForClubShipment1);
                var DeliverOrderIDForClubShipment = _shipmentmodel.CreateDataTable(RT);

                string BranchID1 = Request.Form["branchId"];
                int branchId = int.Parse(BranchID1);

                string BillToCustomer1 = Request.Form["BillToCustomer"];
                Guid BillToCustomer = Guid.Parse(BillToCustomer1);
                string customer_group_guid1 = Request.Form["customer_group_guid"];
                Guid customer_group_guid = Guid.Parse(customer_group_guid1);

                string movementdate1 = Request.Form["movementdate"];
                DateTime parsedDate = DateTime.ParseExact(movementdate1, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                string movementdate = parsedDate.ToString("MM-dd-yyyy");

                string remarks = Request.Form["remarks"];
                string add_edit = Request.Form["add_edit"];

                var result = _shipmentmodel.InsertClbShipment(clubmovementheaderid_edit, DeliverOrderIDForClubShipment, branchId, BillToCustomer, customer_group_guid, movementdate, remarks, add_edit);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult UpdateClubShipMovement()
        {
            try
            {
                string clubmovementheaderid_edit1 = Request.Form["clubmovementheaderid_edit"];
                long clubmovementheaderid_edit = 0;


                if (!string.IsNullOrEmpty(clubmovementheaderid_edit1))
                {
                    if (!long.TryParse(clubmovementheaderid_edit1, out clubmovementheaderid_edit))
                    {
                        return Json(new { result = "Invalid Club movement header ID format", message = "Error" }, JsonRequestBehavior.AllowGet);
                    }
                }

                string DeliverOrderIDForClubShipment1 = Request.Form["DeliverOrderIDForClubShipment"];
                List<ShipmentModel.gridDeliveryOrderIDClubMovement> RT = JsonConvert.DeserializeObject<List<ShipmentModel.gridDeliveryOrderIDClubMovement>>(DeliverOrderIDForClubShipment1);
                var DeliverOrderIDForClubShipment = _shipmentmodel.CreateDataTable(RT);

                string BranchID1 = Request.Form["branchId"];
                int branchId = int.Parse(BranchID1);

                string BillToCustomer1 = Request.Form["BillToCustomer"];
                Guid BillToCustomer = Guid.Parse(BillToCustomer1);
                string customer_group_guid1 = Request.Form["customer_group_guid"];
                Guid customer_group_guid = Guid.Parse(customer_group_guid1);

                string movementdate1 = Request.Form["movementdate"];
                DateTime parsedDate = DateTime.ParseExact(movementdate1, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                string movementdate = parsedDate.ToString("MM-dd-yyyy");

                string remarks = Request.Form["remarks"];
                string add_edit = Request.Form["add_edit"];

                var result = _shipmentmodel.InsertClbShipment(clubmovementheaderid_edit, DeliverOrderIDForClubShipment, branchId, BillToCustomer, customer_group_guid, movementdate, remarks, add_edit);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult DeleteClubMovement()
        {
            try
            {

                string clubmovementdetailid1 = Request.Form["clubmovementdetailid"];
                long clubmovementdetailid = long.Parse(clubmovementdetailid1);
                string clubmovementheaderid1 = Request.Form["clubmovementheaderid"];
                long clubmovementheaderid = long.Parse(clubmovementheaderid1);

                var Data = _shipmentmodel.DeleteClub(clubmovementdetailid, clubmovementheaderid);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }

        }
        public ActionResult ETFPalletSilver(string dealId, string ETFShipId, string Status)
        {
            ViewBag.DealId = dealId;
            ViewBag.ETFShipID = ETFShipId;
            ViewBag.Status = Status;
            return View();
        }
        public ActionResult PalletUpload(string dealId)
        {
            ViewBag.DealId = dealId;
            return View();
        }
        public ActionResult CreatePallet(string dealId)
        {
            ViewBag.DealId = dealId;
            return PartialView();
        }
        public ActionResult PalletWindow()
        {
            return PartialView();
        }

        public ActionResult AddShipment()
        {
            return View();
        }
    }
}