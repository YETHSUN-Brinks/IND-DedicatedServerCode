Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports ClosedXML
Imports ClosedXML.Excel

Namespace BASS
    Partial Class Getpendingstopnew
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private currpage As Integer
        Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Me.lblheader.Text = "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                "<tr> " & _
                                 "<td valign=top><img src=" & Application("APPLICATION_PATH") & "/images/logo.gif border=0 ></td>" & _
                                 "<td width=100%>" & _
                                  "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                   "<tr>" & _
                                    "<td width=100% align=center>" & _
                                           "<font size=5 color=#ffffff face=Impact> Brinks </font>" & _
                                           "<font size=5 color=#ffffff face=impact>" & _
                                             "<i>e</i>" & _
                                           "</font>" & _
                                           "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" & _
                                           "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                           "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                                           "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>" & _
                                         "</td>" & _
                                   "</tr>" & _
                                   "<tr>" & _
                                    "<td width=100% valign=bottom>" & _
                                     "<table cellspacing=2 cellpadding=1 border=0 width=100%>" & _
                                      "<tr>" & _
                                       "<td width=85%>&nbsp;</td>" & _
                                       "<td><a href=# title=Help>Help</a></td>" & _
                                       "<td><a href=# title=Contact>Contact</a></td>" & _
                                      "</tr>" & _
                                     "</table>" & _
                                    "</td>" & _
                                   "</tr>" & _
                                  "</table>" & _
                                 "</td>" & _
                                "</tr>" & _
                               "</table>"

            Try
                If Session("UserId") = Nothing Then
                    Server.Transfer("~\logout.aspx")
                Else
                    If Not Page.IsPostBack Then

                        ViewState("filter") = "desc"
                        txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                        BindBranch()
                        BindCustomer(-1)
                        BindBillCustomer()
                        ddlrouteid.Items.Insert(0, New ListItem("--select Route--", "0"))
                        'lbltotalcount.Visible = False
                        'lbltotalrecords.Visible = False
                    End If
                End If
            Catch er As Exception

            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            Obj.OrderBy = " Order by branchname"
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        Private Sub BindBillCustomer()
            Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            O.OrderBy = "order by billtocustomer"
            'ddlbilltocust.DataSource = O.GetCitCustomer(True)
            ddlbilltocust.DataSource = O.GetAtmBillToCustomer(True)

            ddlbilltocust.DataBind()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            objbank.OrderBy = " Order by customername"
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        Protected Sub ibsearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dsStop As New DataSet()
            dggetcdp.CurrentPageIndex = 0
            Bindgetpendingstop(Nothing)
        End Sub
        Private Overloads Sub Bindgetpendingstop(ByVal ComandName As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun 
            Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dsStop As New DataSet()
            Dim totalrows As Integer
            Dim totalrowsvideo As Integer
            Dim Rows As DataRow()
            Dim Rowsvideo As DataRow()


            If Not ComandName Is Nothing Then SortOrder = ComandName

            ' Toggle sort order

            If Not SortAscending Then
                obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
  

            Else
                obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
               

            End If
            ' obj.Fromdate = objCommon.GetUSFormatDate(txtfromdate.Text)
            obj.frdate = objCommon.GetUSFormatDate(txtfromdate.Text)
            If ddlbranch.SelectedIndex = 0 Then
                obj.branchcode = ""
            Else
                obj.branchcode = ddlbranch.SelectedValue
            End If
            If ddlbilltocust.SelectedIndex = 0 Then
                obj.Billtocustomerid = ""
            Else
                obj.Billtocustomerid = ddlbilltocust.SelectedValue
            End If
            If ddlcustname.SelectedIndex = 0 Then
                obj.Customer = ""
            Else
                obj.Customer = ddlcustname.SelectedValue
            End If
            If ddlrouteid.SelectedIndex = 0 Then
                obj.routeno = ""
            Else
                obj.routeno = ddlrouteid.SelectedValue
            End If
            If txtstop.Text = "" Then
                obj.atmids = ""
            Else
                obj.atmids = txtstop.Text
            End If
            If ddltype.SelectedIndex = 0 Then
                obj.ModifiedBy = ddltype.SelectedValue
            ElseIf ddltype.SelectedIndex = 1 Then
                obj.ModifiedBy = ddltype.SelectedValue
            ElseIf ddltype.SelectedIndex = 2 Then
                obj.ModifiedBy = ddltype.SelectedValue
            End If
            'If ddlroutetype.SelectedIndex = 0 Then
            '    obj.routetype = ddlroutetype.SelectedItem.Text
            'Else
            '    obj.routetype = ddlroutetype.SelectedItem.Text
            'End If
            dsStop = obj.BindGetpendingphotovideo()
            Dim dtView As New DataView()



            If dsStop.Tables(0).Rows.Count > 0 Then
                dtView = dsStop.Tables(0).DefaultView

                'If Convert.ToString(ViewState("SortOrder")) <> "" Then
                '    dtView.Sort = ViewState("SortOrder").ToString()
                'Else
                '    dtView.Sort = "branchname Asc"
                'End If

                If ViewState("filter") = "desc" Then

                    ViewState("filter") = "asc"

                Else

                    ViewState("filter") = "desc"

                End If

                If ComandName = "branchname" Then
                    dtView.Sort = "branchname" + " " + ViewState("filter")
                ElseIf ComandName = "runno" Then
                    dtView.Sort = "runno" + " " + ViewState("filter")
                ElseIf ComandName = "billtocustomer" Then
                    dtView.Sort = "billtocustomer" + " " + ViewState("filter")
                ElseIf ComandName = "atmnumber" Then
                    dtView.Sort = "atmnumber" + " " + ViewState("filter")
                ElseIf ComandName = "AtmO 1 Name" Then
                    dtView.Sort = "AtmO 1 Name" + " " + ViewState("filter")
                ElseIf ComandName = "AtmO 2 Name" Then
                    dtView.Sort = "AtmO 2 Name" + " " + ViewState("filter")
                ElseIf ComandName = "AtmO 1 Cell Number" Then
                    dtView.Sort = "AtmO 1 Cell Number" + " " + ViewState("filter")
                ElseIf ComandName = "AtmO 2 Cell Number" Then
                    dtView.Sort = "AtmO 2 Cell Number" + " " + ViewState("filter")

                ElseIf ComandName = "customername" Then
                    dtView.Sort = "customername" + " " + ViewState("filter")
                End If

                dggetcdp.DataSource = dtView

                dggetcdp.DataBind()
                'totalrows = dsStop.Tables(0).Rows.Count
                Rows = dsStop.Tables(0).Select("Photo_Synchronization_Pending = 'YES'")
                totalrows = Rows.Length


                Rowsvideo = dsStop.Tables(0).Select("Video_Synchronization_Pending = 'YES'")
                totalrowsvideo = Rowsvideo.Length
 
                lbltotalrecords.Visible = True
                lbltotalrecords.Text = totalrows
                lbltotalrecordsvideo.Visible = True
                lbltotalrecordsvideo.Text = totalrowsvideo
                dsStop.Dispose()
            Else
                dggetcdp.DataSource = dsStop
                dggetcdp.DataBind()
                'lbltotalrecords.Visible = False
                'lbltotalcount.Visible = False
                totalrows = dsStop.Tables(0).Rows.Count
                lbltotalrecords.Text = ""
                lbltotalrecordsvideo.Text = ""
                'ViewState("ds") = dsStop
                dsStop.Dispose()
            End If


            'If dsStop.Tables(0).Rows.Count > 0 Then
            '    dggetcdp.DataSource = dsStop
            '    dggetcdp.DataBind()
            '    totalrows = dsStop.Tables(0).Rows.Count
            'End If
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dggetcdp.PageCount, dggetcdp.CurrentPageIndex, totalrows)
            obj.Dispose()

        End Sub
        'Sub Bindgetpendingstop()
        '    Dim obj As New BrinksArya.BusinessLogicLayer.stopimage
        '    Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim dsStop As New DataSet()
        '    obj.Fromdate = txtfromdate.Text
        '    dsStop = obj.BindGetpendingStop()
        '    If dsStop.Tables(0).Rows.Count > 0 Then
        '        dggetcdp.DataSource = dsStop
        '        dggetcdp.DataBind()
        '    End If
        'End Sub
        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
        '*********************************************************************
        ' SortAscending property is tracked in ViewState
        '*********************************************************************
        Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set
        End Property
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

        Protected Sub dggetcdp_PageIndexChanged(source As Object, e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dggetcdp.PageIndexChanged
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dsStop As New DataSet()
            Dim totalrows As Integer
            obj.frdate = objCommon.GetUSFormatDate(txtfromdate.Text)
            If ddlbranch.SelectedIndex = 0 Then
                obj.branchcode = ""
            Else
                obj.branchcode = ddlbranch.SelectedValue
            End If
            If ddlbilltocust.SelectedIndex = 0 Then
                obj.Billtocustomerid = 0
            Else
                obj.Billtocustomerid = ddlbilltocust.SelectedValue
            End If
            If ddlcustname.SelectedIndex = 0 Then
                obj.Customer = ""
            Else
                obj.Customer = ddlcustname.SelectedValue
            End If
            If ddlrouteid.SelectedIndex = 0 Then
                obj.routeno = ""
            Else
                obj.routeno = ddlrouteid.SelectedValue
            End If
            If txtstop.Text = "" Then
                obj.atmids = ""
            Else
                obj.atmids = txtstop.Text
            End If
            'If ddlstatus.SelectedIndex = 0 Then
            '    obj.statusname = ddlstatus.SelectedItem.Text
            'Else
            '    obj.statusname = ddlstatus.SelectedItem.Text
            'End If
            'If ddlroutetype.SelectedIndex = 0 Then
            '    obj.routetype = ddlroutetype.SelectedItem.Text
            'Else
            '    obj.routetype = ddlroutetype.SelectedItem.Text
            'End If
            dggetcdp.CurrentPageIndex = e.NewPageIndex
            Call Bindgetpendingstop(Nothing)
        End Sub

        Protected Sub Button1_Click(sender As Object, e As System.EventArgs) Handles Button1.Click
            ExportGridToExcel()
        End Sub
        Sub ExportGridToExcel()
            'Dim obj As New BrinksArya.BusinessLogicLayer.stopimage
            'Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            'Dim dsStop As New DataSet()
            'Using wb As New XLWorkbook()
            '    obj.Fromdate = objCommon.GetUSFormatDate(txtfromdate.Text)
            '    If ddlbranch.SelectedIndex = 0 Then
            '        obj.branchid = ""
            '    Else
            '        obj.branchid = ddlbranch.SelectedValue
            '    End If
            '    If ddlbilltocust.SelectedIndex = 0 Then
            '        obj.Billtocustomerid = 0
            '    Else
            '        obj.Billtocustomerid = ddlbilltocust.SelectedValue
            '    End If
            '    If ddlcustname.SelectedIndex = 0 Then
            '        obj.Customer = ""
            '    Else
            '        obj.Customer = ddlcustname.SelectedValue
            '    End If
            '    If ddlrouteid.SelectedIndex = 0 Then
            '        obj.routeid = ""
            '    Else
            '        obj.routeid = ddlrouteid.SelectedValue
            '    End If
            '    If txtstop.Text = "" Then
            '        obj.stopname = ""
            '    Else
            '        obj.stopname = txtstop.Text
            '    End If
            '    If ddlstatus.SelectedIndex = 0 Then
            '        obj.statusname = ddlstatus.SelectedItem.Text
            '    Else
            '        obj.statusname = ddlstatus.SelectedItem.Text
            '    End If
            '    If ddlroutetype.SelectedIndex = 0 Then
            '        obj.routetype = ddlroutetype.SelectedItem.Text
            '    Else
            '        obj.routetype = ddlroutetype.SelectedItem.Text
            '    End If
            '    dsStop = obj.BindGetpendingStop()

            '    wb.Worksheets.Add(dsStop.Tables(0))
            '    Response.Clear()

            '    Response.Buffer = True

            '    Response.Charset = ""

            '    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"

            '    Response.AddHeader("content-disposition", "attachment;filename=AllLogDetails.xlsx")

            '    Using MyMemoryStream As New MemoryStream()

            '        wb.SaveAs(MyMemoryStream)

            '        MyMemoryStream.WriteTo(Response.OutputStream)

            '        Response.Flush()


            '        Response.[End]()

            '    End Using
            'End Using



        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument

            Call Bindgetpendingstop(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument

            Call Bindgetpendingstop(imgbtn.CommandName)
        End Sub
        Protected Sub dggetcdp_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dggetcdp.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit, hllock As HyperLink
            Dim hladd As HyperLink
            Dim atmid, statusid As Integer
            Dim lbldslip, lblphy As String
            Dim txtdiff As Label

            Dim hlaccess, hlview As HyperLink

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If

            End Select
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer1(ddlbranch.SelectedItem.Value)
            Call BindRoute(ddlbranch.SelectedItem.Value, txtfromdate.Text)
        End Sub
        Public Sub BindRoute(ByVal branchid As String, ByVal dtfrom As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute 

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dt = DateTime.ParseExact(dtfrom, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            'Dim dt = ObjCommon.GetUSFormatDate("dtfrom")
            obj.OrderBy = " order by RouteNo"
            obj.WhereClause = " where  branchid in(" & branchid & ")"
            'ddlrouteid.DataSource = obj.Getrouteforbranch(branchid, dt)
            ddlrouteid.DataSource = obj.Get_BranchRoute()

            Me.ddlrouteid.DataBind()
            obj.Dispose()
            ddlrouteid.Items.Insert(0, New ListItem("--select Route--", "0"))
        End Sub
        Sub BindCustomer1(ByVal branchid As Integer)
            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            objbank.OrderBy = " Order by customername"
            'ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataSource = objbank.GetDistinctBranchCustomer(True)
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
    End Class
End Namespace
