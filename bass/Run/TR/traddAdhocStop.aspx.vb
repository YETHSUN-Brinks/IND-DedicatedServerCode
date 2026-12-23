Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class traddadhocstop
        Inherits System.Web.UI.Page
        Private Image_Name As String
        Private Image As String
        Public CheckedItems As ArrayList
        Protected dgItem As DataGridItem
        Private ChkBxIndex As String
        Protected WithEvents CheckBox As System.Web.UI.WebControls.CheckBox
        Public Results() As String
        Public atmids As String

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
                    Dim BassMst As MPBASSMain = Me.Master
                    'Master.Page.Title = "Assinging Adhoc Stops to Temp/daily Run"
                    lbltitle.Text = "You are assinging Adhoc Stops to Temp/daily Run"
                    Dim drid As String = Request.QueryString("drid")
                    'btnsubmit.Attributes.Add("OnClick", " return CheckB('cbatm','Please select atleast one Stop');")
                    GetMasterRunInfo(drid)


                    bindbilltocustomername(lblbranchid.Text.Trim)

                    BindSubStopType()
                    BindStop()
                    BindDailyRunAdhocStop()
                    If Me.hdniscompleted.Value = "False" Then
                        Me.aBanner.HRef = "../dr/drlist.aspx"
                    ElseIf Me.hdniscompleted.Value = "True" Then
                        Me.aBanner.HRef = "../rs/rslist.aspx"
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindDailyRunAdhocStop()
            Dim ds As New DataSet()
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", Request.QueryString("drid"))
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspGetRouteAdhocStops_Adhoc", sqlParams)
            sqlParams = Nothing
            Me.dgdrstop.DataSource = ds
            Me.dgdrstop.DataBind()

        End Sub
        Private Sub Save()

            If hdnAddEditFlag.Value = "Add" Then

                Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
                Using con As SqlConnection = New SqlConnection(constring)
                    Using cmd As SqlCommand = New SqlCommand("uspInsertAdhocStopsInRoute_Adhoc", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@dailyrunid", Request.QueryString("drid"))
                        cmd.Parameters.AddWithValue("@atmofficer1empid", Me.hdnatmofficer1empid.Value)
                        cmd.Parameters.AddWithValue("@atmofficer2empid", Me.hdnatmofficer2empid.Value)
                        cmd.Parameters.AddWithValue("@stopid", Me.ddlstopid.SelectedItem.Value)
                        cmd.Parameters.AddWithValue("@adhoc_activity", Me.ddlservicetype.SelectedItem.Text)
                        cmd.Parameters.AddWithValue("@commodityid", Me.ddlcommodity.SelectedItem.Value)
                        cmd.Parameters.AddWithValue("@adhoc_customername", Me.txtcustomername.Text)
                        cmd.Parameters.AddWithValue("@pickupaddress", Me.txtpickupaddress.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@depositaddress", Me.txtdepositaddress.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@amount", Me.txtamount.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@srnumber", Me.txtsrnumber.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@crnnumber", Me.txtcrnno.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@accountnumber", Me.txtaccountno.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@addedby", Session("userid"))
                        cmd.Parameters.AddWithValue("@iscompleted", IIf(Me.hdniscompleted.Value = "False", 0, 1))
                        cmd.Parameters.AddWithValue("@citylimit", IIf(Me.ddlcitylimit.SelectedItem.Value = -1, "", Me.ddlcitylimit.SelectedItem.Text))
                        cmd.Parameters.Add("@retStatus", SqlDbType.VarChar, 10)
                        cmd.Parameters("@retStatus").Direction = ParameterDirection.Output
                        cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 500)
                        cmd.Parameters("@retMessage").Direction = ParameterDirection.Output
                        con.Open()
                        cmd.ExecuteNonQuery()
                        con.Close()

                        Me.lblValidationMessage.Text = cmd.Parameters("@retMessage").Value

                        'If cmd.Parameters("@retStatus").Value = "Success" Then
                        'Me.btnaddnew.Enabled = True
                        'Me.btnsubmit.Enabled = False
                        'End If

                    End Using
                End Using
            ElseIf Me.hdnAddEditFlag.Value = "Update" Then
                Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
                Using con As SqlConnection = New SqlConnection(constring)
                    Using cmd As SqlCommand = New SqlCommand("uspUpdateAdhocStopsInRoute_ADHOC", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@dailyrunstopid", hdndailyrunstopid.Value)
                        cmd.Parameters.AddWithValue("@dailyrunid", Request.QueryString("drid"))
                        cmd.Parameters.AddWithValue("@atmofficer1empid", Me.hdnatmofficer1empid.Value)
                        cmd.Parameters.AddWithValue("@atmofficer2empid", Me.hdnatmofficer2empid.Value)
                        cmd.Parameters.AddWithValue("@stopid", Me.ddlstopid.SelectedItem.Value)
                        cmd.Parameters.AddWithValue("@adhoc_activity", Me.ddlservicetype.SelectedItem.Text)
                        cmd.Parameters.AddWithValue("@commodityid", Me.ddlcommodity.SelectedItem.Value)
                        cmd.Parameters.AddWithValue("@adhoc_customername", Me.txtcustomername.Text)
                        cmd.Parameters.AddWithValue("@pickupaddress", Me.txtpickupaddress.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@depositaddress", Me.txtdepositaddress.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@amount", Me.txtamount.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@srnumber", Me.txtsrnumber.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@crnnumber", Me.txtcrnno.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@accountnumber", Me.txtaccountno.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                        cmd.Parameters.AddWithValue("@addedby", Session("userid"))
                        cmd.Parameters.AddWithValue("@iscompleted", IIf(Me.hdniscompleted.Value = "False", 0, 1))
                        cmd.Parameters.AddWithValue("@citylimit", IIf(Me.ddlcitylimit.SelectedItem.Value = -1, "", Me.ddlcitylimit.SelectedItem.Text))
                        cmd.Parameters.Add("@retStatus", SqlDbType.VarChar, 10)
                        cmd.Parameters("@retStatus").Direction = ParameterDirection.Output
                        cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 500)
                        cmd.Parameters("@retMessage").Direction = ParameterDirection.Output
                        con.Open()
                        cmd.ExecuteNonQuery()
                        con.Close()


                        Me.lblValidationMessage.Text = cmd.Parameters("@retMessage").Value

                        'If cmd.Parameters("@retStatus").Value = "Success" Then
                        '    Me.btnaddnew.Enabled = True
                        '    Me.btnsubmit.Enabled = False

                        'End If

                    End Using
                End Using

            End If


        End Sub
        Sub GetMasterRunInfo(ByVal drid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            obj.WhereClause = " where dailyrunid='" & drid & "'"
            itm = obj.GetDailyRun(False)
            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            Me.lblrundate.Text = objcommon.getBritishFormatDate(itm(0).rundate)
            Me.lblatmo1.Text = itm(0).fname
            lblrouteid.Text = itm(0).routeid
            Me.hdnatmofficer1empid.Value = itm(0).atmofficer1empid
            Me.hdnatmofficer2empid.Value = itm(0).atmofficer2empid
            Me.hdniscompleted.Value = itm(0).iscompleted
            obj.Dispose()
        End Sub


        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        '    Dim imgbtn As ImageButton = CType(sender, ImageButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindAtmForMasterStop(imgbtn.CommandName)
        'End Sub
        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
        '    Dim imgbtn As LinkButton = CType(sender, LinkButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindAtmForMasterStop(imgbtn.CommandName)
        'End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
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
        Private Overloads Sub BindStop()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Stops

            Dim str As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common



            If str.Length = 0 Then str.Append(" WHERE billtocustomerid = " & Objcommon.StringHandler(Me.ddlbillingcustomer.SelectedItem.Value)) Else str.Append(" and billtocustomerid = " & Objcommon.StringHandler(Me.ddlbillingcustomer.SelectedItem.Value))


            If Convert.ToInt32(Me.ddlsubstoptype.SelectedItem.Value) > 0 Then
                If str.Length = 0 Then str.Append(" WHERE substoptypeid = " & Objcommon.StringHandler(Me.ddlsubstoptype.SelectedItem.Value)) Else str.Append(" and substoptypeid = " & Objcommon.StringHandler(Me.ddlsubstoptype.SelectedItem.Value))
            Else
                If str.Length = 0 Then str.Append(" WHERE substoptypeid in (2,3) ") Else str.Append(" and substoptypeid in (2,3) ")
            End If

            If str.Length = 0 Then
                str.Append("where branchid='" & lblbranchid.Text.Trim & "'")
            Else
                str.Append(" and  branchid='" & lblbranchid.Text.Trim & "'")
            End If

            If str.Length = 0 Then
                str.Append("where  statusid=46 ")
            Else
                str.Append(" and statusid=46 ")
            End If

            Obj.WhereClause = str.ToString()
            Dim GetArray As ArrayList = Obj.GetStops(True)
            Me.ddlstopid.DataSource = GetArray
            Me.ddlstopid.DataBind()

            Obj.Dispose()

        End Sub 'BindAtmForMasterRun





        Sub BindSubStopType()
            Dim ObjStopType As New BASS.BrinksArya.BusinessLogicLayer.StopType
            Me.ddlsubstoptype.DataSource = ObjStopType.GetSubStopType(2)
            Me.ddlsubstoptype.DataBind()
            Me.ddlsubstoptype.Items.Insert(0, New ListItem("ALL", -1))
            ObjStopType.Dispose()
        End Sub
        Sub bindbilltocustomername(ByVal branchid As Integer)
            Dim Objbilltocustomer As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objbilltocustomer.branchid = branchid
            Me.ddlbillingcustomer.DataSource = Objbilltocustomer.GetBillToCustomerForBranch()
            Me.ddlbillingcustomer.DataBind()
            Me.ddlbillingcustomer.Items.Insert(0, New ListItem("--Select--", -1))
            Objbilltocustomer.Dispose()
        End Sub

        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Save()
            ClearForm()
            Validation()
            BindDailyRunAdhocStop()
        End Sub

        Private Sub ddlbillingcustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlbillingcustomer.SelectedIndexChanged
            Call BindStop()
            Call Validation()
            'If Me.hdnsubstoptype.Value = "Remitance" Then
            '    Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
            '    Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
            '    Me.txtcustomername.Enabled = False

            '    Me.spanAccountNoStar.Visible = False
            '    Me.spanCRNNoStar.Visible = False
            '    Me.spanSrNumberStar.Visible = False

            '    Me.rfvCRNNumber.Enabled = False
            '    Me.rfvSrNumber.Enabled = False
            '    Me.rfvAccountNo.Enabled = False

            '    If Me.ddlbillingcustomer.SelectedItem.Value <> -1 Then
            '        Me.txtcustomername.Enabled = False
            '        Me.txtcustomername.Text = Me.ddlbillingcustomer.SelectedItem.Text
            '    Else
            '        Me.txtcustomername.Text = ""
            '    End If

            'ElseIf Me.hdnsubstoptype.Value = "Home Banking" Then
            '    Me.spanAccountNoStar.Visible = True
            '    Me.spanCRNNoStar.Visible = True
            '    Me.spanSrNumberStar.Visible = True

            '    Me.rfvCRNNumber.Enabled = True
            '    Me.rfvSrNumber.Enabled = True
            '    Me.rfvAccountNo.Enabled = True

            '    If Me.txtcustomername.Enabled = False Then
            '        Me.txtcustomername.Enabled = True
            '        Me.txtcustomername.Text = ""

            '    End If



            '    If Me.ddlservicetype.SelectedItem.Text = "Pickup" Then
            '        Me.spanPickupAddres.InnerText = "Pickup Address (Customer)"
            '        Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
            '    ElseIf Me.ddlservicetype.SelectedItem.Text = "Delivery" Then
            '        Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
            '        Me.spanDepositAddress.InnerText = "Delivery Address (Customer)"
            '    Else
            '        Me.spanPickupAddres.InnerText = "Pickup Address "
            '        Me.spanDepositAddress.InnerText = "Deposit Address "

            '    End If
            'Else
            '    Me.spanPickupAddres.InnerText = "Pickup Address "
            '    Me.spanDepositAddress.InnerText = "Deposit Address "
            '    Me.spanAccountNoStar.Visible = True
            '    Me.spanCRNNoStar.Visible = True
            '    Me.spanSrNumberStar.Visible = True

            '    Me.rfvCRNNumber.Enabled = True
            '    Me.rfvSrNumber.Enabled = True
            '    Me.rfvAccountNo.Enabled = True

            '    If Me.txtcustomername.Enabled = False Then
            '        Me.txtcustomername.Enabled = True
            '        Me.txtcustomername.Text = ""
            '    End If
            'End If
        End Sub

        Sub Validation()
            If Me.hdnsubstoptype.Value = "Remitance" Then
                Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
                Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
                Me.txtcustomername.Enabled = False

                Me.spanAccountNoStar.Visible = False
                Me.spanCRNNoStar.Visible = False
                Me.spanSrNumberStar.Visible = False

                Me.rfvCRNNumber.Enabled = False
                Me.rfvSrNumber.Enabled = False
                Me.rfvAccountNo.Enabled = False

                If Me.ddlbillingcustomer.SelectedItem.Value <> -1 Then
                    Me.txtcustomername.Enabled = False
                    Me.txtcustomername.Text = Me.ddlbillingcustomer.SelectedItem.Text
                Else
                    Me.txtcustomername.Text = ""
                End If

            ElseIf Me.hdnsubstoptype.Value = "Home Banking" Then
                Me.spanAccountNoStar.Visible = True
                Me.spanCRNNoStar.Visible = True
                Me.spanSrNumberStar.Visible = True

                Me.rfvCRNNumber.Enabled = True
                Me.rfvSrNumber.Enabled = True
                Me.rfvAccountNo.Enabled = True

                If Me.txtcustomername.Enabled = False Then
                    Me.txtcustomername.Enabled = True
                    Me.txtcustomername.Text = ""

                End If



                If Me.ddlservicetype.SelectedItem.Text = "Pickup" Then
                    Me.spanPickupAddres.InnerText = "Pickup Address (Customer)"
                    Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
                ElseIf Me.ddlservicetype.SelectedItem.Text = "Delivery" Then
                    Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
                    Me.spanDepositAddress.InnerText = "Delivery Address (Customer)"
                Else
                    Me.spanPickupAddres.InnerText = "Pickup Address "
                    Me.spanDepositAddress.InnerText = "Deposit Address "

                End If
            Else
                Me.spanPickupAddres.InnerText = "Pickup Address "
                Me.spanDepositAddress.InnerText = "Deposit Address "
                Me.spanAccountNoStar.Visible = True
                Me.spanCRNNoStar.Visible = True
                Me.spanSrNumberStar.Visible = True

                Me.rfvCRNNumber.Enabled = True
                Me.rfvSrNumber.Enabled = True
                Me.rfvAccountNo.Enabled = True

                If Me.txtcustomername.Enabled = False Then
                    Me.txtcustomername.Enabled = True
                    Me.txtcustomername.Text = ""
                End If
            End If
        End Sub

        Private Sub ddlsubstoptype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlsubstoptype.SelectedIndexChanged
            Call BindStop()
        End Sub

        Private Sub dgdrstop_ItemCommand(source As Object, e As DataGridCommandEventArgs) Handles dgdrstop.ItemCommand
            Dim stopid As String
            Dim comodityid As String
            Dim billtocustomerid As String
            Dim substoptypeid As String
            Dim adhoc_activityType As String
            Dim substoptype As String
            Dim customername As String
            Dim pickupaddress As String
            Dim depositaddress As String
            Dim srno As String
            Dim crnno As String
            Dim amount As String
            Dim accountno As String
            Dim citylimit As String

            'Me.dgdrstop.Items.Item(e.Item.ItemIndex).BackColor = Color.Red

            'Me.dgdrstop.AlternatingItemStyle.BackColor = Color.White
            'Me.dgdrstop.ItemStyle.BackColor = Color.Black

            Dim dailyrunstopid As String = dgdrstop.DataKeys(e.Item.ItemIndex)
            If e.CommandName = "select" Then
                stopid = CType(e.Item.FindControl("hdnstopid"), HiddenField).Value.Trim()
                comodityid = CType(e.Item.FindControl("hdncomodityid"), HiddenField).Value.Trim()
                billtocustomerid = CType(e.Item.FindControl("hdnbilltocustomerid"), HiddenField).Value.Trim()
                substoptype = CType(e.Item.FindControl("hdnsubstoptype_grid"), HiddenField).Value.Trim()
                substoptypeid = CType(e.Item.FindControl("hdnsubstoptypeid"), HiddenField).Value.Trim()
                adhoc_activityType = CType(e.Item.FindControl("hdnadhocactivitytype"), HiddenField).Value.Trim()
                customername = CType(e.Item.FindControl("hdnadhoc_customername"), HiddenField).Value.Trim()
                pickupaddress = CType(e.Item.FindControl("hdnpickupaddress"), HiddenField).Value.Trim()
                depositaddress = CType(e.Item.FindControl("hdndepositaddress"), HiddenField).Value.Trim()
                amount = CType(e.Item.FindControl("hdnamount"), HiddenField).Value.Trim()
                srno = CType(e.Item.FindControl("hdnsrno"), HiddenField).Value.Trim()
                crnno = CType(e.Item.FindControl("hdncrnno"), HiddenField).Value.Trim()
                accountno = CType(e.Item.FindControl("hdnaccno"), HiddenField).Value.Trim()
                citylimit = CType(e.Item.FindControl("hdncitylimit"), HiddenField).Value.Trim()

                Me.ddlbillingcustomer.ClearSelection()
                Me.ddlbillingcustomer.Items.FindByValue(billtocustomerid).Selected = True
                Me.ddlcommodity.ClearSelection()
                Me.ddlcommodity.Items.FindByValue(comodityid).Selected = True
                Me.ddlsubstoptype.ClearSelection()
                Me.ddlsubstoptype.Items.FindByValue(substoptypeid).Selected = True

                If substoptypeid = 2 Then
                    Me.ddlcitylimit.ClearSelection()
                    Me.ddlcitylimit.Items.FindByText(citylimit).Selected = True
                    Me.spanCitylimitStar.Visible = True
                    Me.rangeCityLimit.Enabled = True
                Else
                    Me.spanCitylimitStar.Visible = False
                    Me.rangeCityLimit.Enabled = False
                End If

                BindStop()

                Me.ddlstopid.Items.FindByValue(stopid).Selected = True
                Me.ddlservicetype.ClearSelection()
                Me.ddlservicetype.Items.FindByText(adhoc_activityType).Selected = True

                Me.txtcustomername.Text = customername
                Me.txtpickupaddress.Text = pickupaddress
                Me.txtdepositaddress.Text = depositaddress
                Me.txtamount.Text = amount
                Me.txtsrnumber.Text = srno
                Me.txtcrnno.Text = crnno
                Me.txtaccountno.Text = accountno
                Me.btnsubmit.Text = "Update"
                Me.hdnAddEditFlag.Value = "Update"
                'Me.btnaddnew.Enabled = True
                'e.Item.BackColor = Color.Gray
                Me.hdndailyrunstopid.Value = dailyrunstopid
                Me.hdnsubstoptype.Value = substoptype
                Call Validation()

            End If
        End Sub

        Private Sub ClearForm()
            Me.ddlbillingcustomer.ClearSelection()
            Me.ddlcommodity.ClearSelection()
            Me.ddlservicetype.ClearSelection()
            Me.ddlstopid.ClearSelection()
            Me.ddlsubstoptype.ClearSelection()
            Me.txtcustomername.Text = ""
            Me.txtpickupaddress.Text = ""
            Me.txtdepositaddress.Text = ""
            Me.txtaccountno.Text = ""
            Me.txtsrnumber.Text = ""
            Me.txtcrnno.Text = ""
            Me.txtamount.Text = ""
            Me.btnsubmit.Text = "Submit"
            'Me.btnaddnew.Enabled = False
            Me.hdnAddEditFlag.Value = "Add"
            Me.dgdrstop.BackColor = Color.White
            'BindStop()
        End Sub

        'Private Sub btnaddnew_Click(sender As Object, e As EventArgs) Handles btnaddnew.Click
        '    Me.ddlbillingcustomer.ClearSelection()
        '    Me.ddlcommodity.ClearSelection()
        '    Me.ddlservicetype.ClearSelection()
        '    Me.ddlstopid.ClearSelection()
        '    Me.ddlsubstoptype.ClearSelection()
        '    Me.txtcustomername.Text = ""
        '    Me.txtpickupaddress.Text = ""
        '    Me.txtdepositaddress.Text = ""
        '    Me.txtaccountno.Text = ""
        '    Me.txtsrnumber.Text = ""
        '    Me.txtcrnno.Text = ""
        '    Me.txtamount.Text = ""
        '    Me.btnsubmit.Text = "Submit"
        '    Me.btnaddnew.Enabled = False
        '    Me.hdnAddEditFlag.Value = "Add"
        '    Me.dgdrstop.BackColor = Color.White
        '    Me.lblValidationMessage.Text = ""
        '    BindStop()
        'End Sub

        Private Sub ddlstopid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlstopid.SelectedIndexChanged
            Dim Obj As New BrinksArya.BusinessLogicLayer.Stops

            Dim str As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Obj.WhereClause = " where stopid = " & Me.ddlstopid.SelectedItem.Value
            Dim GetArray As ArrayList = Obj.GetStops(True)
            Me.hdnsubstoptype.Value = GetArray(1).substoptype

            If GetArray(1).substoptype = "Remitance" Then
                Me.ddlservicetype.ClearSelection()
                Me.ddlservicetype.Enabled = False
                Me.ddlservicetype.Items.FindByText("Pickup").Selected = True
                Me.rangeCityLimit.Enabled = True
                Me.spanCitylimitStar.Visible = True
            Else
                Me.ddlservicetype.ClearSelection()
                Me.ddlservicetype.Enabled = True
                Me.rangeCityLimit.Enabled = False
                Me.spanCitylimitStar.Visible = False
            End If

            Call Validation()
            'If GetArray(1).substoptype = "Remitance" Then
            '    Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
            '    Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
            '    Me.txtcustomername.Enabled = False

            '    Me.spanAccountNoStar.Visible = False
            '    Me.spanCRNNoStar.Visible = False
            '    Me.spanSrNumberStar.Visible = False

            '    Me.rfvCRNNumber.Enabled = False
            '    Me.rfvSrNumber.Enabled = False
            '    Me.rfvAccountNo.Enabled = False

            '    If Me.ddlbillingcustomer.SelectedItem.Value <> -1 Then
            '        Me.txtcustomername.Enabled = False
            '        Me.txtcustomername.Text = Me.ddlbillingcustomer.SelectedItem.Text
            '    Else
            '        Me.txtcustomername.Text = ""
            '    End If

            'ElseIf GetArray(1).substoptype = "Home Banking" Then
            '    Me.spanAccountNoStar.Visible = True
            '    Me.spanCRNNoStar.Visible = True
            '    Me.spanSrNumberStar.Visible = True

            '    Me.rfvCRNNumber.Enabled = True
            '    Me.rfvSrNumber.Enabled = True
            '    Me.rfvAccountNo.Enabled = True

            '    If Me.txtcustomername.Enabled = False Then
            '        Me.txtcustomername.Enabled = True
            '        Me.txtcustomername.Text = ""
            '    End If



            '    If Me.ddlservicetype.SelectedItem.Text = "Pickup" Then
            '        Me.spanPickupAddres.InnerText = "Pickup Address (Customer)"
            '        Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
            '    ElseIf Me.ddlservicetype.SelectedItem.Text = "Delivery" Then
            '        Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
            '        Me.spanDepositAddress.InnerText = "Delivery Address (Customer)"
            '    Else
            '        Me.spanPickupAddres.InnerText = "Pickup Address "
            '        Me.spanDepositAddress.InnerText = "Deposit Address "

            '    End If
            'Else
            '    Me.spanPickupAddres.InnerText = "Pickup Address "
            '    Me.spanDepositAddress.InnerText = "Deposit Address "
            '    Me.spanAccountNoStar.Visible = True
            '    Me.spanCRNNoStar.Visible = True
            '    Me.spanSrNumberStar.Visible = True

            '    Me.rfvCRNNumber.Enabled = True
            '    Me.rfvSrNumber.Enabled = True
            '    Me.rfvAccountNo.Enabled = True

            '    If Me.txtcustomername.Enabled = False Then
            '        Me.txtcustomername.Enabled = True
            '        Me.txtcustomername.Text = ""
            '    End If
            'End If
        End Sub

        Private Sub ddlservicetype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlservicetype.SelectedIndexChanged
            Call Validation()
            'If Me.hdnsubstoptype.Value = "Remitance" Then
            '    Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
            '    Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
            '    Me.txtcustomername.Enabled = False

            '    Me.spanAccountNoStar.Visible = False
            '    Me.spanCRNNoStar.Visible = False
            '    Me.spanSrNumberStar.Visible = False

            '    Me.rfvCRNNumber.Enabled = False
            '    Me.rfvSrNumber.Enabled = False
            '    Me.rfvAccountNo.Enabled = False

            '    If Me.ddlbillingcustomer.SelectedItem.Value <> -1 Then
            '        Me.txtcustomername.Enabled = False
            '        Me.txtcustomername.Text = Me.ddlbillingcustomer.SelectedItem.Text
            '    Else
            '        Me.txtcustomername.Text = ""
            '    End If

            'ElseIf Me.hdnsubstoptype.Value = "Home Banking" Then
            '    Me.spanAccountNoStar.Visible = True
            '    Me.spanCRNNoStar.Visible = True
            '    Me.spanSrNumberStar.Visible = True

            '    Me.rfvCRNNumber.Enabled = True
            '    Me.rfvSrNumber.Enabled = True
            '    Me.rfvAccountNo.Enabled = True

            '    If Me.txtcustomername.Enabled = False Then
            '        Me.txtcustomername.Enabled = True
            '        Me.txtcustomername.Text = ""
            '    End If



            '    If Me.ddlservicetype.SelectedItem.Text = "Pickup" Then
            '        Me.spanPickupAddres.InnerText = "Pickup Address (Customer)"
            '        Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
            '    ElseIf Me.ddlservicetype.SelectedItem.Text = "Delivery" Then
            '        Me.spanPickupAddres.InnerText = "Pickup Address (Bank)"
            '        Me.spanDepositAddress.InnerText = "Delivery Address (Customer)"
            '    Else
            '        Me.spanPickupAddres.InnerText = "Pickup Address "
            '        Me.spanDepositAddress.InnerText = "Deposit Address "

            '    End If
            'Else
            '    Me.spanPickupAddres.InnerText = "Pickup Address "
            '    Me.spanDepositAddress.InnerText = "Deposit Address "
            '    Me.spanAccountNoStar.Visible = True
            '    Me.spanCRNNoStar.Visible = True
            '    Me.spanSrNumberStar.Visible = True

            '    Me.rfvCRNNumber.Enabled = True
            '    Me.rfvSrNumber.Enabled = True
            '    Me.rfvAccountNo.Enabled = True

            '    If Me.txtcustomername.Enabled = False Then
            '        Me.txtcustomername.Enabled = True
            '        Me.txtcustomername.text = ""
            '    End If
            'End If
        End Sub

        Private Sub Button1_ServerClick(sender As Object, e As EventArgs) Handles Button1.ServerClick
            'Server.Transfer(ViewState("previousURL"))
            'Server.Transfer("../dr/drlist.aspx")
            If Me.hdniscompleted.Value = "False" Then
                Server.Transfer("../dr/drlist.aspx")
            ElseIf Me.hdniscompleted.Value = "True" Then
                Server.Transfer("../rs/rslist.aspx")
            End If

        End Sub

        Private Sub dgdrstop_ItemDataBound(sender As Object, e As DataGridItemEventArgs) Handles dgdrstop.ItemDataBound
            Dim isEditIconVisible As Integer
            Dim ibEdit As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Item
                    isEditIconVisible = CType(e.Item.FindControl("hdnisEditIconVisible"), HiddenField).Value
                    ibEdit = CType(e.Item.FindControl("ibEdit"), ImageButton)

                    If isEditIconVisible = 0 Then
                        ibEdit.Visible = False
                    Else
                        ibEdit.Visible = True
                    End If
                Case ListItemType.AlternatingItem
                    isEditIconVisible = CType(e.Item.FindControl("hdnisEditIconVisible"), HiddenField).Value
                    ibEdit = CType(e.Item.FindControl("ibEdit"), ImageButton)

                    If isEditIconVisible = 0 Then
                        ibEdit.Visible = False
                    Else
                        ibEdit.Visible = True
                    End If
            End Select
        End Sub
    End Class

End Namespace
