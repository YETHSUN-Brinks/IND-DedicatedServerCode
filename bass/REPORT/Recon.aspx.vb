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
                            'Call bindshift()
                            Call bindbranch()
                            Call bindroute(-1)
                            Call BindService()
                            viewflag = True
                            lbsubmit.Attributes.Add("onclick", "return validate();")
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../blankpage.aspx")
                End Try
            End If
        End Sub
        'Sub bindshift()
        '    Dim objshift As New BrinksArya.BusinessLogicLayer.Shift
        '    Dim ar As New ArrayList
        '    ar = objshift.Getshift(False)
        '    Me.shifts.DataSource = ar
        '    Me.shifts.DataBind()
        '    objshift.Dispose()
        '    ar.Clear()
        'End Sub
        Sub bindroute(ByVal branchid As Integer)
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objrouteck As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            Dim dr As SqlClient.SqlDataReader
            'objrouteck.shiftid = shiftid
            objrouteck.branchid = branchid
            objrouteck.OrderBy = " order by addedon "
            'dr = objrouteck.GetRouteNo(objcommon.GetUSFormatDate(txtrundate.Text))
            'ckroutno.DataSource = dr
            'ckroutno.DataBind()
            dr = objrouteck.GetRoutenoforRecon(objcommon.GetUSFormatDate(txtrundate.Text))
            cblRouteNo.DataSource = dr
            cblRouteNo.DataBind()
            countrouter.Value = cblRouteNo.Items.Count()
            dr.Close()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(True)

            Me.routebranch.DataSource = dr
            Me.routebranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE2)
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
            If Not cblRouteNo.Text = "" Then
                Dim routeno, branchname, rundate, style, sgroup As String
                Dim branchid As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                'routeno = IIf(ckroutno.Text = "", "", objcommon.GetControlValue(ckroutno))

                routeno = objcommon.GetControlValue(cblRouteNo)

                branchid = routebranch.SelectedItem.Value
                branchname = routebranch.SelectedItem.Text
                style = ddlstyle.SelectedItem.Text
                sgroup = objcommon.GetControlValue(chklservicegroup)
                rundate = txtrundate.Text
                Server.Transfer("Viewrecon.aspx?branchid=" & branchid & "&routeno=" & routeno & "&bname=" & branchname & "&rundate=" & rundate & "&style=" & style & "&sgroup=" & sgroup)
            End If
        End Sub
        Protected Sub routebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles routebranch.SelectedIndexChanged
            Call bindroute(routebranch.SelectedItem.Value)
        End Sub
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.ServiceGroup
            'obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.OrderBy = " order by servicegroup"
            Me.chklservicegroup.DataSource = obj.GetServiceGroup(False)
            Me.chklservicegroup.DataBind()
            obj.Dispose()
        End Sub

        'Protected Sub shifts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles shifts.SelectedIndexChanged
        '    bindroute(routebranch.SelectedItem.Value, shifts.SelectedItem.Value)
        'End Sub
    End Class

End Namespace
