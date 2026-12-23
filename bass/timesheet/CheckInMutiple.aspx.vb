


Imports System.Data
Imports System.Data.SqlClient
'Imports BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS



    Partial Class CheckInMutiple
        Inherits System.Web.UI.Page
        Public cn As New SqlConnection
        Public cmd As New SqlCommand
        Public da As New SqlDataAdapter
        Public ds As New DataSet
        Public value As String
        Private ViewFlag As Boolean
        Public Flag As String
        '------------
        Dim IMAGE_DOWN As String = Server.MapPath("~/images/down.gif")
        Dim IMAGE_UP As String = Server.MapPath("~/images/up.gif")
        Public ReadOnly ADDTIMECHECK As String = "return TxtTime"
        Public ReadOnly PAGE_SIZE As Int16 = 20
        Private Image As String
        Private bSearch As Boolean
        Private Image_Name As String = Nothing
        Public currpage As Integer



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Try
                Dim RetValue As Integer
                Master.Page.Title = "Check in Users"
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("CheckInMutiple.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        SortOrder = "fname"
                        If Session("IsCheckIn") = 1 Then
                            lblsearch.Text = "where employeeid=0"
                        Else
                            lblsearch.Text = "where employeeid = (select employeeid  from V_User where userid = " & Session("UserId") & ")"
                        End If

                        bindbranch()
                        bindrole()
                        BindStatus(Nothing)
                    End If
                End If
                LblLogOutUser.Text = ""
                LblLoginUser.Text = ""
                LblLogOut.Visible = False
                LblLogOutUser.Visible = False

                'Me.BtnLoginUser.Attributes.Add("OnClick", "return isValidDate();")
                'Me.BtnLoginExitUser.Attributes.Add("OnClick", "return isValidDate();")
                'Me.BtnLoginUser.Attributes.Add("OnClick", "return isValidTime();")
                'Me.BtnLoginExitUser.Attributes.Add("OnClick", "return isValidTime();")

                Me.BtnLoginUser.Attributes.Add("onclick", " return getconfirmLogin(this.checked,this.id,'Chklogin');")
                Me.BtnLoginExitUser.Attributes.Add("onclick", " return getconfirmLogin(this.checked,this.id,'Chklogin');")


            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../ErrMessage.aspx")
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../ErrMessage.aspx")
            traperror.Dispose()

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


            Dim Chklogin As CheckBox
            Dim currtime As TextBox
            Dim currdate As TextBox

            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim imagebtndate1 As String
            Dim chksub As CheckBox
            Dim chkall As CheckBox
            Dim textbx1 As TextBox
            Dim textbxstrdate As String
            Dim textbxstrtime As String
            Dim textbx2 As TextBox
            Dim logindatetime As String
            Dim logindate As String
            Dim logintime As String

            Dim lbllogindatetimedisplay As Label


            Dim ONLY_TIME As String = "javascript:if((event.keyCode < 48) ||(event.keyCode > 58)){alert('Only Enter Time');event.returnValue = false;}"

            Select Case e.Item.ItemType

                Case ListItemType.Item
                    Chklogin = CType(e.Item.FindControl("Chklogin"), CheckBox)
                    currtime = CType(e.Item.FindControl("currtime"), TextBox)
                    lbllogindatetimedisplay = CType(e.Item.FindControl("lbllogindatetimedisplay"), Label)
                    currdate = CType(e.Item.FindControl("currdate"), TextBox)

                    'currtime.Attributes.Add("onblur", "return isValidTime('" & currtime.ClientID & "')")
                    'currdate.Attributes.Add("onblur", "return isValidDate('" & currdate.ClientID & "')")

                    If lbllogindatetimedisplay.Text = "01/01/1900 00:00" Then
                        lbllogindatetimedisplay.Visible = False
                    Else
                        lbllogindatetimedisplay.Visible = True
                    End If


                    ''----------------------------------------------------
                    imagebtndate1 = CType(e.Item.FindControl("LblCheckoutdatetime"), Label).Text
                    chksub = CType(e.Item.FindControl("Chklogin"), CheckBox)
                    textbx1 = CType(e.Item.FindControl("currdate"), TextBox)
                    textbxstrdate = Convert.ToString(textbx1.Text)
                    textbx2 = CType(e.Item.FindControl("currtime"), TextBox)
                    textbxstrtime = textbx2.Text


                    Dim firstdate As String = objcommon.getBritishFormatDate(imagebtndate1)
                    Dim firsttime As String = objcommon.gettime(imagebtndate1)
                    Dim secondtime As String = objcommon.gettime(textbxstrtime)
                    Dim seconddate As String = textbx1.Text 'Convert.ToDateTime(textbxstrdate).ToString  ' Format(CDate(textbxstrdate), "MM/dd/yyyy")

                    chksub.Attributes.Add("onclick", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In','Last Check Out');")
                    textbx2.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In','Last Check Out');")
                    textbx1.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In',' Last Check Out');")

                    'Me.BtnLoginUser.Attributes.Add("onclick", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In',' Last Check Out');")
                    ''----------------------------------------------------


                Case ListItemType.AlternatingItem
                    Chklogin = CType(e.Item.FindControl("Chklogin"), CheckBox)
                    currtime = CType(e.Item.FindControl("currtime"), TextBox)
                    lbllogindatetimedisplay = CType(e.Item.FindControl("lbllogindatetimedisplay"), Label)
                    currdate = CType(e.Item.FindControl("currdate"), TextBox)

                    'currtime.Attributes.Add("onblur", "return isValidTime('" & currtime.ClientID & "')")
                    'currdate.Attributes.Add("onblur", "return isValidDate('" & currdate.ClientID & "')")

                    If lbllogindatetimedisplay.Text = "01/01/1900 00:00" Then
                        lbllogindatetimedisplay.Visible = False
                    Else
                        lbllogindatetimedisplay.Visible = True
                    End If

                    ''----------------------------------------------------
                    imagebtndate1 = CType(e.Item.FindControl("LblCheckoutdatetime"), Label).Text
                    chksub = CType(e.Item.FindControl("Chklogin"), CheckBox)
                    textbx1 = CType(e.Item.FindControl("currdate"), TextBox)
                    textbxstrdate = Convert.ToString(textbx1.Text)
                    textbx2 = CType(e.Item.FindControl("currtime"), TextBox)
                    textbxstrtime = textbx2.Text

                    Dim firstdate As String = objcommon.getBritishFormatDate(imagebtndate1)
                    Dim firsttime As String = objcommon.gettime(imagebtndate1)
                    Dim secondtime As String = objcommon.gettime(textbxstrtime)
                    Dim seconddate As String = textbx1.Text 'Convert.ToDateTime(textbxstrdate).ToString  ' Format(CDate(textbxstrdate), "MM/dd/yyyy")

                    chksub.Attributes.Add("onclick", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In',' Last Check Out');")
                    textbx2.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In',' Last Check Out ');")
                    textbx1.Attributes.Add("onchange", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In',' Last Check Out ');")

                    ' Me.BtnLoginUser.Attributes.Add("onclick", "return getDateTimeValidation('" & firstdate & "','" & firsttime & "'," & textbx1.ClientID & "," & textbx2.ClientID & ",'Check In',' Last Check Out');")

                    ''----------------------------------------------------
            End Select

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

        Public Function getdate() As String
            Dim tm As String
            tm = Format(System.DateTime.Now, "dd/MM/yyyy")
            Return tm
        End Function
        Public Function gettime() As String
            Dim curdate As String
            curdate = Format(System.DateTime.Now, "HH:mm")
            Return curdate
        End Function

        Protected Sub BtnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnHome.Click
            Response.Redirect("~/default.aspx")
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
        Private Sub bindbranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Try
                obj.WhereClause = Session("BRANCH_IDS")
                drbranch.DataSource = obj.Getbranch(True)
                drbranch.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub


        Private Sub bindrole()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Try
                'obj.WhereClause = "where employeetypeid in (2,14,15,16,13)"
                obj.WhereClause = ""
                obj.OrderBy = " order by employeetype"
                drrole.DataSource = obj.Getdesignation(True)
                drrole.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click

            Try

            
                Dim strQuery As New StringBuilder
                'Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
                'Try
                If Convert.ToInt32(Me.drbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & drbranch.SelectedValue) Else strQuery.Append(" and branchid =" & drbranch.SelectedValue)
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(Session("BRANCH_IDS"))
                End If


                If Not Textfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE fullname like  '%" & Textfname.Text.Trim & "%'") Else strQuery.Append(" and  fullname like '%" & Textfname.Text.Trim & "%'")
                End If
                'If Not Textmname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE mname like  '" & Textmname.Text.Trim & "%'") Else strQuery.Append(" or mname like  '" & Textmname.Text.Trim & "%'")
                'End If
                'If Not Textlname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE lname like  '" & Textlname.Text.Trim & "%'") Else strQuery.Append(" or lname like  '" & Textlname.Text.Trim & "%'")
                'End If

                

                If Convert.ToInt32(Me.drrole.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where employeetypeid=" & drrole.SelectedValue) Else strQuery.Append(" and employeetypeid =" & drrole.SelectedValue)
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append("where employeeid not in (select employeeid from dbo.T_CheckMst where ischeck = 1) ") Else strQuery.Append(" and  employeeid not in (select employeeid from dbo.T_CheckMst where ischeck = 1) ")
                End If

                lblsearch.Text = strQuery.ToString
                If Session("IsCheckIn") = 1 Then
                    lblsearch.Text = strQuery.ToString
                Else
                    lblsearch.Text = "where employeeid = (select employeeid  from V_User where userid = " & Session("UserId") & ")"
                End If

                BindStatus(Nothing)
                FillPages()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try

        End Sub


        Private Sub BindStatus(ByVal ComandName As String)

            Dim objStatus As New BASS.BrinksArya.BusinessLogicLayer.LoginUsers
            objStatus.WhereClause = lblsearch.Text.ToString
            Dim objPds As New PagedDataSource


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

            objStatus.WhereClause = lblsearch.Text


            objPds.DataSource = objStatus.GetCheckOut()
            objPds.AllowPaging = True
            objPds.PageSize = PAGE_SIZE

            objPds.CurrentPageIndex = currpage - 1
            If (objPds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objPds.CurrentPageIndex = currpage - 1
            End If
            lblpagecount.Text = "Total Count = " & objPds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objPds.PageCount
            dlbc.DataSource = objPds
            dlbc.DataBind()
            ViewState("pagecount") = objPds.PageCount 'Gets no.of pages neccessary to display all items in datagrid  '
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                FillPages() 'call fillPages() function'
            End If
            lblpagecount.Text = "Total Count = " & objPds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objPds.PageCount

        End Sub

        Private Sub FillPages()
            Dim i As Integer
            ddlpages.Items.Clear()
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub

        Protected Sub BtnLoginUser_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLoginUser.Click
            Try
                SubmitValue(True)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try
            
        End Sub

        Public Sub SubmitValue(ByVal VReturn As Boolean)

            Try
                LblLogOutUser.Text = ""
                LblLoginUser.Text = ""
                Dim Chklogin As CheckBox
                Dim empid As LinkButton
                Dim currdate As TextBox
                Dim currtime As TextBox
                Dim lbllogin As Label

                Dim userid As Integer
                userid = Session("UserId")


                Dim inusers As String
                inusers = ""

                Dim allusers As String
                allusers = ""

                Dim obj As New BASS.BrinksArya.BusinessLogicLayer.LoginUsers
                Dim objCom As New BASS.BrinksArya.BusinessLogicLayer.Common
                Dim Retunrvalue As Integer

                For Each itm As DataListItem In Me.dlbc.Items
                    Chklogin = CType(itm.FindControl("chklogin"), CheckBox)
                    empid = CType(itm.FindControl("userid"), LinkButton)
                    currdate = CType(itm.FindControl("currdate"), TextBox)
                    currtime = CType(itm.FindControl("currtime"), TextBox)
                    lbllogin = CType(itm.FindControl("lbllogin"), Label)

                    If Chklogin.Checked = True Then
                        obj.employeeid = Val(empid.Text)
                        obj.userid = userid
                        obj.Checkindatetime = objCom.GetUSFormatDate(currdate.Text) & " " & currtime.Text
                        Retunrvalue = obj.InsertCheckIn()

                        If Retunrvalue > 0 Then
                            inusers = lbllogin.Text + "," + inusers.ToString
                        End If

                        If Len(inusers) > 0 Then
                            LblLoginUser.Text = Left(inusers.ToString, Len(inusers.ToString) - 1)
                        End If


                        If Retunrvalue = -1 Then
                            allusers = lbllogin.Text + "," + allusers.ToString
                            VReturn = True
                            LblLogOut.Visible = True
                            LblLogOutUser.Visible = True
                        End If

                        If Len(allusers) > 0 Then
                            LblLogOutUser.Text = Left(allusers.ToString, Len(allusers.ToString) - 1)
                        End If
                    End If
                Next

                If VReturn = False Then
                    objCom.Dispose()
                    obj.Dispose()
                    Response.Redirect("CheckList.aspx")
                Else
                    BindStatus(Nothing)
                    objCom.Dispose()
                    obj.Dispose()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")

            End Try
        End Sub

        Public Sub UserStatus(ByVal userid As String)

            Dim da As SqlDataAdapter

            Dim ds As New DataSet


            Dim MasterUsers As New DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
            Dim qry As String
            qry = "SELECT dbo.T_Employee.employeeid,dbo.T_Employee.fname + ' ' + dbo.T_Employee.lname + ' ' + dbo.T_Employee.mname AS FullName, isnull(dbo.T_TimeSheet.isCheck,0)as 'ischeck' FROM dbo.T_Employee LEFT OUTER JOIN dbo.T_TimeSheet ON dbo.T_Employee.employeeid = dbo.T_TimeSheet.employeeid where dbo.T_Employee.employeeid in ("

            da = New SqlDataAdapter(qry & userid & ")", conn)
            da.Fill(ds)

            Dim CheckList As DataTable = ds.Tables(0)
            Dim rowsOut As DataRow() = CheckList.Select("ischeck ='False'")
            Dim rowsIn As DataRow() = CheckList.Select("ischeck ='True'")

            Dim CheckIn As String
            CheckIn = ""
            For Each rw As DataRow In rowsOut
                CheckIn = rw.Item(1).ToString + "," + CheckIn.ToString
            Next
            If Len(CheckIn) > 0 Then
                LblLoginUser.Text = Left(CheckIn.ToString, Len(CheckIn.ToString) - 1)
            End If


            Dim CheckOut As String
            CheckOut = ""
            For Each rw As DataRow In rowsIn
                CheckOut = rw.Item(1).ToString + "," + CheckOut.ToString
            Next
            If Len(CheckOut) > 0 Then
                LblLogOutUser.Text = Left(CheckOut.ToString, Len(CheckOut.ToString) - 1)
            End If



        End Sub


        Private Function GetDataGridDataSet() As DataTable
            Dim t_stop As New DataTable
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dgr As DataGridItem
            t_stop.TableName = "t_stop"
            Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
            Dim HOdate As New DataColumn("HOdate", System.Type.GetType("System.String"))
            Dim newstatusid As New DataColumn("newstatusid", System.Type.GetType("System.Int64"))
            Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
            Dim HOreasonid As New DataColumn("HOreasonid", System.Type.GetType("System.Int64"))
            Dim HOaddedby As New DataColumn("HOaddedby", System.Type.GetType("System.Int64"))
            Dim RetVal As New DataColumn("retval", System.Type.GetType("System.Int64"))
            Dim StopName As New DataColumn("StopName", System.Type.GetType("System.String"))
            Dim StopDesc As New DataColumn("StopDesc", System.Type.GetType("System.String"))
            Dim Message As New DataColumn("Message", System.Type.GetType("System.String"))

            t_stop.Columns.Add(stopid)
            t_stop.Columns.Add(HOdate)
            t_stop.Columns.Add(newstatusid)
            t_stop.Columns.Add(statusid)
            t_stop.Columns.Add(HOreasonid)
            t_stop.Columns.Add(HOaddedby)
            t_stop.Columns.Add(RetVal)
            t_stop.Columns.Add(StopName)
            t_stop.Columns.Add(StopDesc)
            t_stop.Columns.Add(Message)


            Dim dr As DataRow
            For Each dgr In Me.dlbc.Items
                Dim chk As CheckBox
                chk = CType(dgr.FindControl("chk"), CheckBox)
                If chk.Checked = True Then
                    Dim lblstopname, lblstopdesc As Label
                    Dim ddlreason As DropDownList
                    Dim txthodate As TextBox
                    lblstopname = CType(dgr.FindControl("lblstopname"), Label)
                    lblstopdesc = CType(dgr.FindControl("lblstopdesc"), Label)
                    ddlreason = CType(dgr.FindControl("ddlreason"), DropDownList)
                    txthodate = CType(dgr.FindControl("txthodate"), TextBox)

                    dr = t_stop.NewRow()
                    dr("stopid") = Me.dlbc.DataKeys(dgr.ItemIndex)
                    dr("HOdate") = objcommon.GetUSFormatDate(txthodate.Text)
                    dr("newstatusid") = ConfigurationManager.AppSettings("StopHOrequest")
                    dr("statusid") = ConfigurationManager.AppSettings("StopActive")
                    dr("HOreasonid") = ddlreason.SelectedItem.Value
                    dr("HOaddedby") = Session("userid")
                    dr("StopName") = lblstopname.Text
                    dr("StopDesc") = lblstopdesc.Text
                    t_stop.Rows.Add(dr)
                End If
            Next
            objcommon.Dispose()
            Return t_stop
        End Function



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

        Protected Sub BtnLoginExitUser_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLoginExitUser.Click
            Try
                SubmitValue(False)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../blankpage.aspx")
            End Try
        End Sub
    End Class
End Namespace
