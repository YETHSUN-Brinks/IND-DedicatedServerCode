Namespace BASS
    'Public Class AtmDtlAccessories
    Public Class AtmDtlAccessories
        Inherits System.Web.UI.Page
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents msrun As System.Web.UI.WebControls.Label
        Protected WithEvents cblday As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents lbrun As System.Web.UI.WebControls.ListBox
        Protected WithEvents cblrun As System.Web.UI.WebControls.CheckBoxList

        Private Editflg As String
        Private viewflag As Boolean
        Private countflg As String
        Private dVal As Integer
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
            If Not Page.IsPostBack Then
                Dim retval As Integer
                Master.Page.Title = "Assign Machine Accessories"
                Try
                    Me.lbsubmit.Attributes.Add("OnClick", "return ValidationCheck();")
                    Me.lbSubex.Attributes.Add("OnClick", "return ValidationCheck();")
                    Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                    If Not Page.IsPostBack Then

                        Me.ddlbranch.Focus()
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("AtmDtlAccessoriesList.aspx")


                        If retval <= 0 Then
                            viewflag = True
                        Else
                            If (retval And 1) / 1 Then
                                Label1.Text = "Assign Atm Accessories"
                                Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlaccessories.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = Now
                                bindbranch()
                                ddlbranch.ClearSelection()
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                bindcustomer(Session("branchid"))
                                bindatm(-1, -1, -1)
                                Call BindAccessories()

                            Else
                                viewflag = True
                            End If
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If viewflag Then Server.Transfer("../../../blankpage.aspx")
                End Try
            End If
        End Sub
        Private Sub BindAccessories()
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessories
            obj.OrderBy = " Order by name"
            ddlaccessories.DataSource = obj.GetT_AtmAccessories(True)
            ddlaccessories.DataBind()
            obj.Dispose()
        End Sub
        Public Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
            
        End Sub
        Public Sub bindcustomer(ByVal branchid As Integer)

            Dim Objcustomer As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomer.OrderBy = " Order by customername"
            Objcustomer.WhereClause = " where branchid=" & branchid
            ddlcustomer.DataSource = Objcustomer.GetBranchCustomer(True)
            ddlcustomer.DataBind()
            ddlcustomer.Dispose()
            
        End Sub
        Public Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer, ByVal assid As Integer)
            cbremoveall.Checked = False
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Try
                If assid <> 0 Then
                    If customerid = 0 Then
                        objatm.WhereClause = " where statusid=2 and branchid= " & branchid & " and atmid not in (select atmid from T_AtmDtlAccessories where accessoriesid=" & assid & ")"
                    Else
                        objatm.WhereClause = " where statusid=2 and branchid= " & branchid & " and customerid =" & customerid & " and atmid not in (select atmid from T_AtmDtlAccessories where accessoriesid=" & assid & ")"
                    End If
                    objatm.OrderBy = " Order by atmnumber"
                    cblatm.DataSource = objatm.GetAtm(False)
                    cblatm.DataBind()
                    If cblatm.Items.Count > 0 Then
                        cbremoveall.Visible = True
                    Else
                        cbremoveall.Visible = False
                    End If
                Else
                    cblatm.Items.Clear()
                    cbremoveall.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                cblatm.Dispose()
            End Try
        End Sub
        Function GetCheckBoxValues() As String
            Dim CheckedItems As ArrayList
            Dim i As Integer
            Dim Results() As String
            Dim atmids As String
            CheckedItems = New ArrayList
            For i = 0 To cblatm.Items.Count - 1
                If cblatm.Items(i).Selected = True Then
                    CheckedItems.Add(cblatm.Items(i).Value)
                End If
            Next
            Results = CheckedItems.ToArray(GetType(String))
            atmids = String.Join(",", Results)
            Return atmids
        End Function
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick, lbSubex.ServerClick
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmDtlAccessories
            If Page.IsValid = True Then
                obj.atmid = GetCheckBoxValues()
                obj.accessoriesid = ddlaccessories.SelectedValue
                obj.Addedby = Session("userid")

                If obj.Save() > 0 Then
                    lblmessage.Text = REC_ADDED
                    bindatm(Me.ddlbranch.SelectedItem.Value.Trim, Me.ddlcustomer.SelectedItem.Value.Trim, Me.ddlaccessories.SelectedItem.Value.Trim)
                End If
            End If
        End Sub
        Private Sub ddlaccessories_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlaccessories.SelectedIndexChanged

            bindatm(Me.ddlbranch.SelectedItem.Value.Trim, Me.ddlcustomer.SelectedItem.Value.Trim, Me.ddlaccessories.SelectedItem.Value.Trim)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindatm(Me.ddlbranch.SelectedItem.Value.Trim, Me.ddlcustomer.SelectedItem.Value.Trim, Me.ddlaccessories.SelectedItem.Value.Trim)
            bindcustomer(Me.ddlbranch.SelectedItem.Value)
        End Sub

        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            bindatm(Me.ddlbranch.SelectedItem.Value.Trim, Me.ddlcustomer.SelectedItem.Value.Trim, Me.ddlaccessories.SelectedItem.Value.Trim)
        End Sub

        Private Sub btnclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnclose.ServerClick
            Server.Transfer("../../../default.aspx")
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
