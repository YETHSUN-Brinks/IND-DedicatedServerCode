Namespace BASS

    Public Class atmLevel
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Dim ddlItems As ArrayList
        Dim ddlid As ArrayList
        Dim atmlevel As String
        Public ddlindex As String = ""
        Public index As String = ""
        Protected DropDownlist As System.Web.UI.WebControls.DropDownList
        Protected Label As System.Web.UI.WebControls.Label
        Protected dgItem As DataGridItem
        Public Results() As String
        Public atmids As String
        Dim ViewFlag As Boolean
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
            Dim RetValue As Integer
            Master.Page.Title = "Group Allocation"
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmlevel.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            lbltitle.Text = "You are Assigning ATM Level"
                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Me.btnsubmit.Attributes.Add("OnClick", "return getvalidate();")
                            BindBranch()
                            BindCustomer(-1)
                            BindLocation(-1)
                            bindlandmark(-1, -1)
                            Bindatmsite(-1, -1, -1)

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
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
        Private Sub BindBranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub
        Private Sub BindCustomer(ByVal branchid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.BranchCustomer
            obj.OrderBy = " Order by customername"
            obj.WhereClause = " where branchid =" & branchid
            ddlcustomer.DataSource = obj.GetBranchCustomer(True)
            ddlcustomer.DataBind()
            obj.Dispose()
        End Sub
        Sub BindLocation(ByVal branchid As Integer)
            Dim objloc As New BASS.BrinksArya.BusinessLogicLayer.atmLocation
            objloc.OrderBy = " Order by locationname"
            objloc.WhereClause = " where branchid = " & branchid
            ddlloc.DataSource = objloc.Get_atmLocation(True)
            ddlloc.DataBind()
        End Sub
        Public Sub bindlandmark(ByVal branchid As Integer, ByVal locationid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.atmLandmark
            obj.OrderBy = " Order by landmarkname"
            obj.WhereClause = "where branchid = " & branchid & "and locationid = " & locationid
            Me.ddlland.DataSource = obj.Get_atmLandmark(True)
            ddlland.DataBind()
        End Sub
        Private Overloads Sub Bindatmsite(ByVal branchid As Integer, ByVal locationid As Integer, ByVal landmarkid As Integer)
            Dim Objatmsite As New BrinksArya.BusinessLogicLayer.atmsite
            Objatmsite.OrderBy = " Order by atmsite"
            Objatmsite.WhereClause = "where branchid = " & branchid & "and locationid = " & locationid & "and landmarkid = " & landmarkid
            ddlsite.DataSource = Objatmsite.Getatmsite(True)
            ddlsite.DataBind()
        End Sub

        Sub BindAtmGrid(ByVal atmsiteid As Integer)
            Session("ActiveAtm") = GetAtm(atmsiteid)
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmLevel
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmLevelCollection
            obj.WhereClause = "where atmsiteid  = " & atmsiteid
            dgchild.DataSource = obj.GetAtmLevel()
            dgchild.DataBind()
            obj.Dispose()
            itm = Nothing
        End Sub
        Function GetAtm(ByVal atmsiteid As Integer) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmLevel
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmLevelCollection
            obj.WhereClause = "where statusid=2 and atmsiteid  = " & atmsiteid
            itm = obj.GetAtmLevel()
            obj.Dispose()
            Return itm.Count
            itm = Nothing
        End Function

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            BindCustomer(ddlbranch.SelectedValue)
            BindLocation(ddlbranch.SelectedValue)
        End Sub

      
        Protected Sub ddlsite_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlsite.SelectedIndexChanged
            BindAtmGrid(ddlsite.SelectedValue)
        End Sub

        Protected Sub ddlloc_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloc.SelectedIndexChanged
            bindlandmark(ddlbranch.SelectedValue, ddlloc.SelectedValue)
        End Sub

        Protected Sub ddlland_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlland.SelectedIndexChanged
            Bindatmsite(ddlbranch.SelectedValue, ddlloc.SelectedValue, ddlland.SelectedValue)
        End Sub

        Function GetSelectedValues() As String
            ddlItems = New ArrayList
            For Each dgItem In dgchild.Items
                ddlindex = dgchild.DataKeys(dgItem.ItemIndex)
                DropDownlist = dgItem.FindControl("ddllevel")
                If DropDownlist.SelectedValue.ToString = "--Select--" Then
                    ddlItems.Add("0")
                Else
                    ddlItems.Add(DropDownlist.SelectedValue.ToString)
                End If

            Next
            Results = ddlItems.ToArray(GetType(String))
            atmids = String.Join(",", Results)
            Return atmids



        End Function
        Function Getids() As String
            ddlid = New ArrayList
            For Each dgItem In dgchild.Items
                index = dgchild.DataKeys(dgItem.ItemIndex)
                Label = dgItem.FindControl("hdnlbllocid")
                ddlid.Add(Label.Text)
            Next
            Results = ddlid.ToArray(GetType(String))
            atmids = String.Join(",", Results)
            Return atmids



        End Function

        Protected Sub dgchild_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgchild.ItemDataBound
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmLevel
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim ddlevel As DropDownList
            Dim count As Integer = 0
            Dim lbllevelid As String
            Dim temp As Integer

            Dim atmid As Integer
            Dim lblatmid, lblstatus, lbllevel As Label

            temp = dgchild.Items.Count

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item


                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    lblstatus = CType(e.Item.FindControl("lblstatus"), Label)
                    lbllevelid = CType(e.Item.FindControl("lbllevelid"), Label).Text
                    lbllevel = CType(e.Item.FindControl("lbllevel"), Label)
                    lblatmid = CType(e.Item.FindControl("lblatmid"), Label)
                    ddlevel = CType(e.Item.FindControl("ddllevel"), DropDownList)
                    ddlevel.DataSource = GetCollection(Session("ActiveAtm"))
                    ddlevel.DataBind()
                    If lbllevelid = "0" Then
                        ddlevel.Items.FindByText("--Select--").Selected = True
                    Else
                        If Not ddlevel.Items.FindByText(lbllevelid) Is Nothing Then
                            ddlevel.Items.FindByText(lbllevelid).Selected = True
                        End If
                    End If

                   
                    If lblstatus.Text = 2 Then
                        cmddel.Visible = False

                    Else
                        cmddel.Visible = Session("IsDeleteAllowed")
                        ddlevel.Visible = False
                        lbllevel.Visible = True

                    End If


                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    lblatmid = CType(e.Item.FindControl("lblatmid"), Label)
                    lblstatus = CType(e.Item.FindControl("lblstatus"), Label)
                    lbllevelid = CType(e.Item.FindControl("lbllevelid"), Label).Text
                    ddlevel = CType(e.Item.FindControl("ddllevel"), DropDownList)
                    lbllevel = CType(e.Item.FindControl("lbllevel"), Label)
                    ddlevel.DataSource = GetCollection(Session("ActiveAtm"))
                    ddlevel.DataBind()
                    If lbllevelid = "0" Then
                        ddlevel.Items.FindByText("--Select--").Selected = True
                    Else
                        If Not ddlevel.Items.FindByText(lbllevelid) Is Nothing Then
                            ddlevel.Items.FindByText(lbllevelid).Selected = True
                        End If

                    End If


                    
                    If lblstatus.Text = 2 Then
                        cmddel.Visible = False

                    Else
                        cmddel.Visible = Session("IsDeleteAllowed")
                        ddlevel.Visible = False
                        lbllevel.Visible = True

                    End If

            End Select


        End Sub
        Public Sub dgchild_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgchild.DeleteCommand
            Dim atmid As Integer

            atmid = dgchild.DataKeys(e.Item.ItemIndex)
            Dim Objatm As New BrinksArya.BusinessLogicLayer.AtmLevel
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objatm.atmid = atmid
                ExceptionId = Objatm.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindAtmGrid(ddlsite.SelectedValue) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then

                End If

            End Try
        End Sub
        Function GetCollection(ByVal count As Integer) As ArrayList
            Dim atmlevel As New ArrayList
            Dim i As Integer
            atmlevel.Insert(0, "--Select--")
            For i = 1 To count
                
                atmlevel.Add(i)
            Next
            Return atmlevel
        End Function

        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim ddl As New DropDownList
            Dim dval As Integer
            Dim VReturn As Boolean
            Dim Obj As New BrinksArya.BusinessLogicLayer.AtmLevel
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then

                    Obj.atmids = Getids()
                    Obj.atmlevels = GetSelectedValues()
                    Obj.AddedBy = Session("UserId")
                    dval = Obj.SaveLevel()
                    If dval >= 0 Then
                        lblmessage.Text = REC_ADDED
                    Else
                        lblmessage.Text = REC_MODIDIED
                    End If
                    If dval = -2 Then

                    End If
                End If
            Catch ex As Exception
            Finally
                If dval >= 0 Then
                    Obj.Dispose()
                    objcommon.Dispose()
                    Call BindAtmGrid(ddlsite.SelectedValue)
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("default.aspx")
                        End If
                    End If
                End If

            End Try


        End Sub
    End Class

End Namespace
