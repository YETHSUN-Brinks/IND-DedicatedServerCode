Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports BASS
Imports System.Globalization

Partial Class Report_Incentivedata
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
        Dim RetValue As Integer
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

        Try

            If Not Page.IsPostBack Then
                Master.Page.Title = "CBR Status Report"

                Dim BassMst As MPBASSMain = Me.Master

                RetValue = 15
                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then

                        bindbranch()
                        bindmonth()
                        bindyear()


                    Else
                        ViewFlag = True
                    End If
                End If
            End If
        Catch er As Exception
            ''Call TrapError(er)
        Finally

            If ViewFlag Then Server.Transfer("../Blankpage.aspx")
        End Try
    End Sub


    Public Sub bindbranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.OrderBy = " order by branchname "
        Objbranch.WhereClause = Session("BRANCH_IDS")
        chkbranch.DataSource = Objbranch.Getbranch(False)
        chkbranch.DataBind()
        Objbranch.Dispose()
    End Sub

    Sub bindmonth()
        If ddlmonth.Items.Count = 0 Then
            For month As Integer = 1 To 12 Step 1
                Dim monthName As String = DateTimeFormatInfo.CurrentInfo.GetMonthName(month)
                ddlmonth.Items.Add(New ListItem(monthName, month.ToString().PadLeft(2, "0")))
            Next
            ddlmonth.SelectedIndex = DateTime.Now.Month - 1
        End If

    End Sub
    Public Sub bindyear()
      
        If ddlYear.Items.Count = 0 Then
            Dim currentYear As Integer = DateTime.Now.Year
            Dim i As Integer

            For i = 2016 To currentYear Step 1
                ddlYear.Items.Add(i)
            Next
            ddlYear.Items.FindByValue(System.DateTime.Now.Year.ToString()).Selected = True
        End If
    End Sub

    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Dim branchid As String
        Dim branchname As String
        Dim fromdate As String
        Dim todate As String

        Dim isHist = IIf(Me.chkCrew.Checked = True, "Yes", "No")

        If chlallbranch.Checked = True Then
            branchid = Session("branchids")
            branchname = ObjCommon.GetControlTextValue(Me.chkbranch)
        Else
            branchid = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            branchname = ObjCommon.GetControlTextValue(Me.chkbranch)
        End If




        'Dim strFromdate As String = DateTime.ParseExact(txtfromdate.Text, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
        'Dim dtFromdate As DateTime = Convert.ToDateTime(strFromdate)



        'Dim strTodate As String = DateTime.ParseExact(txttodate.Text, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
        'Dim dtTodate As DateTime = Convert.ToDateTime(dtTodate)

        Dim dt1 As String
        Dim dt2 As String
        Dim dt3 As String
        dt1 = ddlmonth.SelectedItem.Value
        dt2 = ddlYear.SelectedItem.Text
        Dim dtprevmonth As Integer
        Dim asspre As Integer
        asspre = 13
        If dt1 = 12 Then
            dtprevmonth = dt1 - 1
            Dim dtprevmonth1 As String
            dtprevmonth1 = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtprevmonth)
            fromdate = "16" + "/" + dtprevmonth1 + "/" + dt2
        Else
            If dt1 = 1 Then
                dtprevmonth = asspre - 1
                dt3 = dt2 - 1
                Dim dtprevmonth1 As String
                dtprevmonth1 = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtprevmonth)
                fromdate = "16" + "/" + dtprevmonth1 + "/" + dt3
            Else
                dtprevmonth = dt1 - 1
                Dim dtprevmonth1 As String
                dtprevmonth1 = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtprevmonth)
                fromdate = "16" + "/" + dtprevmonth1 + "/" + dt2
            End If
        End If

        todate = "15" + "/" + dt1 + "/" + dt2

        fromdate = ObjCommon.GetUSFormatDate(fromdate)
        todate = ObjCommon.GetUSFormatDate(todate)

        Dim dtFromdate As DateTime = Convert.ToDateTime(fromdate)
       
        Dim dtTodate As DateTime = Convert.ToDateTime(todate)
        Dim Datedifference As Integer = (dtTodate - dtFromdate).Days
        If Datedifference > 30 Then
            'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('The date difference between From Date & To Date should not be more than 30 days');", True)
            lbldisplay.Visible = True
            lbldisplay.Text = "The date difference between From Date & To Date should not be more than 30 days"
        Else
        
            Response.Redirect("viewIncentivedata.aspx?branchids=" & branchid & "&fromdate=" & fromdate & "&todate=" & todate & "&isHist=" & isHist)

        End If
    End Sub


End Class
