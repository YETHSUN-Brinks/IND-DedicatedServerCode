Imports System.Text
Imports System.Data.SqlClient
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Imports BASS.vehiclehistory
Imports BASS.BrinksArya


Namespace BASS

    Partial Class hiredvehicle
        Inherits System.Web.UI.Page
        Protected WithEvents rfvlocal As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddltype As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtduedt As System.Web.UI.WebControls.TextBox
        Private ViewFlag As Boolean = False
        Private Editflg As String
        Dim mnth As Integer
        Dim year As Integer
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
            'Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            'Dim RetVal As Integer

            Try

                If Not Page.IsPostBack Then
                    txtremarks.MaxLength = Field_Length
                    lbltitle.Text = "You are adding Other Vehicle Information"
                    Call BindBranch()
                    If Request.QueryString("flg") = 1 Then

                        'Call BindBranch()
                        txthiredate.Text = objcommon.getBritishFormatDate(DateTime.Now)
                        txthiredfromdt.Text = objcommon.getBritishFormatDate(DateTime.Now)
                        txthiredtodt.Text = objcommon.getBritishFormatDate(DateTime.Now)
                        'Call Bindvendor(1)
                        Call Bindvehiclemodel()
                        Call Bindfueltype()
                        Call BindVehicleOption()
                    ElseIf Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Or Request.QueryString("flg") = 4 Then
                        lbltitle.Text = "You are updating Other Vehicle Information"
                        Call BindBranch()
                        ddlbranch.Enabled = False
                        'Call Bindvendor(1)
                        Call Bindvehiclemodel()
                        Call Bindfueltype()
                        Call BindVehicleOption()
                        Call GetValues()

                    End If
                Else
                    If Session("statuspre") = "True" Then
                        Call BindBranch()
                        Session("statuspre") = Nothing
                    End If


                End If

            Catch er As Exception
                Call TrapError(er)
            Finally
                'ObjAuthorize.Dispose()
                'If ViewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub
        Private Sub BindVehicleOption()
            Dim obj As New BrinksArya.BusinessLogicLayer.vehicleoption
            Try
                'obj.WhereClause = lblsearch.Text
                'Dim getveh As ArrayList
                'If Not ComandName Is Nothing Then SortOrder = ComandName
                '' Toggle sort order
                'If Not SortAscending Then
                '    obj.OrderBy = "Order by " & SortOrder & " desc "
                '    image = IMAGE_DOWN
                'Else
                '    obj.OrderBy = "Order by " & SortOrder
                '    image = IMAGE_UP
                'End If
                If (obj.WhereClause = Nothing) Then
                    obj.WhereClause = " where vehicleoptionid<>1  and vehicleoptionid in (6,3) "
                    obj.OrderBy = " order by vehicleoption"
                Else
                    obj.WhereClause = " and vehicleoptionid<>1  and vehicleoptionid in (6,3) "
                    obj.OrderBy = " order by vehicleoption"
                End If
                'ddlvehicleoption.DataSource = obj.GetVehicleOption(False)
                ddlvehicleoption.DataSource = obj.GetVehicleOption1(False)
                ddlvehicleoption.DataBind()
             '   ddlvehicleoption.Items.Insert(0, New ListItem("---Select---", 0))
            Finally
                obj.ObjDataReader.Close()
                obj.ObjDataReader = Nothing
                obj.Dispose()
            End Try
        End Sub
        Public Function Bindvendor(ByVal str As Integer)
            Dim objvendor As New vendor
            Dim vendorid As Integer
            Try
                If (str = 0) Then
                    Session("vehiclebranchid") = ddlbranch.SelectedItem.Value
                    objvendor.WhereClause = Session("BRANCH_IDS")
                    objvendor.OrderBy = " order by vendorname,branchname"
                Else
                    Session("vehiclebranchid") = ddlbranch.SelectedItem.Value
                    objvendor.WhereClause = "where branchid ='" & ddlbranch.SelectedItem.Value & "'"
                    objvendor.OrderBy = " order by vendorname,branchname"
                End If

                ddlvendor.DataSource = objvendor.GetVendor(True)
                ddlvendor.DataBind()
                'ddlvendor.Items.Insert(0, New ListItem("---Select---", 0))
                If Session("vendorid") <> Nothing Then
                    vendorid = Session("vendorid")
                    If Not ddlvendor.Items.FindByValue(vendorid) Is Nothing Then
                        ddlvendor.Items.FindByValue(vendorid).Selected = True
                    End If
                End If
                objvendor.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Function
        Public Function Bindvehiclemodel()
            Dim objvehicletype As New BrinksArya.BusinessLogicLayer.VehicleType
            Try
                objvehicletype.OrderBy = " order by TypeName"
                ddlvehiclemodel.DataSource = objvehicletype.GetVehicleType(False)
                ddlvehiclemodel.DataBind()
                ddlvehiclemodel.Items.Insert(0, New ListItem("---Select---", 0))
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objvehicletype.Dispose()
            End Try
        End Function
        Private Function Bindfueltype()
            Dim Objfuletype As New BrinksArya.BusinessLogicLayer.Fueltype
            Try
                Objfuletype.where = " "
                Objfuletype.OrderBy = " order by fuelname"
                ddlfuel.DataSource = Objfuletype.getFuelType(True)
                ddlfuel.DataBind()
                'ddlfuel.Items.Insert(0, New ListItem("---Select---", 0))
            Finally
                Objfuletype.ObjDataReader.Close()
                Objfuletype.ObjDataReader = Nothing
                Objfuletype.Dispose()
            End Try
        End Function

        Private Function BindBranch()
            Dim ObjBranch As New BrinksArya.BusinessLogicLayer.Branch
            Try
                ObjBranch.WhereClause = Session("BRANCH_IDS")
                ObjBranch.OrderBy = " order by branchname"
                ddlbranch.DataSource = ObjBranch.Getbranch(True)
                ddlbranch.DataBind()
                Dim vehiclebranchid As Integer = Session("vehiclebranchid")
                If Not ddlbranch.Items.FindByValue(vehiclebranchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(vehiclebranchid).Selected = True
                    Call Bindvendor(1)
                End If
            Catch ex As Exception
                Call TrapError(ex)

            Finally
                'ObjBranch.ObjDataReader.Close()
                'ObjBranch.ObjDataReader = Nothing
                ObjBranch.Dispose()
            End Try
        End Function
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Try
                Bindvendor(1)
                Session("vehiclebranchid") = ddlbranch.SelectedItem.Value
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            Call TrapError(ErrNo, ErrMessage, ErrSource)
            ObjCommon.Dispose()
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

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick, lbexit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim retval As Integer
            Dim flag As Boolean = False
            Try
                If Request.QueryString("flg") = 1 Then
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        flag = True
                        retval = AddRecord()
                        If retval >= 0 Then
                            hdnhiredvendorname.Value = ddlvendor.SelectedItem.Value
                            ddlbranch.ClearSelection()
                            ddlvendor.ClearSelection()
                            ddlvehiclemodel.ClearSelection()
                            ddlfuel.ClearSelection()
                            ddlvehicleoption.ClearSelection()
                            txthiredate.Text = String.Empty
                            txthiredfromdt.Text = String.Empty
                            txthiredtodt.Text = String.Empty
                            txtremarks.Text = String.Empty
                            hdnhiredvehicleno.Value = txtvehicleno.Text.ToUpper() + "-" + txtvehicleno1.Text.ToUpper() + "-" + txtvehicleno2.Text.ToUpper() + "-" + txtvehicleno4.Text
                            txtvehicleno.Text = String.Empty
                            txtvehicleno1.Text = String.Empty
                            txtvehicleno2.Text = String.Empty
                            txtvehicleno4.Text = String.Empty
                            hdnhiredvehicleid.Value = retval

                            lblmessage.Text = REC_ADDED
                        ElseIf retval = -3 Then
                            lblmessage.Text = REC_COMP
                        ElseIf retval = -1 Or retval = -2 Then
                            lblmessage.Text = REC_EXISTS
                        End If
                    End If
                Else
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        flag = True
                        retval = EditRecord()


                        If retval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        ElseIf retval = -1 Then
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcommon.Dispose()
                If flag Then
                    If CType(sender, HtmlInputButton).ID.ToString.ToLower.Trim = "lbexit" Then
                        If retval >= 0 Then
                            Call pageExit()
                            'Response.Redirect("~/Run/RS/editrslist.aspx?flg=2&id=" & Request.QueryString("id"))
                        End If

                    End If
                End If

            End Try

        End Sub
        Private Function AddRecord() As Integer
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjVehicle As New HiredVehicles
            Dim RetVal As Integer
            Try
                ObjVehicle.Vendorid = ddlvendor.SelectedItem.Value
                ObjVehicle.Vehicleno = txtvehicleno.Text.ToUpper() + "-" + txtvehicleno1.Text.ToUpper() + "-" + txtvehicleno2.Text.ToUpper() + "-" + txtvehicleno4.Text
                ObjVehicle.BranchId = ddlbranch.SelectedItem.Value
                ObjVehicle.BranchName = ddlbranch.SelectedItem.Text
                If (ddlvehiclemodel.SelectedItem.Value <> Nothing) Then
                    ObjVehicle.modelid = ddlvehiclemodel.SelectedItem.Value
                Else
                    ObjVehicle.modelid = Nothing
                End If
                
               If Len((txthiredate.Text.Trim())) >= 1 Then
                    ObjVehicle.hiredt = (ObjCommon.GetUSFormatDate(txthiredate.Text))
                End If

                If Len((txthiredfromdt.Text.Trim())) >= 1 Then
                    ObjVehicle.hirefromdt = (ObjCommon.GetUSFormatDate(txthiredfromdt.Text))
                End If

                If Len((txthiredtodt.Text.Trim())) >= 1 Then
                    ObjVehicle.hiretodt = (ObjCommon.GetUSFormatDate(txthiredtodt.Text))
                End If

                If (ddlfuel.SelectedItem.Value <> Nothing) Then
                    ObjVehicle.fuelTypeId = ddlfuel.SelectedItem.Value
                Else
                    ObjVehicle.fuelTypeId = Nothing
                End If

                If Len((Me.txtvehicleregistration.Text.Trim())) >= 1 Then
                    ObjVehicle.VehicleRegistrationDate = (ObjCommon.GetUSFormatDate(txtvehicleregistration.Text))
                End If

                If (Me.ddlvehicletype.SelectedItem.Value <> Nothing) Then
                    ObjVehicle.VehicleType = ddlvehicletype.SelectedItem.Value
                Else
                    ObjVehicle.VehicleType = Nothing
                End If



                ObjVehicle.Remarks = txtremarks.Text
                ObjVehicle.AddedBy = Session("UserId")
                ObjVehicle.Vehicleoptionid = ddlvehicleoption.SelectedItem.Value

                RetVal = ObjVehicle.Save()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjCommon.Dispose()
                ObjVehicle.Dispose()
            End Try
            Return RetVal
        End Function
        Private Function EditRecord()
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjHiredVehicle As New HiredVehicles
            Dim RetVal As Integer
            Try
               
              
                ObjHiredVehicle.Vendorid = ddlvendor.SelectedItem.Value
                ObjHiredVehicle.Vehicleno = txtvehicleno.Text
                ObjHiredVehicle.BranchId = ddlbranch.SelectedItem.Value
                ObjHiredVehicle.BranchName = ddlbranch.SelectedItem.Text
                If (ddlvehiclemodel.SelectedItem.Value <> Nothing) Then
                    ObjHiredVehicle.modelid = ddlvehiclemodel.SelectedItem.Value
                Else
                    ObjHiredVehicle.modelid = Nothing
                End If
                ' ObjHiredVehicle.modelid = ddlvehiclemodel.SelectedItem.Value
                ObjHiredVehicle.hiredt = (ObjCommon.GetUSFormatDate(txthiredate.Text))
                ObjHiredVehicle.hirefromdt = (ObjCommon.GetUSFormatDate(txthiredfromdt.Text))
                ObjHiredVehicle.hiretodt = (ObjCommon.GetUSFormatDate(txthiredtodt.Text))
                If (ddlfuel.SelectedItem.Value <> Nothing) Then
                    ObjHiredVehicle.fuelTypeId = ddlfuel.SelectedItem.Value
                Else
                    ObjHiredVehicle.fuelTypeId = Nothing
                End If
                '   ObjHiredVehicle.fuelTypeId = ddlfuel.SelectedItem.Value
                ObjHiredVehicle.Vehicleid = Request.QueryString("id")
                'ObjHiredVehicle.addedon = (ObjCommon.GetUSFormatDate(DateTime.Now))
                ObjHiredVehicle.Remarks = txtremarks.Text
                ObjHiredVehicle.ModifiedBy = Session("UserId")
                ObjHiredVehicle.Vehicleoptionid = ddlvehicleoption.SelectedItem.Value
                RetVal = ObjHiredVehicle.Edit()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjCommon.Dispose()
                ObjHiredVehicle.Dispose()
            End Try
            Return RetVal
        End Function
        Private Function GetValues()
            Dim obj As New HiredVehicles
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                obj.WhereClause = " where vehicleid =" & Request.QueryString("id")

                Dim itm As New HiredVehicleCollection
                itm = obj.GetVehicle()

                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(Request.QueryString("bid")).Selected = True
                End If

                'Call BindVehicle(itm(0).branchid)
                If Not ddlvendor.Items.FindByValue(itm(0).vendorid) Is Nothing Then
                    ddlvendor.Items.FindByValue(itm(0).vendorid).Selected = True
                End If

                If Not ddlvehiclemodel.Items.FindByValue(itm(0).modelid) Is Nothing Then
                    ddlvehiclemodel.Items.FindByValue(itm(0).modelid).Selected = True
                End If

                If Not ddlfuel.Items.FindByValue(itm(0).fueltypeid) Is Nothing Then
                    ddlfuel.Items.FindByValue(itm(0).fueltypeid).Selected = True
                End If

                If Not ddlvehicleoption.Items.FindByValue(itm(0).vehicleoptionid) Is Nothing Then
                    ddlvehicleoption.Items.FindByValue(itm(0).vehicleoptionid).Selected = True
                End If

                txthiredate.Text = ObjCommon.getBritishFormatDate(itm(0).hiredt)
                txtremarks.Text = itm(0).remarks
                txthiredfromdt.Text = ObjCommon.getBritishFormatDate(itm(0).hirefromdt)
                txthiredtodt.Text = ObjCommon.getBritishFormatDate(itm(0).hiretodt)
                txtvehicleno.Text = itm(0).vehicleno

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.ObjDataReader.Close()
                obj.ObjDataReader = Nothing
                obj.Dispose()
                ObjCommon.Dispose()
            End Try
        End Function

        Protected Sub btncan_Click(sender As Object, e As System.EventArgs) Handles btncan.Click

            Call pageExit()


        End Sub

        Private Sub pageExit()
            Dim str As String = Request.QueryString("pagename")
            If str = "Adhocrun" Then
                Response.Redirect("../Run/Tr/edittr.aspx")
            ElseIf str = "Miscrun" Then
                Response.Redirect("../Run/MISC/miscellaneous.aspx")
            ElseIf str = "Adhochisrun" Then
                Response.Redirect("../Run/HR/edithr.aspx")
            Else
                Response.Redirect("../Run/RS/editrslist.aspx?flg=2&id=" & Request.QueryString("id"))
            End If

        End Sub

        Private Sub ddlvehicleoption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlvehicleoption.SelectedIndexChanged
            If ddlvehicleoption.SelectedItem.Text = "Hired" Then
                Me.spanFuelTypeRedStar.Visible = True
                Me.spanVehicleModelRedStar.Visible = True
                Me.spanVehicleRegistrationRedStar.Visible = True
                Me.spanVehicleTypeRedStar.Visible = True

                Me.RequiredFieldValidator2.Visible = True
                Me.RangeValidator2.Visible = True
                Me.RequiredFieldValidator3.Visible = True
                Me.RangeValidator3.Visible = True
                Me.RegularExpressionValidator3.Visible = True
                Me.RequiredFieldValidator1.Visible = True
                Me.RequiredFieldValidator5.Visible = True
                Me.RangeValidator4.Visible = True
            Else
                Me.spanFuelTypeRedStar.Visible = False
                Me.spanVehicleModelRedStar.Visible = False
                Me.spanVehicleRegistrationRedStar.Visible = False
                Me.spanVehicleTypeRedStar.Visible = False

                Me.RequiredFieldValidator2.Visible = False
                Me.RangeValidator2.Visible = False
                Me.RequiredFieldValidator3.Visible = False
                Me.RangeValidator3.Visible = False
                Me.RegularExpressionValidator3.Visible = False
                Me.RequiredFieldValidator1.Visible = False
                Me.RequiredFieldValidator5.Visible = False
                Me.RangeValidator4.Visible = False

            End If
        End Sub
    End Class

End Namespace
