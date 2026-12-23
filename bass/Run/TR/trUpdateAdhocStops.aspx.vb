Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class trupdateadhocstops
        Inherits System.Web.UI.Page
        Private Image_Name As String
        Protected WithEvents dgupdateatm As System.Web.UI.WebControls.DataGrid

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
                lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" +
                  "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" +
                  "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" +
                  "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" +
                  "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings("version") + "</font>&nbsp;" +
                  "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings("servername1") + " Server</font>"
                lblusername.Text = " " + Convert.ToString(Session("UserName"))
                imglogo.ImageUrl = "~/Images/logo.gif"

                athelp.HRef = "#"
                athelp.HRef = "#"
                atso.HRef = "~/Logout.aspx"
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

                    'Master.Page.Title = "Master Run - Update Stops"

                    lbltitle.Text = "You are assinging Adhoc Stops to Daily Run"
                    Dim drid As String = Request.QueryString("drid")
                    GetMasterRunInfo(drid)
                    FillDgStops("arrivaltime")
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
            Call FillDgStops(imgbtn.CommandName)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call FillDgStops(imgbtn.CommandName)
        End Sub
        Private Sub GetMasterRunInfo(ByVal drid As String)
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
        End Sub
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Private Overloads Sub FillDgStops(ByVal ComandName As String)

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

                dgupdatestops.DataSource = Obj.GetAdhocRequestedStops(Session("AdhocStop"))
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

        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Dim objstop As New BrinksArya.BusinessLogicLayer.Stops
            Try



                Dim hdnstopid As HiddenField
                Dim txtSrNumber As TextBox
                Dim ddladhocactivity As DropDownList
                Dim lblsubstoptype As Label
                Dim lblsrno As Label
                Dim Flag As Boolean = True


                Dim Table1 As DataTable
                Table1 = New DataTable("TableName")

                Dim column1 As DataColumn = New DataColumn("stopid")
                column1.DataType = System.Type.GetType("System.String")

                Dim column2 As DataColumn = New DataColumn("activity")
                column2.DataType = System.Type.GetType("System.String")

                Dim column3 As DataColumn = New DataColumn("srnumber")
                column2.DataType = System.Type.GetType("System.String")

                Table1.Columns.Add(column1)
                Table1.Columns.Add(column2)
                Table1.Columns.Add(column3)

                Dim MessageText_First As String = "<b><i><font color=red size=2>Please select Service Type in row "
                Dim MessageText_Last As String = " .</i></b>"
                Dim strQuery As New StringBuilder
                Dim strQuery1 As New StringBuilder


                Dim Row1 As DataRow
                For Each itm As DataGridItem In dgupdatestops.Items
                    hdnstopid = CType(itm.FindControl("hdnStopid"), HiddenField)
                    txtSrNumber = CType(itm.FindControl("txtSrNumber"), TextBox)
                    ddladhocactivity = CType(itm.FindControl("ddladhocactivity"), DropDownList)
                    lblsubstoptype = CType(itm.FindControl("lblsubstoptype"), Label)
                    lblsrno = CType(itm.FindControl("lblsrno"), Label)

                    If ddladhocactivity.SelectedItem.Value = "-1" Then

                        itm.BackColor = Color.Aqua
                        If strQuery.Length = 0 Then strQuery.Append("<b><i><font color=red size=2>Please select Service Type in row " & lblsrno.Text) Else strQuery.Append("," & lblsrno.Text)

                        Flag = False

                    End If

                    If lblsubstoptype.Text = "Home Banking" Then

                        If txtSrNumber.Text = "" Then

                            itm.BackColor = Color.Aqua
                            If strQuery1.Length = 0 Then strQuery1.Append("<b><i><font color=red size=2>Please enter SR. Number in row " & lblsrno.Text) Else strQuery1.Append("," & lblsrno.Text)
                            Flag = False
                        End If
                    End If

                Next

                If Flag = True Then
                    For Each itm As DataGridItem In dgupdatestops.Items
                        hdnstopid = CType(itm.FindControl("hdnStopid"), HiddenField)
                        txtSrNumber = CType(itm.FindControl("txtSrNumber"), TextBox)
                        ddladhocactivity = CType(itm.FindControl("ddladhocactivity"), DropDownList)
                        lblsubstoptype = CType(itm.FindControl("lblsubstoptype"), Label)
                        lblsrno = CType(itm.FindControl("lblsrno"), Label)

                        Row1 = Table1.NewRow()

                        Row1.Item("stopid") = hdnstopid.Value
                        Row1.Item("activity") = ddladhocactivity.SelectedItem.Text
                        Row1.Item("srnumber") = txtSrNumber.Text


                        Table1.Rows.Add(Row1)

                    Next

                    Dim retval As Integer
                    objstop.dailyrunid = Request.QueryString("drid")
                    objstop.AddedBy = Session("userid")
                    retval = objstop.InsertAdhocStopInRoute(Table1)
                    If retval = 0 Then
                        lblmessage.Text = "<b><i><font color=black size=2>Record Save Successfully</i></b>"
                    Else
                        lblmessage.Text = "<b><i><font color=red size=2>Contact to admin</i></b>"
                    End If
                Else
                    If strQuery.Length = 0 Then
                        strQuery.Append("")
                    Else
                        strQuery.Append(" .</i></b>")
                        Me.lblmessage.Text = strQuery.ToString()
                    End If

                    If strQuery1.Length = 0 Then
                        strQuery1.Append("")
                    Else
                        strQuery1.Append(" .</i></b>")
                        Me.lblmessage2.Text = strQuery1.ToString()
                    End If

                End If


            Catch ex As Exception
                Call TrapError(ex)
            End Try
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
