using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers
{
    public class EmailController : Controller
    {
      
        SendMail _sendEmail = new SendMail();
        // GET: Email
        public ActionResult Index()
        {
            return View();
        }

        public string ShipmentMail()
        {
            try
            {

                var emailModel = Request.Form["emailModel"];
                ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
                EmailViewModel model = new EmailViewModel();

                model.ToEmail = "";
                model.Password = "";
                model.UserName = "";
                model.MAWBNO = email.MAWBNO;
                model.InvoiceNo = email.InvoiceNo;
                model.RORefNo = email.RORefNo;
                model.DORefNo = email.DORefNo;
                model.NetWeightKG = email.NetWeightKG;
                model.PListNetWeightKG = email.PListNetWeightKG;
                model.WeightDifference = email.WeightDifference;
                model.BranchId = email.BranchId;
                model.AutoMailerTypeId = email.AutoMailerTypeId;

                var result = _sendEmail.ShipmentMail(model);
                if (result != null)
                {
                    return "success";
                }
                else
                {
                    return "failled";
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public string InBoundMail()
        {
            try
            { 

            var emailModel = Request.Form["emailModel"];
            ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
            EmailViewModel model = new EmailViewModel();

            model.ToEmail = "";
            model.Password = "";
            model.UserName = "";
            model.MAWBNO = email.MAWBNO;
            model.InvoiceNo = email.InvoiceNo;
            model.RORefNo = email.RORefNo;
            model.DORefNo = email.DORefNo;
            model.NetWeightKG = email.NetWeightKG;
            model.PListNetWeightKG = email.PListNetWeightKG;
            model.WeightDifference = email.WeightDifference;
            model.BranchId = email.BranchId;
            model.AutoMailerTypeId = email.AutoMailerTypeId;

            var result = _sendEmail.InBoundMail(model);
            if (result != null)
            {
                return "success";
            }
            else
            {
                return "failled";
            }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public string OutBoundMail()
        {
            try
            { 
            var emailModel = Request.Form["emailModel"];
            ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
            EmailViewModel model = new EmailViewModel();

            model.ToEmail = "";
            model.Password = "";
            model.UserName = "";
            model.MAWBNO = email.MAWBNO;
            model.InvoiceNo = email.InvoiceNo;
            model.RORefNo = email.RORefNo;
            model.DORefNo = email.DORefNo;
            model.NetWeightKG = email.NetWeightKG;
            model.PListNetWeightKG = email.PListNetWeightKG;
            model.WeightDifference = email.WeightDifference;
            model.BranchId = email.BranchId;
            model.AutoMailerTypeId = email.AutoMailerTypeId;

            var result = _sendEmail.OutBoundMail(model);
            if (result != null)
            {
                return "success";
            }
            else
            {
                return "failled";
            }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public string ReleaseOrderMail()
        {
            try
            { 
            var emailModel = Request.Form["emailModel"];
            ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
            EmailViewModel model = new EmailViewModel();

            model.ToEmail = "";
            model.Password = "";
            model.UserName = "";
            model.MAWBNO = email.MAWBNO;
            model.InvoiceNo = email.InvoiceNo;
            model.RORefNo = email.RORefNo;
            model.DORefNo = email.DORefNo;
            model.NetWeightKG = email.NetWeightKG;
            model.PListNetWeightKG = email.PListNetWeightKG;
            model.WeightDifference = email.WeightDifference;
            model.BranchId = email.BranchId;
            model.AutoMailerTypeId = email.AutoMailerTypeId;

            var result = _sendEmail.ReleaseOrderMail(model);
            if (result != null)
            {
                return "success";
            }
            else
            {
                return "failled";
            }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public string ReleaseOrderPartialCancelMail()
        {
            try
            {
                var emailModel = Request.Form["emailModel"];
                ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
                EmailViewModel model = new EmailViewModel();

                model.ToEmail = "";
                model.Password = "";
                model.UserName = "";
                model.MAWBNO = email.MAWBNO;
                model.InvoiceNo = email.InvoiceNo;
                model.RORefNo = email.RORefNo;
                model.DORefNo = email.DORefNo;
                model.NetWeightKG = email.NetWeightKG;
                model.PListNetWeightKG = email.PListNetWeightKG;
                model.WeightDifference = email.WeightDifference;
                model.BranchId = email.BranchId;
                model.AutoMailerTypeId = email.AutoMailerTypeId;

                var result = _sendEmail.ReleaseOrderPartialCancelMail(model);
                if (result != null)
                {
                    return "success";
                }
                else
                {
                    return "failled";
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public string DeliveryOrderMail()
        {
            try
            { 
            var emailModel = Request.Form["emailModel"];
            ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
            EmailViewModel model = new EmailViewModel();

            model.ToEmail = "";
            model.Password = "";
            model.UserName = "";
            model.MAWBNO = email.MAWBNO;
            model.InvoiceNo = email.InvoiceNo;
            model.RORefNo = email.RORefNo;
            model.DORefNo = email.DORefNo;
            model.NetWeightKG = email.NetWeightKG;
            model.PListNetWeightKG = email.PListNetWeightKG;
            model.WeightDifference = email.WeightDifference;
            model.BranchId = email.BranchId;
            model.AutoMailerTypeId = email.AutoMailerTypeId;

            var result = _sendEmail.DeliveryOrderMail(model);
            if (result != null)
            {
                return "success";
            }
            else
            {
                return "failled";
            }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public string VaultTransferMail()
        {
            try
            { 
            var emailModel = Request.Form["emailModel"];
            ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
            EmailViewModel model = new EmailViewModel();

            model.ToEmail = "";
            model.Password = "";
            model.UserName = "";
            model.MAWBNO = email.MAWBNO;
            model.InvoiceNo = email.InvoiceNo;
            model.RORefNo = email.RORefNo;
            model.DORefNo = email.DORefNo;
            model.NetWeightKG = email.NetWeightKG;
            model.PListNetWeightKG = email.PListNetWeightKG;
            model.WeightDifference = email.WeightDifference;
            model.BranchId = email.BranchId;
            model.AutoMailerTypeId = email.AutoMailerTypeId;

            var result = _sendEmail.VaultTransferMail(model);
            if (result != null)
            {
                return "success";
            }
            else
            {
                return "failled";
            }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public string OwnershipTransferMail()
        {
            try
            { 
            var emailModel = Request.Form["emailModel"];
            ShipmentModel.EmailViewModel email = JsonConvert.DeserializeObject<EmailViewModel>(emailModel);
            EmailViewModel model = new EmailViewModel();

            model.ToEmail = "";
            model.Password = "";
            model.UserName = "";
            model.MAWBNO = email.MAWBNO;
            model.InvoiceNo = email.InvoiceNo;
            model.RORefNo = email.RORefNo;
            model.DORefNo = email.DORefNo;
            model.NetWeightKG = email.NetWeightKG;
            model.PListNetWeightKG = email.PListNetWeightKG;
            model.WeightDifference = email.WeightDifference;
            model.BranchId = email.BranchId;
            model.AutoMailerTypeId = email.AutoMailerTypeId;

            var result = _sendEmail.OwnershipTransferMail(model);
            if (result != null)
            {
                return "success";
            }
            else
            {
                return "failled";
            }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}