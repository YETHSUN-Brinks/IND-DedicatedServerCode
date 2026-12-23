Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class STOPS_frmConvertToNotAttended
        Inherits System.Web.UI.Page
        Private Editflg As String
        Dim dval As Integer
        Dim str1 As String
        Dim STR As String

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
            If Not IsPostBack Then
                Dim cnt As Integer
                cnt = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select count(1) cnt from t_cdpstopentry where isattended = 1 and cdpid = '" & Request.QueryString("id") & "'")
                If cnt = 1 Then
                    Call BindReasons(Nothing)
                    GetValues()
                Else
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Stop is already converted.');window.close();</script>"
                    Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                End If
                
            End If
        End Sub
        Sub BindReasons(ByVal ComandName As String)
            Dim orderby As String = " order by rejectedreason"
            Dim SqlQuery As String = "Select rejectedreasonid AS rejectedreasonid, rejectedreason as rejectedreason from  T_RejectedReason where parentid = " & ConfigurationManager.AppSettings("parentreasonid") & orderby
            ddlReason.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
            ddlReason.DataBind()
            ddlReason.Items.Insert(0, New ListItem("--Select--", 0))

        End Sub
        Private Sub GetValues()
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            Dim SqlQuery As String = "select * from V_CDPStopListing where cdpid = '" & Request.QueryString("id") & "'"
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
            lblStopName.Text = ds.Tables(0).Rows(0)("stopname")
            lblpickupdate.Text = objcommon.getBritishFormatDate(ds.Tables(0).Rows(0)("pickupdate"))
            ddlReason.Items.FindByValue(Convert.ToInt32(ds.Tables(0).Rows(0)("reasonid"))).Selected = True

        End Sub

        Protected Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub


        Private Sub SubmitValue(ByVal VReturn As Boolean)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.CdpIncompelteStop
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    Obj.cdpid = Request.QueryString("id")
                    Obj.ModifiedBy = Session("UserId")
                    Obj.Reasonid = ddlReason.SelectedItem.Value
                    Obj.Remarks = txtremarks.Text
                    dval = Obj.SaveConvertNotAttended()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Stop converted successfully');window.close();</script>"
                        Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        Me.lbSave.Disabled = True
                        lblmessage.Text = "<b><i>Stop converted successfully</i></b>"
                        Me.lbsubmit.Value = "Exit"
                        Me.lbsubmit.Attributes.Add("OnClick", "javascript:window.close(); return false;")
                    End If
                ElseIf dval = -1 Then
                    lblmessage.Text = REC_EXISTS
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
            End Try
        End Sub
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

    End Class
End Namespace