'*******************************************************************
'Created By     : ShamshulArphin
'Created On     : 4/3/2004
'Modified By    : shamshularphin
'Modified On    : 
'Path           : /Bill/editbillentry.aspx
'Version        : 1.0
'Copyright      : Brinks Arya India Pvt. Ltd.
'Description    : This file performs the Insert,Edit,Delete,Retrieve Bill Entry
'*******************************************************************

Imports System
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
'Imports BASS.vehiclehistory
'Imports BASS.Vehicles
Imports BASS.BrinksArya


Namespace bass


    Partial Class EditVehicle
        Inherits System.Web.UI.Page
        'Protected WithEvents ddlfueltype As System.Web.UI.WebControls.DropDownList
        Protected WithEvents rfvlocal As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddltype As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlvehicleno As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddloptions As System.Web.UI.WebControls.DropDownList
        'Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtdonedt As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtduedt As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Private Editflg As String
        Private ViewFlag As Boolean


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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            'Put user code to initialize the page here
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim RetVal As Integer
            Try
                If Not Page.IsPostBack Then
                    txtremarks.MaxLength = Field_Length
                    If Request.QueryString("flg") = 1 Then
                        lbltitle.Text = "You are adding Vehicle information"
                        ObjAuthorize.PageName = "vehicleinfo.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = True
                        Else
                            If (RetVal And 2) / 2 Then
                                Call BindBranch()
                                Call BindVehicleOption()
                                Call BindCompany()
                                Call BindVehicleType()
                                If Not ddlcompany.Items.FindByValue(1) Is Nothing Then ddlcompany.Items.FindByValue(1).Selected = True
                                ddlcompany.Enabled = False
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedon.Text = CREATED_DATETIME
                                txtmodifiedon.Text = Now
                                Call BindFuel(0)
                                lbsubmit.Attributes.Add("onclick", "return Compdate();")
                            Else
                                ViewFlag = True
                            End If
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        ddlbranch.Enabled = False
                        lbltitle.Text = "You are editing Vehicle information"
                        ObjAuthorize.PageName = "vehicleinfo.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = True
                        Else
                            If (RetVal And 4) / 4 Then
                                lblins.Visible = False
                                txtins.Visible = False
                                lbld1.Visible = False
                                rfvins.Enabled = False
                                lblrto.Visible = False
                                txtrto.Visible = False
                                lbld2.Visible = False
                                rfvrto.Enabled = False
                                lblpuc.Visible = False
                                txtpuc.Visible = False
                                lbld3.Visible = False
                                rfvpuc.Enabled = False
                                lblmaint.Visible = False
                                txtmaint.Visible = False
                                lbld4.Visible = False
                                rfvmaint.Enabled = False
                                Call BindBranch()
                                Call BindVehicleOption()
                                Call BindCompany()
                                Call BindVehicleType()
                                lbsubmit.Attributes.Add("onclick", "return Compdate();")
                                If Not ddlcompany.Items.FindByValue(1) Is Nothing Then ddlcompany.Items.FindByValue(1).Selected = True
                                ddlcompany.Enabled = False
                                txtvehicleno.ReadOnly = True
                                txtregistration.ReadOnly = True
                                txtins.ReadOnly = True
                                txtrto.ReadOnly = True
                                txtpuc.ReadOnly = True
                                txtmaint.ReadOnly = True
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedon.Text = CREATED_DATETIME
                                txtmodifiedon.Text = Now
                                Call BindFuel(0)
                                'Call BindVendor()
                                Call getValues()
                            Else
                                ViewFlag = True
                            End If
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub
        Private Function BindFuel(ByVal parentid As Integer)
            Dim objfuel As New Fuel
            Try
                objfuel.WhereClause = " where parentid=" & parentid
                ddlfuel.DataSource = objfuel.Getfuel(True)
                ddlfuel.DataBind()
            Finally
                objfuel.ObjDataReader.Close()
                objfuel.ObjDataReader = Nothing
                objfuel.Dispose()
            End Try
        End Function
        'Private Function Bindvendor()
        '    Dim objvendor As New vendor
        '    Try
        '        objvendor.WhereClause = Session("BRANCH_IDS")
        '        ddlvendor.DataSource = objvendor.GetVendor(True)
        '        ddlvendor.DataBind()
        '        'ddlvendor.Items.Insert(0, New ListItem("---Select---", 0))
        '    Finally
        '        objvendor.ObjDataReader.Close()
        '        objvendor.ObjDataReader = Nothing
        '        objvendor.Dispose()
        '    End Try
        'End Function
        Private Function getValues()
            Dim obj As New Vehicles
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New VehicleCollection
            Try
                obj.WhereClause = " where vehicleid ='" & Request.QueryString("id") & "' and branchid = '" & Request.QueryString("bid") & "'"

                itm = obj.GetVehicle()

                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
                If Not ddlvcategory.Items.FindByValue(itm(0).vehicleoptionid) Is Nothing Then
                    ddlvcategory.Items.FindByValue(itm(0).vehicleoptionid).Selected = True
                End If

                If Not ddlvehicletype.Items.FindByValue(itm(0).typeid) Is Nothing Then
                    ddlvehicletype.Items.FindByValue(itm(0).typeid).Selected = True
                End If

                txtvehicleno.Text = itm(0).VehicleNo

                If Not ddlfuel.Items.FindByValue(itm(0).fuelid) Is Nothing Then
                    ddlfuel.Items.FindByValue(itm(0).fuelid).Selected = True
                End If

                'If Not ddlvendor.Items.FindByValue(itm(0).vendorid) Is Nothing Then
                '    ddlvendor.Items.FindByValue(itm(0).vendorid).Selected = True
                'End If

                txtregistration.Text = itm(0).RegistrationNo

                If Not itm(0).purchasedate.Trim.Equals("") Then
                    txtpurchase.Text = objcommon.getBritishFormatDate(itm(0).purchasedate)
                Else
                End If

                If Not itm(0).RegistrationDate.trim.Equals("") Then
                    txtregisterdate.Text = objcommon.getBritishFormatDate(itm(0).RegistrationDate)
                Else
                End If
                txtengine.Text = itm(0).EngineNo
                txtchasisno.Text = itm(0).ChasisNo
                txtbatteryno.Text = itm(0).BatteryNo
                txtremarks.Text = itm(0).Remarks
                txtaccount.Text = itm(0).accountcode
                txtmodifiedon.Text = Now
            Finally
                obj.ObjDataReader.Close()
                obj.ObjDataReader = Nothing
                itm = Nothing
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Function
        Private Function BindVehicleOption()
            Dim objvehicleopt As New vehicleoption
            Try
                ddlvcategory.DataSource = objvehicleopt.GetVehicleOption(True)
                ddlvcategory.DataBind()
                ddlvcategory.Items.Insert(0, New ListItem("---Select---", 0))
            Finally
                objvehicleopt.objdatareader.close()
                objvehicleopt.ObjDataReader = Nothing

                objvehicleopt.Dispose()
            End Try
        End Function
        Private Function BindVehicleType()
            Dim ObjBranch As New BrinksArya.BusinessLogicLayer.VehicleType
            Try
                ddlvehicletype.DataSource = ObjBranch.GetVehicleType(True)
                ddlvehicletype.DataBind()
            Finally
                ObjBranch.objdatareader.close()
                ObjBranch.objdatareader = Nothing
                ObjBranch.Dispose()
            End Try
        End Function
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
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
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick, lbexit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjVehicle As New Vehicles
            Dim retValue As Integer
            Try
                If objcommon.ValidateControl(Page.Validators) = True Then
                    ObjVehicle.CompanyId = ddlcompany.SelectedItem.Value
                    ObjVehicle.StatusId = 1
                    ObjVehicle.BranchId = ddlbranch.SelectedItem.Value
                    ObjVehicle.vehicleoptionid = ddlvcategory.SelectedItem.Value
                    ObjVehicle.BranchName = ddlbranch.SelectedItem.Text
                    ObjVehicle.TypeId = ddlvehicletype.SelectedItem.Value
                    ObjVehicle.TypeName = ddlvehicletype.SelectedItem.Text
                    ObjVehicle.VehicleNo = txtvehicleno.Text
                    ObjVehicle.fuelid = ddlfuel.SelectedItem.Value
                    ObjVehicle.RegistrationNo = txtregistration.Text
                    ObjVehicle.PurchaseDate = objcommon.GetUSFormatDate(txtpurchase.Text)
                    ObjVehicle.RegistrationDate = objcommon.GetUSFormatDate(txtregisterdate.Text)
                    ObjVehicle.EngineNo = txtengine.Text
                    ObjVehicle.ChasisNo = txtchasisno.Text
                    ObjVehicle.BatteryNo = txtbatteryno.Text
                    ObjVehicle.Remarks = txtremarks.Text
                    ObjVehicle.Accountcode = txtaccount.Text
                    ObjVehicle.AddedBy = Session("userid")
                    'ObjVehicle.vendorId = ddlvendor.SelectedItem.Value
                    If Not txtins.Text.Equals("") Then
                        ObjVehicle.InsuranceDate = objcommon.GetUSFormatDate(txtins.Text)
                    End If
                    If Not txtrto.Text.Equals("") Then
                        ObjVehicle.RTODate = objcommon.GetUSFormatDate(txtrto.Text)
                    End If
                    If Not txtpuc.Text.Equals("") Then
                        ObjVehicle.PUCDate = objcommon.GetUSFormatDate(txtpuc.Text)
                    End If
                    If Not txtmaint.Text.Equals("") Then
                        ObjVehicle.MaintenanceDate = objcommon.GetUSFormatDate(txtmaint.Text)
                    End If
                    ObjVehicle.ModifiedBy = Session("userid")
                    If Request.QueryString("flg") = 1 Then
                        retValue = ObjVehicle.Save()
                        If retValue >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf retValue = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        'Call EditRecord()
                        'retValue = ObjVehicle.Edit()
                        'If retValue >= 0 Then
                        '    lblmessage.Text = REC_MODIDIED
                        'End If
                        ObjVehicle.VehicleId = Request.QueryString("id")
                        ObjVehicle.CompanyId = ddlcompany.SelectedItem.Value
                        ObjVehicle.StatusId = 1
                        ObjVehicle.BranchId = ddlbranch.SelectedItem.Value
                        ObjVehicle.vehicleoptionid = ddlvcategory.SelectedItem.Value
                        ObjVehicle.BranchName = ddlbranch.SelectedItem.Text
                        ObjVehicle.TypeId = ddlvehicletype.SelectedItem.Value
                        ObjVehicle.VehicleNo = txtvehicleno.Text
                        ObjVehicle.fuelid = ddlfuel.SelectedItem.Value
                        ObjVehicle.RegistrationNo = txtregistration.Text
                        ObjVehicle.PurchaseDate = objcommon.GetUSFormatDate(txtpurchase.Text)
                        ObjVehicle.RegistrationDate = objcommon.GetUSFormatDate(txtregisterdate.Text)
                        ObjVehicle.EngineNo = txtengine.Text
                        ObjVehicle.ChasisNo = txtchasisno.Text
                        ObjVehicle.BatteryNo = txtbatteryno.Text
                        ObjVehicle.Remarks = txtremarks.Text
                        ObjVehicle.Accountcode = txtaccount.Text
                        ObjVehicle.ModifiedBy = Session("userid")
                        'ObjVehicle.vendorId = ddlvendor.SelectedItem.Value
                        retValue = ObjVehicle.Edit()
                        If retValue >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcommon.Dispose()
                ObjVehicle.Dispose()

                If retValue >= 0 Then
                    If CType(sender, HtmlInputButton).ID.ToString.ToLower.Trim = "lbexit" Then Server.Transfer("vehicleinfo.aspx")
                ElseIf retValue = -1 Then
                    lblmessage.Text = REC_EXISTS
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
            End Try

        End Sub
        Private Function AddRecord()
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjVehicle As New Vehicles
            Try
                ObjVehicle.CompanyId = ddlcompany.SelectedItem.Value
                ObjVehicle.StatusId = 1
                ObjVehicle.BranchId = ddlbranch.SelectedItem.Value
                ObjVehicle.vehicleoptionid = ddlvcategory.SelectedItem.Value
                ObjVehicle.BranchName = ddlbranch.SelectedItem.Text
                ObjVehicle.TypeId = ddlvehicletype.SelectedItem.Value
                ObjVehicle.TypeName = ddlvehicletype.SelectedItem.Text
                ObjVehicle.VehicleNo = txtvehicleno.Text
                ObjVehicle.fuelid = ddlfuel.SelectedItem.Value
                ObjVehicle.RegistrationNo = txtregistration.Text
                ObjVehicle.PurchaseDate = ObjCommon.GetUSFormatDate(txtpurchase.Text)
                ObjVehicle.RegistrationDate = ObjCommon.GetUSFormatDate(txtregisterdate.Text)
                ObjVehicle.EngineNo = txtengine.Text
                ObjVehicle.ChasisNo = txtchasisno.Text
                ObjVehicle.BatteryNo = txtbatteryno.Text
                ObjVehicle.Remarks = txtremarks.Text
                ObjVehicle.AddedBy = Session("userid")
                'ObjVehicle.vendorId = ddlvendor.SelectedItem.Value
                Dim RetVal As Integer = ObjVehicle.Save()
                If RetVal >= 0 Then
                    lblmessage.Text = REC_ADDED
                Else
                    lblmessage.Text = REC_EXISTS
                End If
            Finally
                ObjCommon.Dispose()
                ObjVehicle.Dispose()
            End Try
        End Function
        Private Function EditRecord()
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjVehicle As New Vehicles
            Try
                ObjVehicle.VehicleId = Request.QueryString("id")
                ObjVehicle.CompanyId = ddlcompany.SelectedItem.Value
                ObjVehicle.StatusId = 1
                ObjVehicle.BranchId = ddlbranch.SelectedItem.Value
                ObjVehicle.vehicleoptionid = ddlvcategory.SelectedItem.Value
                ObjVehicle.BranchName = ddlbranch.SelectedItem.Text
                ObjVehicle.TypeId = ddlvehicletype.SelectedItem.Value
                ObjVehicle.VehicleNo = txtvehicleno.Text
                ObjVehicle.fuelid = ddlfuel.SelectedItem.Value
                ObjVehicle.RegistrationNo = txtregistration.Text
                ObjVehicle.PurchaseDate = ObjCommon.GetUSFormatDate(txtpurchase.Text)
                ObjVehicle.RegistrationDate = ObjCommon.GetUSFormatDate(txtregisterdate.Text)
                ObjVehicle.EngineNo = txtengine.Text
                ObjVehicle.ChasisNo = txtchasisno.Text
                ObjVehicle.BatteryNo = txtbatteryno.Text
                ObjVehicle.Remarks = txtremarks.Text
                ObjVehicle.ModifiedBy = Session("userid")
                'ObjVehicle.vendorId = ddlvendor.SelectedItem.Value
                If ObjVehicle.Edit() >= 0 Then
                    lblmessage.Text = REC_MODIDIED
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjCommon.Dispose()
                ObjVehicle.Dispose()
            End Try
        End Function
        Private Function BindBranch()
            Dim ObjBranch As New Branch
            Try
                ObjBranch.WhereClause = Session("BRANCH_IDS")
                ObjBranch.OrderBy = " order by branchname"
                ddlbranch.DataSource = ObjBranch.Getbranch(True)
                ddlbranch.DataBind()
            Finally
                'ObjBranch.ObjDataReader.Close()
                'ObjBranch.ObjDataReader = Nothing
                ObjBranch.Dispose()
            End Try
        End Function
        Private Function BindCompany()
            Dim ObjCompany As New Company
            Try
                ddlcompany.DataSource = ObjCompany.GetCompany(True)
                ddlcompany.DataBind()
            Finally
                ObjCompany.ObjDataReader.Close()
                ObjCompany.ObjDataReader = Nothing
                ObjCompany.Dispose()
            End Try
        End Function
    End Class

End Namespace

