using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Configuration;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShipmentBAL
{
    public class SendMail
    {
        MasterDataInfo _masterData = new MasterDataInfo();

        private static MailSettingsSectionGroup mailSettings;
        Configuration configuration = null;

        public EmailViewModel ShipmentMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in MAWB No.: " + model.MAWBNO;
                string Body = "<p>Hi ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);


                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                ////Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\waghelach", "Hello@2019");
                //Smtp_Server.Timeout = 1000000;
                //Smtp_Server.Send(mail);

                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public EmailViewModel InBoundMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in In Bound MAWB No.: " + model.MAWBNO;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                mySmtpClient.Send(mail);

                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Timeout = 1000000;
                // Smtp_Server.Send(mail);



                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public EmailViewModel OutBoundMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in Out Bound MAWB No. : " + model.MAWBNO + " and Invoice No : " + model.InvoiceNo;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);

                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Timeout = 1000000;
                // Smtp_Server.Send(mail);

                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public EmailViewModel ReleaseOrderMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in Release Order RO Ref No. : " + model.RORefNo + "  MAWB NO. : " + model.MAWBNO;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);

                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Timeout = 1000000;
                // Smtp_Server.Send(mail);


                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public EmailViewModel ReleaseOrderPartialCancelMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in Release Order RO Ref No. : " + model.RORefNo + "  MAWB NO. : " + model.MAWBNO;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);

                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Timeout = 1000000;
                // Smtp_Server.Send(mail);


                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public EmailViewModel DeliveryOrderMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);

                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in Delivery Order DO Ref No. : " + model.DORefNo + "  MAWB NO. : " + model.MAWBNO;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);


                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                ////Smtp_Server.Host = "10.32.248.155";
                ////Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Host = "10.34.248.193";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\vaghelach", "Hello@2019");
                //Smtp_Server.Timeout = 1000000;

                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public EmailViewModel VaultTransferMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in Vault Transfer MAWB No. : " + model.MAWBNO + " and Invoice No : " + model.InvoiceNo;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);

                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Timeout = 1000000;
                // Smtp_Server.Send(mail);

                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public EmailViewModel OwnershipTransferMail(EmailViewModel model)
        {
            try
            {
                MailMessage mail = new MailMessage();
                ConfigSetting();
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var mySmtpClient = new SmtpClient(smtp);
                mySmtpClient = MailSettings(mySmtpClient);


                var emails = _masterData.uspGetEmailIdsFor_WeightDiff(model);

                var from = ConfigurationManager.AppSettings["FromEmailId"].ToString();
                mail.From = new MailAddress(from);
                //mail.To.Add(ConfigurationManager.AppSettings["ToEmailId"].ToString());
                //mail.CC.Add(ConfigurationManager.AppSettings["CCEmailId"].ToString());
                //mail.Bcc.Add(ConfigurationManager.AppSettings["BCCEmailId"].ToString());

                if (emails.ToEmail != "")
                {
                    mail.To.Add(emails.ToEmail);
                }
                if (emails.CCEmail != "")
                {
                    mail.CC.Add(emails.CCEmail);
                }
                if (emails.BCCEmail != "")
                {
                    mail.Bcc.Add(emails.BCCEmail);
                }

                mail.Subject = "Diff. of " + model.WeightDifference + " KG found in Ownership Transfer MAWB No. : " + model.MAWBNO + " and Invoice No : " + model.InvoiceNo;
                string Body = "<p>Dear ,</p><p>Following Difference found while creating Shipment.</p></p>" +
                                "<p>MAWB NO : " + model.MAWBNO + "</p><p>Branch : Sri City</p>" +
                                "<p></p><p>Shipment /  Net Weight KG : " + model.NetWeightKG + "</p><p>Packing List Net Weight KG : " + model.PListNetWeightKG + "</p>" +
                                "<p></p><p>Diff is : " + model.WeightDifference + " KG</p>" +
                                "<p></p><p>Regards,</p><p>Brinks,<p>WMS Application Admin.</p></p>";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                //mySmtpClient.Send(mail);

                string username = ConfigurationManager.AppSettings["username"];
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                string password = ConfigurationManager.AppSettings["Password"];
                SmtpClient Smtp_Server = new SmtpClient();
                System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
                Smtp_Server.UseDefaultCredentials = false;
                Smtp_Server.Host = smtpServer;
                Smtp_Server.Port = 25;
                Smtp_Server.EnableSsl = false;
                Smtp_Server.Credentials = new System.Net.NetworkCredential(username, password);
                Smtp_Server.Timeout = 1000000;

                Smtp_Server.Send(mail);

                //SmtpClient Smtp_Server = new SmtpClient();
                //Smtp_Server.Host = "10.32.248.155";
                //Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\bhelsaikarv", "123456789");
                //Smtp_Server.Timeout = 1000000;
                // Smtp_Server.Send(mail);

                return model;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void ConfigSetting()
        {
            if (HttpContext.Current != null)
            {
                configuration =
                    System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration("~");
            }
            else
            {
                configuration =
                    ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            }
            mailSettings = configuration.GetSectionGroup("system.net/mailSettings") as MailSettingsSectionGroup;

        }
        private static SmtpClient MailSettings(SmtpClient mySmtpClient)
        {
            try
            {
                var smtp = mailSettings.Smtp.Network.Host;
                var smtpUsername = mailSettings.Smtp.Network.UserName;
                var smtpPassword = mailSettings.Smtp.Network.Password;
                var smtpPort = mailSettings.Smtp.Network.Port;
                var smtpEnableSsl = mailSettings.Smtp.Network.EnableSsl;

                mySmtpClient = new SmtpClient(smtp);
                if (!string.IsNullOrEmpty(smtpUsername) && !string.IsNullOrEmpty(smtpPassword))
                {
                    mySmtpClient.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                }

                if (!string.IsNullOrEmpty(smtpPort.ToString()))
                {
                    mySmtpClient.Port = Convert.ToInt32(smtpPort);
                }
                //  mySmtpClient.UseDefaultCredentials = false;
                mySmtpClient.EnableSsl = smtpEnableSsl;
                mySmtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                mySmtpClient.EnableSsl = smtpEnableSsl;
            }
            catch (Exception ex)
            {
                // Log.Error("Method :: MailSettings()  :: Failed :: Error ::" + ex.Message);
            }
            return mySmtpClient;
        }
    }
}
