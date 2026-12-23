Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Namespace BASS
    Public Class Run_RS_pdaUsedBranchRemarkEntry
        Inherits System.Web.UI.Page
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Not Page.IsPostBack Then
                Dim branchName As String = ""
                Dim ImeiNo As String = ""

                branchName = Request.QueryString("brname").ToString
                ImeiNo = Request.QueryString("imeino").ToString
                txtBrName.InnerText = branchName
                txtImeiNo.InnerText = ImeiNo
                bindImeiReaon()

            End If
        End Sub

        Sub bindImeiReaon()

            Dim ds As New DataSet
            Dim SqlQuery As String = "select rejectedreasonid,rejectedreason from T_RejectedReason where parentid=314"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
            ddlReason.DataSource = ds
            ddlReason.DataBind()
            ddlReason.Items.Insert(0, New ListItem("--Select--", "NA"))

        End Sub

        Private Sub btnSubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.ServerClick



            'If ddlReason.SelectedValue = "NA" Then
            '    Page.RegisterStartupScript("Alert", "<script type=""text/javascript"" language=""javascript"">alert('Please select the Reason.');</script>")
            '    Exit Sub
            'End If

            'If txtRemark.InnerText = "" Then
            '    Page.RegisterStartupScript("Alert", "<script type=""text/javascript"" language=""javascript"">alert('Please enter the Remarks.');</script>")
            '    Exit Sub
            'End If


            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oC As New BrinksArya.BusinessLogicLayer.Common
            Dim dailyrunid As String = ""
            Dim userid As Integer = Session("UserId")
            Dim ExceptionId As Integer

            dailyrunid = Request.QueryString("id").ToString

            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@reasonid", ddlReason.SelectedValue)
            sqlparams(1) = New SqlParameter("@remarks", txtRemark.InnerText)
            sqlparams(2) = New SqlParameter("@addedby", userid)
            sqlparams(3) = New SqlParameter("@dailyrunid", dailyrunid)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateImeiMismatchReason", sqlparams)

            sqlparams = Nothing

            obj.dailyrunid = dailyrunid
            obj.ModifiedBy = userid
            ExceptionId = obj.CloseRouteSheet
            If ExceptionId = -2 Then
                Dim jscript As String
                jscript = "<script language=JavaScript>alert('All Atm of Lock in this route is not close.')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If

            oC.UpdateLockOpenXml()
            oC.UpdateLockCloseXml()
            oC.UpdateLockReasignXml()
            oC.UpdateLockNotCloseXml()

            Page.RegisterStartupScript("goBack", "<script type=""text/javascript"" language=""javascript"">alert('Reason, Remarks updated succesfully and Route closed succesfully.');window.history.go(-2);</script>")

        End Sub

        Private Sub lnkbtnDownload_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkbtnDownload.Click

            Response.Clear()
            Response.ContentType = "application/octet-stream"
            Response.AddHeader("Content-Disposition", "attachment; filename=Assets_Transfer_Form.xlsx")
            Response.WriteFile(Server.MapPath(".\AssetTransferFile\Assets_Transfer_Form.xlsx"))
            Response.End()
            'My.Computer.Network.DownloadFile(".\AssetTransferFile\Assets_Transfer_Form.xlsx", "Assets_Transfer_Form.xlsx")

        End Sub


    End Class
End Namespace
