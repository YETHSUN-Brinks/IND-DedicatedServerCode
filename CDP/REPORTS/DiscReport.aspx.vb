Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports System.Linq

Namespace BASS
    Partial Class REPORTS_DiscReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Dim IsCustomerReportAccess As Integer
        Dim UserID As String

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Branch wise Summary Report"
                    tsservicecustomer.Visible = False
                    trddlcustomer.Visible = True
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISReport.aspx") '"StopTOReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            ' Added On 04-01-2019 Mrunmay

                            UserID = Session("UserId")
                            CheckCustomerReportAccess(UserID)

                            bindbranch()
                            Call bindbillcust(-1)
                            Call bindCust(-1, -1)
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now().Date)
                            lbsubmit.Attributes.Add("onclick", "return CheckTodate();")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                'Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            chkbranch.DataSource = Objbranch.Getbranch(False)
            chkbranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Sub bindbillcust(ByVal branchid As String)

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.OrderBy = "order by billtocustomer"
            Objstate.WhereClause = " where branchid in(" & branchid & ")"
            chkbillcust.DataSource = Objstate.GetCdpBillCustomer2(True)
            Me.chkbillcust.DataBind()
            chkbillcust.Items.Insert(0, New ListItem("--ALL--", "ALL"))
            Objstate.Dispose()

        End Sub

        Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetBillToCustomerDetailinfo(False)
            Me.chkcust.DataBind()
            chkcust.Items.Insert(0, New ListItem("--ALL--", "ALL"))
            obj.Dispose()

        End Sub

        Public Sub bindCustRBK(ByVal billtocustomerid As String, ByVal branchid As String, ByVal RouteType As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and CustomerTypeID=" & RouteType & "  and  branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetBillToCustomerDetailinfoRBK(False)
            Me.chkcust.DataBind()
            chkcust.Items.Insert(0, New ListItem("--ALL--", "ALL"))
            obj.Dispose()

        End Sub

        Private Sub bindcustbasedonbillcust(ByVal billcust1 As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billcust1 & ")"
            ddlbindcustomer.DataSource = obj.GetBillToCustomerDetailinfobasedonbillcust(False)
            ddlbindcustomer.DataValueField = "customerid"
            ddlbindcustomer.DataTextField = "customername"
            Me.ddlbindcustomer.DataBind()
            ddlbindcustomer.Items.Insert(0, New ListItem("--ALL--", "ALL"))
            obj.Dispose()
        End Sub


        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
     Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

     Dim branchid As String = String.Empty
     Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
     Dim customerid As String = ddlbindcustomer.SelectedValue
     Dim UserID As String = Session("UserId")
     Dim CCV_NONCCV As String = DDLCCV.SelectedValue
     Dim fromDate As DateTime
     Dim toDate As DateTime

     Dim dateFormat As String = "dd/MM/yyyy"

     If DateTime.TryParseExact(txtfromdate.Text, dateFormat, Nothing, Globalization.DateTimeStyles.None, fromDate) _
        AndAlso DateTime.TryParseExact(txttodate.Text, dateFormat, Nothing, Globalization.DateTimeStyles.None, toDate) Then

         Dim formattedFromDate As String = fromDate.ToString("dd/MM/yyyy")
         Dim formattedToDate As String = toDate.ToString("dd/MM/yyyy")

         If chlallbranch.Checked Then
             branchid = "ALL"
         Else
             branchid = ObjCommon.GetControlValue(Me.chkbranch)
         End If

         Server.Transfer("ViewDiscReport.aspx?" & "branchids=" & branchid & "&billtocustomerid=" & billtocustomerid & "&customerid=" & customerid & "&CVV_NONCCV=" & CCV_NONCCV & "&fromdate=" & formattedFromDate & "&todate=" & formattedToDate & "&UserId=" & UserID)

     Else

     End If






 End Sub

        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged ' Changes on 04-01-2019 Mrunmay
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            If branch <> "" Then

                If IsCustomerReportAccess = 1 Then
                    Call bindbillcustfromCustomerAccess(branch, UserID)
                Else
                    Call bindbillcust(branch)
                End If


            Else
                Call bindbillcust(-1)

            End If

            ObjCommon.Dispose()
        End Sub

        Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged 'Changes on 04-01-2018 Mrunmay

            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            Dim billcust1 = chkbillcust.SelectedValue
            Call bindcustbasedonbillcust(billcust1)

            ObjCommon.Dispose()
        End Sub


        Private Sub CheckCustomerReportAccess(UserID As String) ' Added on 04-01-2019 Mrunmay
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ds As DataSet
            Dim count As Integer
            ds = obj.GetCustomerReportAccess(UserID)

            If ds.Tables(0).Rows.Count > 0 Then
                count = ds.Tables(0).Rows(0)("cnt").ToString()

                If count > 0 Then
                    IsCustomerReportAccess = 1
                Else
                    IsCustomerReportAccess = 0
                End If

            Else
                IsCustomerReportAccess = 0
            End If

            Session("IsCustomerReportAccess") = IsCustomerReportAccess

        End Sub

        Private Sub bindbillcustfromCustomerAccess(branch As String, UserID As String) ' Added On 04-01-2018 Mrunmay

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ds As DataSet
            ds = Objstate.bindbillcustfromCustomerAccess(branch, UserID)

            chkbillcust.DataSource = ds
            Me.chkbillcust.DataBind()
            chkbillcust.Items.Insert(0, New ListItem("--ALL--", "ALL"))

            Objstate.Dispose()

        End Sub



    End Class
End Namespace

