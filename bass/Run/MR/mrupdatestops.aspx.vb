Namespace BASS

    Public Class mrupdatestops
        Inherits System.Web.UI.Page
        Private Image_Name As String
        Protected WithEvents dgupdateatm As System.Web.UI.WebControls.DataGrid
        Protected WithEvents btnsubmit As System.Web.UI.WebControls.Button
        Protected WithEvents lblsearch As System.Web.UI.WebControls.Label
        Private Image As String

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
                If Not Page.IsPostBack Then
                    Session("dval") = Nothing
                    btnsubmitatm.Visible = Session("IsAddAtmAllowed")
                    btnsumbitstops.Visible = Session("IsAddStopAllowed")
		
		    btnsubmitatm.Visible = False
                    Master.Page.Title = "Master Run - Update Stops"
                    lbltitle.Text = "You are assinging Stops to Master Run"
                    Dim msid As Integer = Request.QueryString("msid")
                    GetMasterRunInfo(msid)
                    FillDgStops("arrivaltime", False, Nothing)
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call FillDgStops(imgbtn.CommandName, False, Nothing)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call FillDgStops(imgbtn.CommandName, False, Nothing)
        End Sub
        Private Sub GetMasterRunInfo(ByVal msid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            obj.WhereClause = " where masterrunid=" & msid
            itm = obj.GetMasterRun
            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            lblst.Text = itm(0).starttime
            lblet.Text = itm(0).endtime
            lblDayno.Text = itm(0).dayno
            Me.hdnisdcvroute.Value = itm(0).isdcvroute
            If itm(0).runtypeid = 4 Then
                ViewState("FLMRoute") = "Y"
            Else
                ViewState("FLMRoute") = "N"
            End If
            obj.Dispose()
        End Sub
        Private Overloads Sub FillDgStops(ByVal ComandName As String, ByVal UpdateFlag As Boolean, ByVal MRStopIds As String)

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

                If UpdateFlag = True Then
                    Obj.WhereClause = "where stopid in (" & Request.QueryString("stopids") & ")  and (stopid not in (select stopid  from V_masterRunStop where  masterrunid='" & Request.QueryString("msid") & "' and masterruncitid in(" & MRStopIds & ") and  updated=1 ))"
                Else
                    Obj.WhereClause = "where stopid in (" & Request.QueryString("stopids") & ")"
                End If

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
                If Me.Hdnrouteno.Value = 1 Then
                    Obj.WhereClause = "where masterrunid='" & Request.QueryString("msid") & "' and updated=1 and stoptypeid = 11 "
                Else
                    Obj.WhereClause = "where masterrunid='" & Request.QueryString("msid") & "' and updated=1"
                End If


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
            Dim ddlservicetype As DropDownList
            Dim objservice As New BrinksArya.BusinessLogicLayer.servicetype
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

                    lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    If Me.hdnisdcvroute.Value = 1 Then
                        obj.WhereClause = "where servicetypeid = 229"
                    Else
                        obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim
                    End If



                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnupdate"), Button)
                    btnupdate.Attributes.Add("OnClick", "return checklist('" & lblst.Text & "','" & lblet.Text.Trim & "'," & at.ClientID & ");")

                    ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
                    ddlservicetype.DataSource = obj.Getservicetype
                    ddlservicetype.DataBind()


                    lblsrvicetypeid = CType(e.Item.FindControl("lblsrvicetypeid"), Label).Text
                    If Me.hdnisdcvroute.Value = 1 Then
                        ddlservicetype.Items.FindByValue(229).Selected = True
                    Else
                        ddlservicetype.Items.FindByValue(lblsrvicetypeid).Selected = True
                    End If


                    obj.Dispose()


                Case ListItemType.AlternatingItem
                    lblgrpid = CType(e.Item.FindControl("lblgrpid"), Label)
                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    If Me.hdnisdcvroute.Value = 1 Then
                        obj.WhereClause = "where servicetypeid = 229"
                    Else
                        obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim
                    End If

                    'obj.WhereClause = "where servicegroupid=" & lblgrpid.Text.Trim

                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnupdate"), Button)
                    btnupdate.Attributes.Add("OnClick", "return checklist('" & lblst.Text & "','" & lblet.Text.Trim & "'," & at.ClientID & ");")
                    ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)


                    ddlservicetype.DataSource = obj.Getservicetype
                    ddlservicetype.DataBind()

                    lblsrvicetypeid = CType(e.Item.FindControl("lblsrvicetypeid"), Label).Text
                    If Me.hdnisdcvroute.Value = 1 Then
                        ddlservicetype.Items.FindByValue(229).Selected = True
                    Else
                        ddlservicetype.Items.FindByValue(lblsrvicetypeid).Selected = True
                    End If

                    obj.Dispose()
            End Select
        End Sub
        Private Sub dgupdatestops_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgupdatestops.UpdateCommand
            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunStop
            Dim ddlservicetype As DropDownList
            Dim RetVal As Integer
            obj.masterrunid = Request.QueryString("msid")
            obj.stopid = dgupdatestops.DataKeys(e.Item.ItemIndex)
            obj.arrivaltime = CType(e.Item.FindControl("txtat"), TextBox).Text
            ddlservicetype = CType(e.Item.FindControl("ddlservicetype"), DropDownList)
            obj.srvicetypeid = ddlservicetype.SelectedValue
            obj.AddedBy = Session("userid")
            Dim stoptypeid As Integer = 0
            stoptypeid = CType(e.Item.FindControl("lblstoptypeid"), Label).Text

            If ViewState("FLMRoute") = "N" Then
                Dim masterunatmid As Integer

                Dim dataroute As New DataSet()
                Hdnrouteno.Value = ""

                masterunatmid = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select masterrunatmid from v_GetMasterRunStop where runtypeid<>4 and branchid=" + lblbranchid.Text + " and atmid=" + obj.stopid.ToString() + " and dayno=" + lblDayno.Text + " and activityid not in (7,8,9) and runtypeid in (select runtypeid from t_masterrun where masterrunid = " & Request.QueryString("msid") & " )  ")
                dataroute = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select distinct t_route.routeno from v_GetMasterRunStop inner join t_route on v_GetMasterRunStop.routeid=t_route.routeid where runtypeid<>4 and branchid=" + lblbranchid.Text + " and atmid=" + obj.stopid.ToString() + " and dayno=" + lblDayno.Text + " and activityid not in (7,8,9) ")

                If dataroute.Tables(0).Rows.Count > 0 Then
                    Dim i As Integer = 0
                    Dim sb As New StringBuilder()
                    While dataroute.Tables(0).Rows.Count > i
                        sb.Append(dataroute.Tables(0).Rows(i)("routeno").ToString())
                        sb.Append(",")
                        i += 1

                    End While
                    sb.Remove(sb.Length - 1, 1)
                    Hdnrouteno.Value = sb.ToString()


                End If


                If masterunatmid > 0 And (stoptypeid <> 5 And stoptypeid <> 6) Then
                    lblmessage.Text = "<b><i><font color=red size=2>Stop already exists in master route " + Hdnrouteno.Value + " for the same day.</font></i></b>"
                    Return
                End If
            End If







            If Request.QueryString("flg") = 1 Then
                RetVal = obj.Save()
                If RetVal >= 0 Then
                    lblmessage.Text = REC_ADDED
                    If Session("dval") Is Nothing Then
                        Session("dval") = RetVal
                    Else
                        Session("dval") = Session("dval") & "," & RetVal
                    End If

                    FillDgStops(Nothing, True, Session("dval"))
                End If
            End If
            If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Then
                obj.masterruncitid = CType(e.Item.FindControl("lblmasterruncitid"), Label).Text
                If obj.Edit() >= 0 Then
                    lblmessage.Text = REC_MODIDIED
                End If
            End If
        End Sub

        Private Sub btnsubmitatm_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmitatm.Click
            Server.Transfer("mraddatm.aspx?mid=" & Request.QueryString("msid"))
        End Sub

        Private Sub btnsumbitstops_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsumbitstops.Click
            Server.Transfer("mraddstop.aspx?msid=" & Request.QueryString("msid"))
        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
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
