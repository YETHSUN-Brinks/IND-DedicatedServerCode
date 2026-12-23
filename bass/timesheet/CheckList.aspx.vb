

Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
'Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS

    Partial Class CheckList
        Inherits System.Web.UI.Page
        Public cn As New SqlConnection
        Public cmd As New SqlCommand
        Public da As New SqlDataAdapter
        Public ds As New DataSet
        Public Flag As String

        '-------------------------
        Private Image_Name As String = Nothing
        Private Image As String
        Dim IMAGE_DOWN As String = Server.MapPath("~/images/down.gif")
        Dim IMAGE_UP As String = Server.MapPath("~/images/up.gif")
        Public ReadOnly PAGE_SIZE As Int16 = 20
        Private bSearch As Boolean
        Public currpage As Integer
        Private ViewFlag As Boolean


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Try
                Dim RetValue As Integer
                Master.Page.Title = "Employee Check Status"


                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("checklist.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        'BtnLogout.Visible = Session("IsCheckOut")
                        'BtnLogin.Visible = Session("IsCheckIn")

                        SortOrder = "fname"
                        lblsearch.Text = " where ischeck = 5"
                        bindbranch()
                        bindrole()
                        BindCheckStaus()
                        BindStatus(Nothing)
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Public Function getdate() As String
            Dim curdate As String
            curdate = System.DateTime.Now
            Return Format(curdate, "dd/MM/yyyy")
        End Function
        Public Function gettime() As String
            Dim curdate As String
            curdate = System.DateTime.Now
            Return Format(curdate, "HH:mm")
        End Function


        Private Sub bindrole()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Try
                obj.OrderBy = " order by employeetype"
                drrole.DataSource = obj.Getdesignation(True)
                drrole.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try
        End Sub


        Protected Sub BtnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLogin.Click
            Response.Redirect("CheckInMutiple.aspx")
        End Sub

        Protected Sub BtnLogout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLogout.Click
            Response.Redirect("CheckOutMultiple.aspx")
        End Sub

        Protected Sub BtnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnCancel.Click
            Response.Redirect("CheckList.aspx")
        End Sub

        Protected Sub BtnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnHome.Click
            Response.Redirect("~/default.aspx")
        End Sub

        Private Sub bindbranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Try
                obj.WhereClause = Session("BRANCH_IDS")
                drbranch.DataSource = obj.Getbranch(True)
                drbranch.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try
        End Sub
        Private Sub BindStatus(ByVal ComandName As String)
            Dim objStatus As New BASS.BrinksArya.BusinessLogicLayer.LoginUsers
            objStatus.WhereClause = lblsearch.Text.ToString
            Dim objpds As New PagedDataSource

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objStatus.OrderBy = " Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objStatus.OrderBy = " Order by " & SortOrder
                Image = IMAGE_UP
            End If

            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If


            objpds.DataSource = objStatus.GetCheckStatus(False)
            objpds.AllowPaging = True
            objpds.PageSize = PAGE_SIZE

            objpds.CurrentPageIndex = currpage - 1
            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If
            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            dlbc.DataSource = objpds
            dlbc.DataBind()
            ViewState("pagecount") = objpds.PageCount 'Gets no.of pages neccessary to display all items in datagrid  '
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                FillPages() 'call fillPages() function'
            End If
            ' FillPages() 'call fillPages() function'
            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount

        End Sub
        Private Sub FillPages()
            Dim i As Integer
            ddlpages.Items.Clear()
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click

            Dim strQuery As New StringBuilder

            Try
                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                ddlpages.Items.Clear()

                If Convert.ToInt32(Me.drbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & drbranch.SelectedValue) Else strQuery.Append(" and branchid =" & drbranch.SelectedValue)
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(Session("BRANCH_IDS"))
                End If

                If Not Textfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE fullname like '%" & Textfname.Text.Trim & "%'") Else strQuery.Append(" and  fullname like '%" & Textfname.Text.Trim & "%'")
                End If
                'If Not Textmname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE mname like '%" & Textmname.Text.Trim & "%'") Else strQuery.Append(" and  mname like  '%" & Textmname.Text.Trim & "%'")
                'End If
                'If Not Textlname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE lname like  '%" & Textlname.Text.Trim & "%'") Else strQuery.Append(" and  lname like  '%" & Textlname.Text.Trim & "%'")
                'End If

               

                If Convert.ToInt32(Me.drrole.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where employeetypeid = " & drrole.SelectedValue) Else strQuery.Append(" and employeetypeid = " & drrole.SelectedValue)
                End If

                ''If Me.drrole.SelectedItem.Value = "ATM" Then
                ''    If strQuery.Length = 0 Then strQuery.Append(" where isatmorole =" & 1) Else strQuery.Append(" and isatmorole =" & 1)
                ''End If
                ''If Me.drrole.SelectedItem.Value = "Driver" Then
                ''    If strQuery.Length = 0 Then strQuery.Append(" where isdriverrole =" & 1) Else strQuery.Append(" and isdriverrole =" & 1)
                ''End If
                ''If Me.drrole.SelectedItem.Value = "Gunman" Then
                ''    If strQuery.Length = 0 Then strQuery.Append(" where isgunmanrole =" & 1) Else strQuery.Append(" and isgunmanrole =" & 1)
                ''End If
                ''If Me.drrole.SelectedItem.Value = "loader" Then
                ''    If strQuery.Length = 0 Then strQuery.Append(" where isloaderrole =" & 1) Else strQuery.Append(" and isloaderrole =" & 1)
                ''End If

                If Convert.ToInt32(Me.DdStatus.SelectedIndex) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where ischeck = " & DdStatus.SelectedIndex - 1) Else strQuery.Append(" and ischeck = " & DdStatus.SelectedIndex - 1)
                End If
                Dim st As Integer
                st = DdStatus.SelectedIndex


                lblsearch.Text = strQuery.ToString
                BindStatus(Nothing)
                FillPages()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try


        End Sub

        Private Sub BindCheckStaus()
            Dim status As New ArrayList()
            status.Add("--Select--") '------- 0 DataBase Null
            status.Add("Checkout") '------- 1 DataBase Null 0
            status.Add("Checkin") '------- 2 DataBase Null 1
            DdStatus.DataSource = status
            DdStatus.DataBind()

        End Sub

        Protected Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound

            Dim ibsort As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If

            End Select


            '    If dlbc.Items.Count > 0 Then
            Dim LblStatusId As Label
            Dim LblStatus As Label
            Dim LblUserNameLogOut As Label
            Dim LblUserDateTimeLogOut As Label
            Dim LblUserDateTimeLogIn As Label


            Select Case e.Item.ItemType
                Case ListItemType.Item
                    LblStatusId = CType(e.Item.FindControl("LblStatusId"), Label)
                    LblStatus = CType(e.Item.FindControl("LblStatus"), Label)
                    LblUserNameLogOut = CType(e.Item.FindControl("LblUserNameLogOut"), Label)
                    LblUserDateTimeLogOut = CType(e.Item.FindControl("LblUserDateTimeLogOut"), Label)
                    LblUserDateTimeLogIn = CType(e.Item.FindControl("LblUserDateTimeLogIn"), Label)

                    If LblUserDateTimeLogOut.Text = "01/01/1900 00:00" Then
                        LblUserDateTimeLogOut.Text = ""
                    End If

                    If LblUserDateTimeLogIn.Text = "01/01/1900 00:00" Then
                        LblUserDateTimeLogIn.Text = ""
                    End If

                    If LblStatusId.Text = "True" Then
                        LblStatus.Text = "Check In"
                        LblUserNameLogOut.Text = ""
                    Else
                        LblStatus.Text = "Check Out"
                    End If

                Case ListItemType.AlternatingItem
                    LblStatusId = CType(e.Item.FindControl("LblStatusId"), Label)
                    LblStatus = CType(e.Item.FindControl("LblStatus"), Label)
                    LblUserNameLogOut = CType(e.Item.FindControl("LblUserNameLogOut"), Label)
                    LblUserDateTimeLogOut = CType(e.Item.FindControl("LblUserDateTimeLogOut"), Label)
                    LblUserDateTimeLogIn = CType(e.Item.FindControl("LblUserDateTimeLogIn"), Label)

                    If LblUserDateTimeLogIn.Text = "01/01/1900 00:00" Then
                        LblUserDateTimeLogIn.Text = ""
                    End If

                    If LblUserDateTimeLogOut.Text = "01/01/1900 00:00" Then
                        LblUserDateTimeLogOut.Text = ""
                    End If

                    If LblStatusId.Text = "True" Then
                        LblStatus.Text = "Check In"
                        LblUserNameLogOut.Text = ""
                    Else
                        LblStatus.Text = "Check Out"
                    End If

                Case ListItemType.SelectedItem
                    LblStatusId = CType(e.Item.FindControl("LblStatusId"), Label)
                    LblStatus = CType(e.Item.FindControl("LblStatus"), Label)
                    LblUserNameLogOut = CType(e.Item.FindControl("LblUserNameLogOut"), Label)
                    LblUserDateTimeLogOut = CType(e.Item.FindControl("LblUserDateTimeLogOut"), Label)
                    LblUserDateTimeLogIn = CType(e.Item.FindControl("LblUserDateTimeLogIn"), Label)

                    If LblUserDateTimeLogOut.Text = "1/1/1900" Then
                        LblUserDateTimeLogOut.Text = ""
                    End If

                    If LblUserDateTimeLogIn.Text = "1/1/1900" Then
                        LblUserDateTimeLogIn.Text = ""
                    End If


                    If LblStatusId.Text = "0" Then
                        LblStatus.Text = "Check Out"
                        LblUserDateTimeLogIn.Text = ""
                    Else
                        LblStatus.Text = "Check In"
                    End If

            End Select


            'End If

        End Sub




        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStatus(imgbtn.CommandName)
        End Sub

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
        '
        ' SortAscending property is tracked in ViewState
        '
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

        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            BindStatus(Nothing)
        End Sub

        Public Function getdate1(ByVal str As String) As String
            'Dim curdate As Date
            Dim dt As String
            Dim tm As String
            Dim dtandtm As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            dt = objcommon.getBritishFormatDate(CDate(str))
            tm = objcommon.gettime(str)
            dtandtm = dt & " " & tm
            Return dtandtm
        End Function


    End Class

End Namespace