Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class trupdatestops
        Inherits System.Web.UI.Page
        Private Image_Name As String
        Protected WithEvents dgupdateatm As System.Web.UI.WebControls.DataGrid
        Protected WithEvents btnsubmit As System.Web.UI.WebControls.Button
        Protected WithEvents lblsearch As System.Web.UI.WebControls.Label
        Private Image As String
        Dim dVal As Integer
        Dim Isallowed As Integer
        'Protected WithEvents txtat As System.Web.UI.WebControls.TextBox

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Try
                HdnBranchid.Value = Convert.ToString(Session("branchid"))
                getpermationforbranchhoildayroute()
                If Not Page.IsPostBack Then
                    Session("dval") = Nothing

                    If Request.QueryString("rid") = 3 And Request.QueryString("dcv") = 1 Then
                        btnsubmitatm.Visible = False
                        btnsumbitstops.Visible = True
                        
                    ElseIf Request.QueryString("rid") = 5 Then
                        btnsubmitatm.Visible = False
                    Else
                        btnsubmitatm.Visible = Session("IsAddAtmAllowed")
                    End If
                    btnsumbitstops.Visible = Session("IsAddStopAllowed")

                    Master.Page.Title = "Master Run - Update Stops"
                    Dim qu As String
                    qu = "where stopid in (" & Request.QueryString("stopids") & ")"
                    lbltitle.Text = "You are assinging Stops to Daily Run"
                    Dim drid As String = Request.QueryString("drid")
                    GetMasterRunInfo(drid)
                    FillDgStops("arrivaltime", qu)
                End If
                If Isallowed = 1 Then
                    Getisholiday(Request.QueryString("drid"))
                ElseIf Isallowed = 0 Then

                End If


            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub

        Public Function getpermationforbranchhoildayroute() As DataTable
            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()
            Dim sqlquery As String = "SELECT *  from Tbl_BranchwiseImage where  IsallowedHoildayRoute=1 and brnachid = " + HdnBranchid.Value + ""
            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                Isallowed = 1
            Else
                Isallowed = 0
            End If
            Return dt


        End Function
        Sub Getisholiday(ByVal dailyrunid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet
            obj.dailyrunid = dailyrunid
            ds = obj.ishoilday()

            If ds.Tables.Count > 0 Then
                If ds.Tables(0).Rows(0)("ishoilday") = 1 Then

                    btnsubmitatm.Visible = False

                ElseIf ds.Tables(0).Rows(0)("ishoilday") = 0 Then

                    btnsubmitatm.Visible = True

                End If

            End If

        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call FillDgStops(imgbtn.CommandName, Nothing)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call FillDgStops(imgbtn.CommandName, Nothing)
        End Sub
        Private Function GetMasterRunInfo(ByVal drid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim str, st As New Date
            obj.WhereClause = " where dailyrunid='" & drid & "'"
            itm = obj.GetDailyRun
            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            str = itm(0).starttime
            lblst.Text = GetTime(str)
            lblsd.Text = GetDate(str)
            st = itm(0).endtime
            lbled.Text = IIf(GetDate(st) = "01/01/1900", "", GetDate(st))
            lblet.Text = IIf(GetTime(st) = "00:00", "", GetTime(st))
            obj.Dispose()
        End Function
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Private Overloads Sub FillDgStops(ByVal ComandName As String, ByVal query As String)

            If Not ComandName Is Nothing Then SortOrder = ComandName

            If Request.QueryString("flg") = 1 Then
                Dim Obj As New BrinksArya.BusinessLogicLayer.Stops
                If Not SortAscending Then
                    Obj.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN1
                Else
                    Obj.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP1
                End If
                Obj.WhereClause = query
                dgupdatestops.DataSource = Obj.GetStops(False)
                dgupdatestops.DataBind()
                Obj.Dispose()
            ElseIf Request.QueryString("flg") = 2 Then
                Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunStop
                If Not SortAscending Then
                    Obj.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN1
                Else
                    Obj.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP1
                End If

                Obj.WhereClause = "where masterrunid='" & Request.QueryString("msid") & "' and updated=1"
                dgupdatestops.DataSource = Obj.GetMasterRunStop(False)
                dgupdatestops.DataBind()
                Obj.Dispose()
            ElseIf Request.QueryString("flg") = 3 Then
                Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunStop
                If Not SortAscending Then
                    Obj.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN1
                Else
                    Obj.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP1
                End If
                Obj.WhereClause = "where masterruncitid='" & Request.QueryString("mraid") & "' and updated=1"
                dgupdatestops.DataSource = Obj.GetMasterRunStop(False)
                dgupdatestops.DataBind()
                Obj.Dispose()
            End If


            ' Toggle sort order



            ' Get and Sets the record count and page defenition
            '   Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetArray.Count)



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

        Private Sub dgupdatestops_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgupdatestops.ItemDataBound
            Dim at As TextBox
            Dim btnupdate As Button
            Dim ibsort As ImageButton
            Dim servicegroupid As String
            Dim ddlservicetype As DropDownList
            Dim lblsrvicetypeid As String
            Dim lblgrpid As Label

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item

                    If Request.QueryString("rid") = 5 Then
                        lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                        Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                        obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim & " and isamtrequired=0 "
                        at = CType(e.Item.FindControl("txtat"), TextBox)
                        'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                        at.Attributes.Add("OnKeypress", ONLY_TIME)
                        btnupdate = CType(e.Item.FindControl("btnupdate"), Button)
                        btnupdate.Attributes.Add("OnClick", "return DateBetween('" & lblsd.Text & "','" & lblst.Text & "','" & lbled.Text & "','" & lblet.Text & " ','" & lblsd.Text & "'," & at.ClientID & ");")

                        ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
                        ddlservicetype.DataSource = obj.Getservicetype
                        ddlservicetype.DataBind()
                        lblsrvicetypeid = CType(e.Item.FindControl("lblsrvicetypeid"), Label).Text

                        If Not ddlservicetype.Items.FindByValue(lblsrvicetypeid) Is Nothing Then
                            ddlservicetype.Items.FindByValue(lblsrvicetypeid).Selected = True
                        Else
                            ddlservicetype.SelectedIndex = 0
                        End If

                        obj.Dispose()
                    Else

                        lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                        Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                        obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim

                        at = CType(e.Item.FindControl("txtat"), TextBox)
                        'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                        at.Attributes.Add("OnKeypress", ONLY_TIME)
                        btnupdate = CType(e.Item.FindControl("btnupdate"), Button)
                        btnupdate.Attributes.Add("OnClick", "return DateBetween('" & lblsd.Text & "','" & lblst.Text & "','" & lbled.Text & "','" & lblet.Text & " ','" & lblsd.Text & "'," & at.ClientID & ");")

                        ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
                        ddlservicetype.DataSource = obj.Getservicetype
                        ddlservicetype.DataBind()
                        lblsrvicetypeid = CType(e.Item.FindControl("lblsrvicetypeid"), Label).Text
                        If Not ddlservicetype.Items.FindByValue(lblsrvicetypeid) Is Nothing Then
                            ddlservicetype.Items.FindByValue(lblsrvicetypeid).Selected = True
                        Else
                            ddlservicetype.SelectedIndex = 0
                        End If
                        obj.Dispose()
                    End If


                Case ListItemType.AlternatingItem

                    If Request.QueryString("rid") = 5 Then

                        lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                        Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                        obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim & " and isamtrequired=0 "

                        at = CType(e.Item.FindControl("txtat"), TextBox)
                        'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                        at.Attributes.Add("OnKeypress", ONLY_TIME)
                        btnupdate = CType(e.Item.FindControl("btnupdate"), Button)
                        btnupdate.Attributes.Add("OnClick", "return DateBetween('" & lblsd.Text & "','" & lblst.Text & "','" & lbled.Text & "','" & lblet.Text & " ','" & lblsd.Text & "'," & at.ClientID & ");")

                        ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
                        ddlservicetype.DataSource = obj.Getservicetype
                        ddlservicetype.DataBind()
                        lblsrvicetypeid = CType(e.Item.FindControl("lblsrvicetypeid"), Label).Text
                        If Not ddlservicetype.Items.FindByValue(lblsrvicetypeid) Is Nothing Then
                            ddlservicetype.Items.FindByValue(lblsrvicetypeid).Selected = True
                        Else
                            ddlservicetype.SelectedIndex = 0
                        End If
                        obj.Dispose()
                    Else

                        lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                        Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                        obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim

                        at = CType(e.Item.FindControl("txtat"), TextBox)
                        'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                        at.Attributes.Add("OnKeypress", ONLY_TIME)
                        btnupdate = CType(e.Item.FindControl("btnupdate"), Button)
                        btnupdate.Attributes.Add("OnClick", "return DateBetween('" & lblsd.Text & "','" & lblst.Text & "','" & lbled.Text & "','" & lblet.Text & " ','" & lblsd.Text & "'," & at.ClientID & ");")

                        ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
                        ddlservicetype.DataSource = obj.Getservicetype
                        ddlservicetype.DataBind()
                        lblsrvicetypeid = CType(e.Item.FindControl("lblsrvicetypeid"), Label).Text
                        If Not ddlservicetype.Items.FindByValue(lblsrvicetypeid) Is Nothing Then
                            ddlservicetype.Items.FindByValue(lblsrvicetypeid).Selected = True
                        Else
                            ddlservicetype.SelectedIndex = 0
                        End If
                        obj.Dispose()
                    End If

            End Select
        End Sub
        Private Sub dgupdatestops_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgupdatestops.UpdateCommand
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunStop
            Dim ddlservicetype As DropDownList

            obj.dailyrunid = Request.QueryString("drid")
            obj.stopid = dgupdatestops.DataKeys(e.Item.ItemIndex)
            obj.arrivaltime = CType(e.Item.FindControl("txtat"), TextBox).Text
            ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
            obj.servicetypeid = ddlservicetype.SelectedValue
            obj.AddedBy = Session("userid")
            If Request.QueryString("flg") = 1 Then
                dVal = obj.Save()
                If dVal >= 0 Then
                    lblmessage.Text = REC_ADDED
                    If Session("dval") Is Nothing Then
                        Session("dval") = dVal
                    Else
                        Session("dval") = Session("dval") & "," & dVal
                    End If
                    Dim str As String = "where stopid in (" & Request.QueryString("stopids") & ")  and stopid not in (select stopid  from t_dailyrunstop where  dailyrunstopid in (" & Session("dval") & "))"
                    FillDgStops(Nothing, str)
                End If
            End If
            'If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Then
            'obj.masterruncitid = CType(e.Item.FindControl("lblmasterruncitid"), Label).Text
            'If obj.Edit() >= 0 Then
            'lblmessage.Text = REC_MODIDIED
            'End If
            'End If
        End Sub

        Private Sub btnsubmitatm_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmitatm.Click
            Server.Transfer("traddatm.aspx?drid=" & Request.QueryString("drid"))
        End Sub

        Private Sub btnsumbitstops_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsumbitstops.Click
            Server.Transfer("traddstop.aspx?drid=" & Request.QueryString("drid") & "&rid=" & Request.QueryString("rid") & "&dcv=" & Request.QueryString("dcv"))
        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
            dVal = -4
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError
    End Class

End Namespace
