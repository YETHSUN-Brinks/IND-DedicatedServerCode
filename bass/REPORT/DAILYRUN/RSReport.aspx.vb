Imports System.Data.SqlClient

Namespace BASS
    Public Class adddr
        Inherits System.Web.UI.Page

        Private viewflag As Boolean = True
        Private countflg As String

        Protected WithEvents runsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runsubex As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runclose As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents branchtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents routetype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents rwtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents atmtype As System.Web.UI.WebControls.CheckBox
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ckshift1 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents ckshift2 As System.Web.UI.WebControls.CheckBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("Recon.aspx")
                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the report"
                            'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                            txtrundate.Text = objcommon.getBritishFormatDate(Now.Date)
                            txttorundate.Text = objcommon.getBritishFormatDate(Now.Date)
                            Call bindzone()
                            Call bindbranch(-1)
                            Call bindvehicle(-1, -1)
                            Call bindvehicleType()
                            viewflag = True
                            'lbsubmit.Attributes.Add("onclick", "return validate();")
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                End Try
            End If
        End Sub
        Sub bindzone()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = " where zoneid in (select distinct zoneid from v_branch " + Session("BRANCH_IDS") + ")"
            Objbranch.OrderBy = " order by zonename"

            Dim arrList As SqlDataReader = Objbranch.Getzone()

            Me.chklZone.DataSource = arrList
            Me.chklZone.DataBind()
            Objbranch.Dispose()
            arrList = Nothing
        End Sub
        Sub bindbranch(zoneids As String)
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            If zoneids = "" Then
                Objbranch.WhereClause = Session("BRANCH_IDS")
            Else
                Objbranch.WhereClause = Session("BRANCH_IDS") + " and zoneid in (" + zoneids + ")"
            End If

            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(False)

            Me.routebranch.DataSource = dr
            Me.routebranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub
        Sub bindvehicle(ByVal branchid As String, ByVal vehicleTypeid As String)
            Dim Objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Objvehicle.WhereClause = " where branchid in (" & branchid & ") and vehicletypeid in (" & vehicleTypeid & ")"
            'Objbranch.OrderBy = " order by branchname"
            Objvehicle.OrderBy = " order by vehicleno"
            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            dr = Objvehicle.GetvehicleForReport(False)

            Me.chklvehicleno.DataSource = dr
            Me.chklvehicleno.DataBind()
            Objvehicle.Dispose()
            dr = Nothing
        End Sub

        Sub bindvehicleType()
            Dim Objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Objvehicle.OrderBy = " order by vehicleoption"
            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.VehicleOptionCollection
            dr = Objvehicle.GetVehicleOption(False)

            Me.chklVehicleType.DataSource = dr
            Me.chklVehicleType.DataBind()
            Objvehicle.Dispose()
            dr = Nothing
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            Dim vehicleid, rundate, todate, style As String
            Dim branchid, zoneids, vehicletypeids As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            If chkallzone.Checked = True Then
                zoneids = "ALL"
            Else
                zoneids = objcommon.GetControlValue(chklZone)
            End If

            If Chkallbranch.Checked = True Then
                branchid = ""
            Else
                branchid = objcommon.GetControlValue(routebranch)
            End If

            If CheckBox1.Checked = True Then
                Session("vid") = "ALL"
            Else
                vehicleid = objcommon.GetControlValue(chklvehicleno)
                If vehicleid = "" Then
                    Session("vid") = "ALL"
                Else
                    Session("vid") = vehicleid
                End If

            End If

            If chkallvehicletype.Checked = True Then
                vehicletypeids = "ALL"
            Else
                vehicletypeids = objcommon.GetControlValue(chklVehicleType)
            End If




            style = ddlstyle.SelectedItem.Text
            rundate = txtrundate.Text
            todate = txttorundate.Text
            Dim reporttype As String = ""
            If rdbinout.Checked = True Then
                reporttype = "inout"
            End If
            If rdbhired.Checked = True Then
                reporttype = "hired"
            End If

            'Dim constring As String = ConfigurationManager.AppSettings("connectionString").ToString()
            'Dim con As New SqlConnection(constring)

            'Dim cmd1 As SqlCommand = New SqlCommand("usp_GetDataArchiveYear_eRouting", Con)
            'cmd1.CommandType = CommandType.StoredProcedure
            'cmd1.Parameters.Add("@fromDate", SqlDbType.DateTime, ParameterDirection.Input).Value = objcommon.GetUSFormatDate(Me.txtrundate.Text)
            'cmd1.Parameters.Add("@toDate", SqlDbType.DateTime, ParameterDirection.Input).Value = objcommon.GetUSFormatDate(Me.txttorundate.Text)
            'cmd1.Parameters.Add("@Year", SqlDbType.VarChar, 10)
            'cmd1.Parameters.Add("@retFlag", SqlDbType.VarChar, 50)
            'cmd1.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000)
            'cmd1.Parameters("@Year").Direction = ParameterDirection.Output
            'cmd1.Parameters("@retFlag").Direction = ParameterDirection.Output
            'cmd1.Parameters("@retMessage").Direction = ParameterDirection.Output
            'con.Open()
            'cmd1.ExecuteNonQuery()
            'Con.Close()

            'Dim Year As String, retFlag As String, retMessage As String
            'Year = cmd1.Parameters("@Year").Value.ToString()
            'retFlag = cmd1.Parameters("@retFlag").Value.ToString()
            'retMessage = cmd1.Parameters("@retMessage").Value.ToString()

            Dim Year As String, retFlag As String, retMessage As String = ""
            Year = "ebass"
            retFlag = "Success"


            If retFlag = "Success" Then
                'Server.Transfer("ViewRS.aspx?branchid=" & branchid & "&rundate=" & rundate & "&style=" & style & "&todate=" & todate & "&reporttype=" & reporttype)
                Response.Redirect("ViewRS.aspx?branchid=" & branchid & "&rundate=" & rundate & "&style=" & style & "&todate=" & todate & "&reporttype=" & reporttype & "&yr=" & Year & "&zoneids=" & zoneids & "&vtypeid=" & vehicletypeids)
            Else
                lblerrormessage.Text = "<b><i><font color=red size=2>" + retMessage + "</font></i></b>"
            End If




        End Sub

       
        Protected Sub routebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles routebranch.SelectedIndexChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not routebranch.Text = "" And Not chklVehicleType.Text = "" Then
                bindvehicle(objcommon.GetControlValue(routebranch), objcommon.GetControlValue(chklVehicleType))
            Else
                bindvehicle(-1, -1)
            End If
            objcommon.Dispose()
        End Sub

        Protected Sub Chkallbranch_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Chkallbranch.CheckedChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not routebranch.Text = "" And Not chklVehicleType.Text = "" Then
                bindvehicle(objcommon.GetControlValue(routebranch), objcommon.GetControlValue(chklVehicleType))
            Else
                bindvehicle(-1, -1)
            End If
            objcommon.Dispose()
        End Sub

        Private Sub chklZone_SelectedIndexChanged(sender As Object, e As EventArgs) Handles chklZone.SelectedIndexChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not chklZone.Text = "" Then
                bindbranch(objcommon.GetControlValue(chklZone))
            Else
                bindbranch(-1)
            End If
            objcommon.Dispose()
        End Sub

        Private Sub chkallzone_CheckedChanged(sender As Object, e As EventArgs) Handles chkallzone.CheckedChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not chklZone.Text = "" Then
                bindbranch(objcommon.GetControlValue(routebranch))
            Else
                bindbranch(-1)
            End If
            objcommon.Dispose()
        End Sub

        Private Sub chklVehicleType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles chklVehicleType.SelectedIndexChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not chklVehicleType.Text = "" And Not Me.routebranch.Text = "" Then
                bindvehicle(objcommon.GetControlValue(routebranch), objcommon.GetControlValue(chklVehicleType))
            Else
                bindvehicle(-1, -1)
            End If
            objcommon.Dispose()
        End Sub

        Private Sub chkallvehicletype_CheckedChanged(sender As Object, e As EventArgs) Handles chkallvehicletype.CheckedChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not chklVehicleType.Text = "" And Not Me.routebranch.Text = "" Then
                bindvehicle(objcommon.GetControlValue(routebranch), objcommon.GetControlValue(chklVehicleType))
            Else
                bindvehicle(-1, -1)
            End If
            objcommon.Dispose()
        End Sub
    End Class

End Namespace
