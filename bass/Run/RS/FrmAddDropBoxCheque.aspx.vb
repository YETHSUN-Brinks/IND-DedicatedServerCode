Imports System.Data.SqlClient

Partial Class Run_RS_FrmAddDropBoxCheque
    Inherits System.Web.UI.Page



    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then
            ViewState("Pickup") = ""
            Session("IsRoutesheet") = "1"
            Chequedata.Rundate = Request.QueryString("Dailyrundate")
            Chequedata.DailyRunAtmId = Request.QueryString("DailyRunAtmID")
            Chequedata.bindwebgrid(Request.QueryString("DailyRunAtmID"))
            bindreason()
            Me.LblDailyrunid1.Text = Request.QueryString("DailyRunAtmID")
            Me.LblDailyRunDate1.Text = Request.QueryString("Dailyrundate")
            Me.LblDailyRunAtmNumber1.Text = Request.QueryString("Dailyatmnumber")
            Me.LblBillToCustomerNumber1.Text = Request.QueryString("Dailybilltocust")
        End If
        checkpickupEntry()
    End Sub

    Sub checkpickupEntry()
        Dim ds1 As DataSet = Getpickup()
        Dim count As Integer = ds1.Tables(0).Rows.Count
        If (count > 0) Then
            If (ds1.Tables(0).Rows(0)("Reason") = "0") Then
                RadioButtonList1.Items(0).Enabled = True
                RadioButtonList1.Items(1).Enabled = False
                Pickup.Style.Add("display", "")
                NoPickup.Style.Add("display", "none")
            Else
                Pickup.Style.Add("display", "none")
                NoPickup.Style.Add("display", "")
                RadioButtonList1.Items(0).Enabled = False
                RadioButtonList1.Items(1).Enabled = True
            End If
            'ClientScript.RegisterStartupScript()(GetType(),"Javascript", "javascript: fnShowMessage(); ",true)
            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "myFunction", "funcheckpicknopick();", True)

        End If
    End Sub
    Public Function Getpickup() As DataSet
        Dim sqlquery As String = "select AtmId,DailyRunAtmId,CheckNumber,Remarks,Reason,Rundate from tblc_chequedetails where DailyRunAtmId=" + Request.QueryString("DailyRunAtmID") + " and Rundate= '" + Request.QueryString("Dailyrundate") + "'"
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connstrcheque"), CommandType.Text, sqlquery)
    End Function

    Sub bindreason()
        Dim ds As DataSet = Getreason()
        ddlreason.DataSource = ds.Tables(0)
        ddlreason.DataBind()
        Me.ddlreason.Items.Insert(0, New ListItem("--Select--", 0))
    End Sub

    Public Function Getreason() As DataSet
        Dim sqlquery As String = "select rejectedreasonid,rejectedreason from t_rejectedreason where parentid = 96"
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sqlquery)
    End Function


    Public Function Save(cheque As ChequeInformation) As Integer
        Dim sqlParams(15) As SqlParameter
        Dim RetValue As Integer
        sqlParams(0) = New SqlParameter("@CheckTansId", cheque.CheckTansId)
        sqlParams(1) = New SqlParameter("@CheckNumber", cheque.CheckNumber)
        sqlParams(2) = New SqlParameter("@DailyRunAtmId", cheque.DailyRunAtmId)
        sqlParams(3) = New SqlParameter("@Amount", cheque.Amount)
        sqlParams(4) = New SqlParameter("@CheckDate", cheque.CheckDate)
        sqlParams(5) = New SqlParameter("@BankName", cheque.BankName)
        sqlParams(6) = New SqlParameter("@BankId", cheque.BankId)
        sqlParams(7) = New SqlParameter("@CustomerName", cheque.CustomerName)
        sqlParams(8) = New SqlParameter("@CheckType", cheque.CheckType)
        sqlParams(9) = New SqlParameter("@AccountNumber", cheque.AccountNumber)
        sqlParams(10) = New SqlParameter("@PaymentName", cheque.PaymentName)
        sqlParams(11) = New SqlParameter("@Remarks", cheque.Remarks)
        sqlParams(12) = New SqlParameter("@AddedBY", cheque.Addedby)
        sqlParams(13) = New SqlParameter("@Reason", cheque.reasonid)
        sqlParams(14) = New SqlParameter("@Rundate", cheque.rundate)
        sqlParams(15) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrcheque"), CommandType.StoredProcedure, "SprC_SaveCheckDetails", sqlParams)
        RetValue = sqlParams(15).Value
        sqlParams = Nothing
        Return RetValue

    End Function


    Public Class ChequeInformation

        Public CheckTansId As Integer
        Public CheckNumber As Integer
        Public DailyRunAtmId As Integer
        Public Amount As Decimal
        Public CheckDate As DateTime
        Public BankName As String
        Public BankId As Integer
        Public CustomerName As String
        Public CheckType As String
        Public AccountNumber As String
        Public PaymentName As String
        Public Remarks As String
        Public Addedby As Integer
        Public reasonid As Integer
        Public rundate As DateTime

    End Class


    Protected Sub btnsave_Click(sender As Object, e As System.EventArgs) Handles btnsave.Click

        Dim cheque As New ChequeInformation
        cheque.CheckTansId = 0
        cheque.CheckNumber = 0
        cheque.DailyRunAtmId = Convert.ToInt32(Request.QueryString("DailyRunAtmID"))
        cheque.Amount = 0
        cheque.CheckDate = DateTime.Now
        cheque.BankName = ""
        cheque.BankId = 0
        cheque.CustomerName = ""
        cheque.CheckType = ""
        cheque.AccountNumber = ""
        cheque.PaymentName = ""
        cheque.Remarks = txtremarks.Text
        cheque.Addedby = Convert.ToInt32(Session("UserId"))
        cheque.reasonid = Convert.ToInt32(ddlreason.SelectedValue)
        cheque.rundate = Request.QueryString("Dailyrundate")

        Dim retval = Save(cheque)

        If retval = "1" Then
            Dim jscript As String = "<script language=JavaScript>alert('Record inserted successfully.')</script>"
            Me.Page.ClientScript.RegisterStartupScript(Me.GetType(), "scr", jscript)
        Else
            Dim jscript As String = "<script language=JavaScript>alert('Contact Admin.')</script>"
            Me.Page.ClientScript.RegisterStartupScript(Me.GetType(), "scr", jscript)

        End If


        checkpickupEntry()


    End Sub
End Class
