Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class mraddatm
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Public atmids As String = ""
        Public ChkdItems As String = ""
        Public SortField As String = ""
        Public ChkBxIndex As String = ""
        Public BxChkd As Boolean = False
        Public CheckedItems As ArrayList
        Public Results() As String
        Protected dgItem As DataGridItem
        Protected WithEvents Button2 As System.Web.UI.WebControls.Button
        Protected CheckBox As System.Web.UI.WebControls.CheckBox
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents vsholdcode As System.Web.UI.WebControls.ValidationSummary




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            If Not Page.IsPostBack Then
                Master.Page.Title = "Assinging ATM  to Master Run"
                lbltitle.Text = "You are assinging ATM  to Master Run"
                btnsubmit.Attributes.Add("OnClick", " return CheckB('cbatm','Please select atleast one ATM');")
                Dim mrid As Integer = Request.QueryString("mid")

                GetMasterRunInfo(mrid)
                FillBillingCustomer()
                FillCustomer(0)
                BindAtmForMasterRun("atmnumber")

            End If
        End Sub
        Sub FillCustomer(ByVal billingcustomerid As Integer)

            Dim objcustomer As New BrinksArya.BusinessLogicLayer.Customer
            objcustomer.WhereClause = " where branchid=" & lblbranchid.Text & " and billtocustomerid= " & billingcustomerid
            objcustomer.OrderBy = " order by customername "
            ddlCustomer.DataSource = objcustomer.GetCustomerForMasterRun()
            ddlCustomer.DataBind()
            ddlCustomer.Items.Insert(0, New ListItem("------Select-------", "0"))
        End Sub
        Sub FillBillingCustomer()
            Dim objbillcustomer As New BrinksArya.BusinessLogicLayer.BiilToCust
            objbillcustomer.OrderBy = " order by billtocustomer "
            ddlBillingCustomer.DataSource = objbillcustomer.GetBiilToCustForMasterRun()
            ddlBillingCustomer.DataBind()
            ddlBillingCustomer.Items.Insert(0, New ListItem("------Select-------", "0"))
        End Sub
        Sub GetMasterRunInfo(ByVal mrid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun

            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            obj.WhereClause = " where masterrunid=" & mrid
            itm = obj.GetMasterRun
            If itm(0).runtypeid = 4 Then
                ViewState("FLMRoute") = "Y"
            Else
                ViewState("FLMRoute") = "N"
            End If

            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            lblatmoff1.Text = itm(0).atmofficer1empname
            lblatmoff2.Text = itm(0).atmofficer2empname
            lblruntype.Text = itm(0).runtype

            If itm(0).ismhlock1 = True Then
                CBMH1.Checked = True
            Else
                CBMH1.Checked = False
            End If
            If itm(0).ismhlock2 = True Then
                CBMH2.Checked = True
            Else
                CBMH2.Checked = False
            End If
            If itm(0).issnglock1 = True Then
                CBSNG1.Checked = True
            Else
                CBSNG1.Checked = False
            End If
            If itm(0).issnglock2 = True Then
                CBSNG2.Checked = True
            Else
                CBSNG2.Checked = False
            End If
            If itm(0).manual1 = True Then
                CBMANUAL1.Checked = True
            Else
                CBMANUAL1.Checked = False
            End If
            If itm(0).manual2 = True Then
                CBMANUAL2.Checked = True
            Else
                CBMANUAL2.Checked = False
            End If
            If lblatmoff2.Text = "" Then
                CBMH2.Visible = False
                CBSNG2.Visible = False
                CBMANUAL2.Visible = False
            End If
            obj.Dispose()
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName)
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
        Private Overloads Sub BindAtmForMasterRun(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.AtmForMasterRun
            'Obj.WhereClause = "where branchid='" & lblbranchid.Text.Trim & "' and routeid='" & lblrouteid.Text.Trim & "' and atmid not in (select atmid from t_masterrunatm where masterrunid=" & Request.QueryString("mid") & " and updated=1)"
            If ViewState("FLMRoute") = "N" Then
                If lblruntype.Text = "EOD RUN" Then
                    If ddlCustomer.SelectedValue <> "0" Then
                        Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "' and customerid='" & ddlCustomer.SelectedValue & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%'"
                    Else
                        If ddlBillingCustomer.SelectedValue <> "0" Then
                            Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "' and billtocustomerid='" & ddlBillingCustomer.SelectedValue & "'  and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%'"
                        Else
                            Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "'  and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%'"
                        End If

                    End If
                Else
                    If ddlCustomer.SelectedValue <> "0" Then
                        Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "'  and routeid='" & lblrouteid.Text.Trim & "' and customerid='" & ddlCustomer.SelectedValue & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%'"
                    Else
                        If ddlBillingCustomer.SelectedValue <> "0" Then
                            Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "' and billtocustomerid='" & ddlBillingCustomer.SelectedValue & "'  and routeid='" & lblrouteid.Text.Trim & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%'"
                        Else
                            Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "'  and routeid='" & lblrouteid.Text.Trim & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%'"
                        End If

                    End If
                End If
            Else
                Dim str As String = " select T_MasterRunAtm.atmid from T_MasterRunAtm  inner  join T_MasterRun on T_MasterRunAtm.masterrunid=T_MasterRun.masterrunid where T_MasterRunAtm.masterrunid  = " & Request.QueryString("mid") & " and T_MasterRun.routeid=" & lblrouteid.Text
                If ddlCustomer.SelectedValue <> "0" Then
                    Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "' and customerid='" & ddlCustomer.SelectedValue & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%' and atmid not in (" & str & ")"
                Else
                    If ddlBillingCustomer.SelectedValue <> "0" Then
                        Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "' and billtocustomerid='" & ddlBillingCustomer.SelectedValue & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%' and atmid not in (" & str & ")"
                    Else
                        Obj.WhereClause = " where branchid='" & lblbranchid.Text.Trim & "' and atmnumber like '%" & TextBoxATMNumber.Text.Trim & "%' and atmid not in (" & str & ")"
                    End If

                End If
            End If

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If


            If lblruntype.Text = "EOD RUN" Then
                Dim GetArray As ArrayList = Obj.GetAtmForMasterRunEOD
                dgatm.DataSource = GetArray
                dgatm.DataBind()
            Else
                Dim GetArray As ArrayList = Obj.GetAtmForMasterRun
                dgatm.DataSource = GetArray
                dgatm.DataBind()
            End If

           



            ' Get and Sets the record count and page defenition
            '   Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetArray.Count)

            Obj.Dispose()

        End Sub 'BindAtmForMasterRun


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindAtmForMasterRun(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound

            Dim ibsort As ImageButton
            Dim upper As String
            Dim lower As String
            Dim cb As CheckBox


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    Dim itemcol As String
                    upper = CType(e.Item.FindControl("lblupper"), Label).Text
                    lower = CType(e.Item.FindControl("lbllower"), Label).Text
                    cb = CType(e.Item.FindControl("cbatm"), CheckBox)
                    If ViewState("FLMRoute") = "N" Then
                        CheckLock(upper, lower, cb)
                    End If


                    If cb.Visible = False Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        itemcol = "#33ffff"
                    Else
                        itemcol = "White"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & itemcol.Trim & "';")

                Case (ListItemType.AlternatingItem)
                    Dim altcol As String
                    upper = CType(e.Item.FindControl("lblupper"), Label).Text
                    lower = CType(e.Item.FindControl("lbllower"), Label).Text
                    cb = CType(e.Item.FindControl("cbatm"), CheckBox)
                    If ViewState("FLMRoute") = "N" Then
                        CheckLock(upper, lower, cb)
                    End If
                    If cb.Visible = False Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        altcol = "#33ffff"
                    Else
                        altcol = "#eeeeee"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & altcol.Trim & "';")
            End Select

        End Sub 'dgatm_ItemDataBound
        Function CheckLock(ByVal Ulock As String, ByVal Llock As String, ByVal cb As CheckBox)
            If Ulock = "MH" Or Llock = "MH" Then
                If CBMH1.Checked = True Then
                    cb.Visible = True
                Else
                    cb.Visible = False
                    Exit Function
                End If
            End If
            If Ulock = "SG" Or Llock = "SG" Then
                If CBSNG1.Checked = True Then
                    cb.Visible = True
                Else
                    cb.Visible = False
                    Exit Function
                End If
            End If
            If Ulock = "Fixed" Or Llock = "Fixed" Then
                If CBMANUAL1.Checked = True Then
                    cb.Visible = True
                Else
                    cb.Visible = False
                    Exit Function
                End If
            End If
        End Function
        Function GetCheckBoxValues() As String
            CheckedItems = New ArrayList
            For Each dgItem In dgatm.Items
                ChkBxIndex = dgatm.DataKeys(dgItem.ItemIndex)
                CheckBox = dgItem.FindControl("cbatm")
                If CheckBox.Checked Then
                    CheckedItems.Add(ChkBxIndex.ToString())
                Else
                    CheckedItems.Remove(ChkBxIndex.ToString())
                End If
            Next
            Results = CheckedItems.ToArray(GetType(String))
            atmids = String.Join(",", Results)
            Return atmids
        End Function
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

        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated

        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Dim dVal As Integer
            Dim servicearray As ArrayList
            If ViewState("FLMRoute") = "Y" Then
                Dim atmids As String
                Try
                    atmids = GetCheckBoxValues()
                    Dim Obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove

                    Obj.WhereClause = "where atmid in (" & atmids & ")"

                    Dim ds As DataSet = Obj.GetMRAtmForFLM()

                    For Each dr As DataRow In ds.Tables(0).Rows
                        Dim objservice As New BrinksArya.BusinessLogicLayer.servicetype
                        objservice.WhereClause = "where servicegroupid=" & dr("servicegroupid")
                        servicearray = objservice.Getservicetype
                        objservice.Dispose()

                        Dim Obj1 As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
                        For Each s As BASS.BrinksArya.BusinessLogicLayer.servicetype In servicearray
                            If dr("stoptypeid") = 1 Then
                                If Request.QueryString("flg") = 1 Then
                                    If s.servicetypeid = ConfigurationManager.AppSettings("serviceid") Then
                                        Obj1.servicetypeid = ConfigurationManager.AppSettings("serviceid")
                                        Exit For
                                    ElseIf s.servicetypeid = 23 Then 'ATM FLM Services
                                        Obj1.servicetypeid = s.servicetypeid
                                        Exit For
                                    End If
                                ElseIf s.servicetypeid = dr("servicetypeid") Then
                                    Obj1.servicetypeid = dr("servicetypeid")
                                    Exit For
                                End If
                            Else
                                Obj1.servicetypeid = s.servicetypeid
                                Exit For
                            End If
                        Next

                        'Else
                        'If servicearray.Contains(dr("servicetypeid")) Then
                        '    Obj1.servicetypeid = dr("servicetypeid")
                        'End If
                        'End If


                        Obj1.masterrunatmid = dr("masterrunatmid") 'Request.QueryString("mraid")
                        Obj1.masterrunid = Request.QueryString("mid")
                        Obj1.atmid = dr("masterrunatmid")
                        Obj1.arrivaltime = DateTime.Now
                        Obj1.AddedBy = Session("UserId")

                        dVal = Obj1.MRAtmSave

                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                            If Session("dval") Is Nothing Then
                                Session("dval") = dVal
                            Else
                                Session("dval") = Session("dval") & "," & dVal
                            End If
                        ElseIf dVal = -2 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    Next

                    BindAtmForMasterRun("atmnumber")

                Catch ex As Exception
                Finally
                    atmids = Nothing
                End Try

            Else
                Dim atmids As String
                Try
                    atmids = GetCheckBoxValues()
                    Server.Transfer("mrupdateatm.aspx?flg=1&mid=" & Request.QueryString("mid") & "&atmids=" & atmids)
                Catch ex As Exception
                Finally
                    atmids = Nothing

                End Try
            End If



        End Sub
        'Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
        '    Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun
        '    Dim i As Integer
        '    obj.masterrunid = Request.QueryString("mid")
        '    obj.atmids = GetCheckBoxValues()
        '    i = obj.UpdateMRATM()
        '    obj.Dispose()
        '    If i = 0 Then
        '        Server.Transfer("mrupdateatm.aspx?flg=1&mid=" & Request.QueryString("mid"))
        '    End If
        'End Sub
        Protected Sub ibsearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            BindAtmForMasterRun("atmnumber")
        End Sub

        Protected Sub ddlBillingCustomer_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBillingCustomer.SelectedIndexChanged
            FillCustomer(ddlBillingCustomer.SelectedValue)
        End Sub
    End Class

End Namespace
