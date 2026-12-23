Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Partial Class newimagesearch
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Dim pg As Integer = 0
        Dim pos As Integer
        Dim adsource As PagedDataSource
        Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer

            'Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "Focus", ObjCommon.setFocus(txtUserid.ID))
            Me.lblheader.Text = "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                 "<tr> " & _
                                  "<td valign=top><img src=" & Application("APPLICATION_PATH") & "/images/logo.gif border=0 ></td>" & _
                                  "<td width=100%>" & _
                                   "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                    "<tr>" & _
                                     "<td width=100% align=center>" & _
                                            "<font size=5 color=#ffffff face=Impact> Brinks </font>" & _
                                            "<font size=5 color=#ffffff face=impact>" & _
                                              "<i>e</i>" & _
                                            "</font>" & _
                                            "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" & _
                                            "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                            "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                                            "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>" & _
                                          "</td>" & _
                                    "</tr>" & _
                                    "<tr>" & _
                                     "<td width=100% valign=bottom>" & _
                                      "<table cellspacing=2 cellpadding=1 border=0 width=100%>" & _
                                       "<tr>" & _
                                        "<td width=85%>&nbsp;</td>" & _
                                        "<td><a href=# title=Help>Help</a></td>" & _
                                        "<td><a href=# title=Contact>Contact</a></td>" & _
                                       "</tr>" & _
                                      "</table>" & _
                                     "</td>" & _
                                    "</tr>" & _
                                   "</table>" & _
                                  "</td>" & _
                                 "</tr>" & _
                                "</table>"
            Try
                If Not Page.IsPostBack Then
                    txtFromdate.Text = objcommon.getBritishFormatDate(Now())
                    BindBranch()
                    BindCustomer(-1)
                    BindBillCustomer()
                    page_length.Text = "12"
                    start_page.Text = "0"
                    headerid.Visible = True
                Else
                    headerid.Visible = False
                    'DataBind()
                End If
            Catch er As Exception
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try

        End Sub
        'Public Sub First_record(ByVal s As Object, ByVal e As EventArgs)
        '    start_page.Text = "0"
        '    DataBind()
        'End Sub
        Public Sub Previous_record(ByVal s As Object, ByVal e As EventArgs)
            start_page.Text = CStr(CInt(start_page.Text) - CInt(page_length.Text))
            If CInt(start_page.Text) < 0 Then
                start_page.Text = "0"
            End If
            DataBind()
        End Sub

        Public Sub Next_record(ByVal s As Object, ByVal e As EventArgs)
            If CInt(start_page.Text) + 1 < CInt(count_data.Text) Then
                start_page.Text = CStr(CInt(start_page.Text) + CInt(page_length.Text))
            End If
            DataBind()
        End Sub
        'Public Sub Last_record(ByVal s As Object, ByVal e As EventArgs)
        '    Dim i As Integer
        '    i = CInt(count_data.Text) Mod CInt(page_length.Text)
        '    If i > 0 Then
        '        start_page.Text = CStr(CInt(count_data.Text) - i)
        '    Else
        '        start_page.Text = CStr(CInt(count_data.Text) - CInt(page_length.Text))
        '    End If
        '    DataBind()
        'End Sub
        Private Sub navigate()
            lblshow.ForeColor = Drawing.Color.Tomato
            lblshow.BackColor = Drawing.Color.Yellow
            lblshow.Text = "Total Photos:<b>" & count_data.Text
            lblshow.Text += "</b> - Showing Page:<b> "
            lblshow.Text += CStr(CInt(CInt(start_page.Text) / CInt(page_length.Text) + 1))
            lblshow.Text += "</b> of <b>"

            If (CInt(count_data.Text) Mod CInt(page_length.Text)) > 0 Then
                lblshow.Text += CStr(CInt(CInt(count_data.Text) / CInt(page_length.Text) + 1))
            Else
                lblshow.Text += CStr(CInt(count_data.Text) / CInt(page_length.Text))
            End If
            lblshow.Text += "</b>"
        End Sub


        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            Obj.OrderBy = " Order by branchname"
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            objbank.OrderBy = " Order by customername"
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        Private Sub BindBillCustomer()
            Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            O.OrderBy = "order by billtocustomer"
            ddlbilltocust.DataSource = O.GetCitCustomer(True)
            ddlbilltocust.DataBind()
        End Sub
        Sub BindCustomer1(ByVal branchid As Integer)
            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            objbank.OrderBy = " Order by customername"
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer1(ddlbranch.SelectedItem.Value)
        End Sub
        Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
            Call DataBind()
        End Sub
        Sub Item_Bound(ByVal sender As Object, ByVal e As DataListItemEventArgs)

            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.BackColor = Color.LightGray
            End If

        End Sub

        Private Sub DataBind()
            Dim obj As New BrinksArya.BusinessLogicLayer.stopimage
            Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim adsource As New PagedDataSource
            lblMsg.Text = String.Empty
            Dim dsStop As New DataSet()
            obj.Fromdate = txtFromdate.Text
            If ddlbranch.SelectedIndex = 0 Then
                obj.branchid = ""
            Else
                obj.branchid = ddlbranch.SelectedValue
            End If
            If ddlbilltocust.SelectedIndex = 0 Then
                obj.Billtocustomerid = ddlbilltocust.SelectedValue
            Else
                obj.Billtocustomerid = ddlbilltocust.SelectedValue
            End If
            If ddlcustname.SelectedIndex = 0 Then
                obj.Customer = ""
            Else
                obj.Customer = ddlcustname.SelectedValue
            End If
            obj.Clientcode = txtClientcode.Text
            obj.Depslipno = txtDepslipno.Text
            obj.Clientcode = txtClientcode.Text
            obj.stopname = txtstopid.Text
            Dim connetionString As String
            Dim connection As SqlConnection
            Dim adapter As SqlDataAdapter
            Dim command As New SqlCommand
            'Dim sqlprams As SqlParameter
            Dim ds As New DataSet
            Dim ds1 As New DataSet

            connetionString = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            connection = New SqlConnection(connetionString)
            Dim i As Integer
            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = "sp_STOP_PHOTO_DESCR_View_newcdp_photo"
            command.Parameters.AddWithValue("@Branchid", obj.branchid)
            command.Parameters.AddWithValue("@customer", obj.Customer)
            command.Parameters.AddWithValue("@fromdate ", obj.Fromdate)
            command.Parameters.AddWithValue("@clientcode", obj.Clientcode)
            command.Parameters.AddWithValue("@depslipno", obj.Depslipno)
            command.Parameters.AddWithValue("@stopname ", obj.stopname)
            command.Parameters.AddWithValue("@billtocustomerid ", obj.Billtocustomerid)
            adapter = New SqlDataAdapter(command)
            If Not Page.IsPostBack() Then
                adapter.Fill(ds)
                count_data.Text = CStr(ds.Tables(0).Rows.Count)
            End If
            adapter.Fill(ds)
            count_data.Text = CStr(ds.Tables(0).Rows.Count)
            adapter.Fill(ds1, CInt(start_page.Text), CInt(page_length.Text), "Table")
            datalist_paging.DataSource = ds1
            datalist_paging.DataMember = "Table"
            datalist_paging.DataBind()
            connection.Close()
            navigate()
        End Sub

    End Class
End Namespace
