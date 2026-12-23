Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Web.Configuration
Imports System.Collections.Generic
Imports System.Text
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Namespace BASS
    Public Class configSet
        Inherits System.Web.UI.Page
        Dim configPath As String = "/bass"
        Dim config As Configuration
        Dim setting1Config As KeyValueConfigurationElement

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Not Page.IsPostBack Then
                lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks Arya's  </font><font size=5 color=#ffffff face=impact><i>e</i></font><font size=5 color=#ffffff face=Impact>&nbsp;Routing</font>"
                lblusername.Text = " " & Session("UserName")
                bindvalue()
                bindtimezone()
                BindServerIP()
                bindddl()
                bindservice()
                bindtext()
                BindClsNotification()
                TabEmail.Visible = False

                BindSilverLightTabInformation()


            End If
        End Sub

        Private Sub BindSilverLightTabInformation()
            Me.TxtRefreshTime.Attributes.Add("OnKeyPress", ONLY_NUMBER)

            Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
            Me.TxtRefreshTime.Text = appStgs("RefreshTime")
            Me.TxtXmlPath.Text = appStgs("url")

        End Sub
        Private Sub BindServerIP()
            Dim sql As String = "select distinct serverip,localname from T_Interface "
            Dim dr As SqlDataReader
            dr = GetDataReader(sql)
            If dr.HasRows = True Then
                While dr.Read
                    Me.txtliveip.Text = dr("serverip").ToString()
                    Me.txtcscip.Text = dr("localname").ToString()
                End While
            End If
            dr.Close()
            dr = Nothing
        End Sub
        Sub bindtext()
            Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings

            txtsng.Text = appStgs("SNGTimeOut")
            txthrs.Text = appStgs("HRSLimit")
            txtdelay.Text = appStgs("Delay")
            txtout.Text = appStgs("CTimeOut")
            txtlimit.Text = appStgs("CHourLimit")
            txtcdelay.Text = appStgs("CDelay")
            txtsfolder.Text = appStgs("CServerFolder")
            txttfolder.Text = appStgs("CTempFolder")
            txtcsng.Text = appStgs("SngServerFolder")
            txttsng.Text = appStgs("SngTempFolder")
        End Sub
        Sub bindddl()

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.employeetype

            ddlatmoff.DataSource = Obj.Getemployeetype(True)
            ddlatmoff.DataBind()
            SelectedValue(ddlatmoff, "Atmofficer")

            ddldriver.DataSource = Obj.Getemployeetype(True)
            ddldriver.DataBind()
            SelectedValue(ddldriver, "driver")

            ddlloader.DataSource = Obj.Getemployeetype(True)
            ddlloader.DataBind()
            SelectedValue(ddlloader, "loader")

            ddlgunman.DataSource = Obj.Getemployeetype(True)
            ddlgunman.DataBind()
            SelectedValue(ddlgunman, "gunman")
            Obj.Dispose()

        End Sub
        Sub bindtimezone()
            Dim o As New BASS.BrinksArya.BusinessLogicLayer.timezone
            ddltimezone.DataSource = o.Gettimezone
            ddltimezone.DataBind()
            SelectedValue(ddltimezone, "TZ")
            o.Dispose()
        End Sub

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Sub bindservice()
            Dim o As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            ddlmrserviceid.DataSource = o.Getservicetype(True)
            ddlmrserviceid.DataBind()
            SelectedValue(ddlmrserviceid, "serviceid")
            o.Dispose()
        End Sub
        Public Sub bindvalue()
            Dim ostatus As New BASS.BrinksArya.BusinessLogicLayer.status
            Dim ar As ArrayList = ostatus.Getallstatusconfig(True)
            ostatus.Dispose()

            ddlactiveatm.DataSource = ar
            ddlactiveatm.DataBind()
            SelectedValue(ddlactiveatm, "Active")
            ddlHandedOver.DataSource = ar
            ddlHandedOver.DataBind()
            SelectedValue(ddlHandedOver, "HandedOver")
            ddlOnHold.DataSource = ar
            ddlOnHold.DataBind()
            SelectedValue(ddlOnHold, "OnHold")

            ddlResume.DataSource = ar
            ddlResume.DataBind()
            SelectedValue(ddlResume, "Resume")

            ddlTakenOver.DataSource = ar
            ddlTakenOver.DataBind()
            SelectedValue(ddlTakenOver, "TakenOver")

            ddlTransfer.DataSource = ar
            ddlTransfer.DataBind()
            SelectedValue(ddlTransfer, "Transfer")

            ddlempactive.DataSource = ar
            ddlempactive.DataBind()
            SelectedValue(ddlempactive, "EmpActive")

            ''ddlreplace.DataSource = ar
            'ddlreplace.DataBind()
            'SelectedValue(ddlreplace, "Replace")

            'ddlstop.DataSource = ar
            'ddlstop.DataBind()
            'SelectedValue(ddlstop, "StopActive")

            ddlrejected.DataSource = ar
            ddlrejected.DataBind()
            SelectedValue(ddlrejected, "Rejected")

            ar.Clear()
        End Sub
        Sub SelectedValue(ByVal ddl As DropDownList, ByVal apppseting As String)
            Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
            Dim i As Integer
            i = appStgs(apppseting)
            If Not ddl.Items.FindByValue(i) Is Nothing Then
                ddl.Items.FindByValue(i).Selected = True
            End If
        End Sub


        Protected Sub btnactive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnactive.Click

            Try

                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("Active")
                setting1Config.Value = Me.ddlactiveatm.SelectedItem.Value.Trim
                 config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)

            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Protected Sub btntaken_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btntaken.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("TakenOver")
                setting1Config.Value = Me.ddlTakenOver.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnhand_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnhand.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("HandedOver")
                setting1Config.Value = Me.ddlHandedOver.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btntransfer_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btntransfer.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("Transfer")
                setting1Config.Value = Me.ddlTransfer.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btnhold_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnhold.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("OnHold")
                setting1Config.Value = Me.ddlOnHold.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnresume_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnresume.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("Resume")
                setting1Config.Value = Me.ddlResume.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnreject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnreject.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("Rejected")
                setting1Config.Value = Me.ddlrejected.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btntime_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btntime.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("TZ")
                setting1Config.Value = Me.ddltimezone.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnservice_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnservice.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("serviceid")
                setting1Config.Value = Me.ddlmrserviceid.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btnemployee_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnemployee.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("EmpActive")
                setting1Config.Value = Me.ddlempactive.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        'Protected Sub btnreplace_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnreplace.Click
        '    config = WebConfigurationManager.OpenWebConfiguration(configPath)
        '    setting1Config = config.AppSettings.Settings("Replace")
        '    setting1Config.Value = Me.ddlreplace.SelectedItem.Value.Trim
        '    config.Save(ConfigurationSaveMode.Modified)
        '    ConfigurationManager.RefreshSection("appSettings")

        'End Sub

        'Protected Sub btnstop_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnstop.Click
        '    config = WebConfigurationManager.OpenWebConfiguration(configPath)
        '    setting1Config = config.AppSettings.Settings("StopActive")
        '    setting1Config.Value = Me.ddlstop.SelectedItem.Value.Trim
        '    config.Save(ConfigurationSaveMode.Modified)
        '    ConfigurationManager.RefreshSection("appSettings")

        'End Sub

        Protected Sub btnsng_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsng.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("SngTimeOut")
                setting1Config.Value = txtsng.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnhrs_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnhrs.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("HRSLimit")
                setting1Config.Value = txthrs.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btndelay_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btndelay.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("Delay")
                setting1Config.Value = txtdelay.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btnout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnout.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("CTimeOut")
                setting1Config.Value = txtout.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnlimit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnlimit.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("CHourLimit")
                setting1Config.Value = txtlimit.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btncdelay_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btncdelay.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("CDelay")
                setting1Config.Value = txtcdelay.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btnsfolder_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsfolder.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("CServerFolder")
                setting1Config.Value = txtsfolder.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btntfolder_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btntfolder.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("CTempFolder")
                setting1Config.Value = Me.txttfolder.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btncsng_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btncsng.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("SngServerFolder")
                setting1Config.Value = txtcsng.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try

        End Sub

        Protected Sub btntsng_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btntsng.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("SngTempFolder")
                setting1Config.Value = txttfolder.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btnatm_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnatm.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("atmofficer")
                setting1Config.Value = Me.ddlatmoff.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btndriver_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btndriver.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("driver")
                setting1Config.Value = Me.ddldriver.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btngunman_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btngunman.Click
            Try

                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("gunman")
                setting1Config.Value = Me.ddlgunman.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub btnloader_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnloader.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("loader")
                setting1Config.Value = Me.ddlloader.SelectedItem.Value.Trim
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub
        Private Sub BindClsNotification()

            Dim ds As New DataSet
            Dim path As String = "C:/inetpub/wwwroot/admin/BaXml/eAppConfig.xml"
            Dim dr() As DataRow
            Dim ReadDS As New DataSet
            ReadDS.ReadXml(path)
            dr = ReadDS.Tables(0).Select(" interfacetype='CLS'")

            Me.txtsmtpip.Text = dr(0).Item("smtpip").ToString()
            Me.txtsmtpuserid.Text = dr(0).Item("smtpuserid").ToString()
            Me.txtsmtpuserpass.Text = dr(0).Item("smtpuserpass").ToString()
            Me.txtfromemailaddress.Text = dr(0).Item("fromaddress").ToString()
            Me.txtsubject.Text = dr(0).Item("subject").ToString()
            Me.txtheader.Text = dr(0).Item("header").ToString()
            Me.txtfooter.Text = dr(0).Item("footer").ToString()
            If dr(0).Item("emailnotication").ToString() = "1" Then
                Me.chkemailnotification.Checked = True
            Else
                Me.chkemailnotification.Checked = False
            End If
            Me.txttoemailaddress.Text = dr(0).Item("toemailaddress").ToString()
            Me.txtcc.Text = dr(0).Item("ccemailaddress").ToString()
           
        End Sub
        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Try
                Dim path As String = "C:/inetpub/wwwroot/admin/BaXml/eAppConfig.xml"
                Dim ReadDS As New DataSet
                Dim dr() As DataRow
                ReadDS.ReadXml(path)
                dr = ReadDS.Tables(0).Select(" interfacetype='CLS'")

                dr(0).Item("smtpip") = Me.txtsmtpip.Text
                dr(0).Item("smtpuserid") = Me.txtsmtpuserid.Text
                dr(0).Item("smtpuserpass") = Me.txtsmtpuserpass.Text
                dr(0).Item("fromaddress") = Me.txtfromemailaddress.Text
                'ReadDS.Tables(0).Rows(0).Item("smtpip") = Me.txtsmtpip.Text
                'ReadDS.Tables(0).Rows(0).Item("smtpuserid") = Me.txtsmtpuserid.Text
                'ReadDS.Tables(0).Rows(0).Item("smtpuserpass") = Me.txtsmtpuserpass.Text
                'ReadDS.Tables(0).Rows(0).Item("fromaddress") = Me.txtfromemailaddress.Text
                ReadDS.WriteXml(path)
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub

        Protected Sub btnupdateclsDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnupdateclsDetail.Click
            Try
                Dim path As String = "C:/inetpub/wwwroot/admin/BaXml/eAppConfig.xml"
                Dim ReadDS As New DataSet
                Dim dr() As DataRow
                ReadDS.ReadXml(path)
                dr = ReadDS.Tables(0).Select(" interfacetype='CLS'")
                dr(0).Item("subject") = Me.txtsubject.Text
                dr(0).Item("header") = Me.txtheader.Text
                dr(0).Item("footer") = Me.txtfooter.Text
                If Me.chkemailnotification.Checked = True Then
                    dr(0).Item("emailnotication") = "1"
                Else
                    dr(0).Item("emailnotication") = "0"
                End If
                dr(0).Item("toemailaddress") = Me.txttoemailaddress.Text
                dr(0).Item("ccemailaddress") = Me.txtcc.Text
                ReadDS.WriteXml(path)
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub

        Protected Sub btncscip_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btncscip.Click
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@ServerType", "CSC")
            sqlParams(1) = New SqlParameter("@IP", Me.txtcscip.Text)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateWebServerIP", sqlParams)
            sqlParams = Nothing
        End Sub

        Protected Sub btnliveip_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnliveip.Click
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@ServerType", "Live")
            sqlParams(1) = New SqlParameter("@IP", Me.txtliveip.Text)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateWebServerIP", sqlParams)
            sqlParams = Nothing
        End Sub

        Protected Sub BtnRefreshTime_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnRefreshTime.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("RefreshTime")
                setting1Config.Value = Me.TxtRefreshTime.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub

        Protected Sub BtnXmlPath_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnXmlPath.Click
            Try
                config = WebConfigurationManager.OpenWebConfiguration(configPath)
                setting1Config = config.AppSettings.Settings("url")
                setting1Config.Value = Me.TxtXmlPath.Text
                config.Save(ConfigurationSaveMode.Modified)
                ConfigurationManager.RefreshSection("appSettings")
                lblmessage.Text = REC_MODIDIED
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End Sub
    End Class

End Namespace
