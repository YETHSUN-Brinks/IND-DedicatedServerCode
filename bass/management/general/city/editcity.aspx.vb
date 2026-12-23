'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/12/2005
'Modified By    : VishalSingh
'Modified On    : 09/14/2005
'Path           : /masters/branch.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Imports System.Data.SqlClient


Namespace BASS




    Public Class editcity
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer

            Master.Page.Title = "Edit City"
            Try
                txtcitycode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("city.aspx")

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        ddlstate.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding City Information"
                                txtmodifiedby.Text = Session("UserName")
                                Call bindstate()
                                Call BindGSTState()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying City Information"
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedby.Text = MODIFIEDBY
                                lblmodifiedon.Text = "Modified On"
                                Call bindstate()
                                Call BindGSTState()
                                Call GetValues()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewflag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try

        End Sub
        Sub RegisterCloseScript()

            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('city.aspx');")
            End If

        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.City
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CityCollection

            obj.WhereClause = " where cityid = " & Request.QueryString("id")
            itm = obj.Getcity()

            Dim strQuery As String = ""
            Dim dtState As New DataTable
            strQuery = "select isnull(GSTStateID,0) as GSTStateID from BAMDB.dbo.tblcitymst where cityid=" & Request.QueryString("id") & ""
            dtState = GetDatatable(strQuery)

            If dtState.Rows(0)("GSTStateID") > 0 Then
                ddlGSTState.SelectedValue = dtState.Rows(0)("GSTStateID")
            End If

            txtcitycode.Text = itm(0).citycode
            txtcityname.Text = itm(0).cityname
            ddlstate.SelectedValue = itm(0).stateid
            'ddlstate.SelectedItem.Text = itm(0).statename
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing

        End Sub
        Public Sub bindstate()

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.state
            Objstate.OrderBy = " Order by statename"
            ddlstate.DataSource = Objstate.Getstate(True)
            ddlstate.DataBind()
            Objstate.Dispose()

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjCity As New BrinksArya.BusinessLogicLayer.City

            Try
                If Page.IsValid = True Then
                    ObjCity.CityId = Request.QueryString("id")
                    ObjCity.Cityname = txtcityname.Text
                    ObjCity.StateID = ddlstate.SelectedItem.Value.ToString
                    ObjCity.CityCode = txtcitycode.Text
                    ObjCity.Statename = ddlstate.SelectedItem.Text
                    ObjCity.Remarks = txtremarks.Text
                    ObjCity.AddedBy = Session("UserId")
                    ObjCity.ModifiedBy = Session("UserId")
                    ObjCity.GSTStateID = ddlGSTState.SelectedItem.Value
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = ObjCity.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'If VReturn = True Then
                            '    If Request.QueryString("flg") = 3 Then
                            '        Server.Transfer(str1)
                            '    Else
                            '        Server.Transfer("city.aspx")
                            '    End If
                            'End If
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = ObjCity.Edit()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("city.aspx")
                            'End If
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        ObjCity.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("city.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub

        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    'MyBase.OnLoad(e) ' call the base class method
        '    'Me.ddlstate.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad

        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            'Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Dim connStr As String = ConfigurationManager.AppSettings("connectionString")
            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function

        Public Sub BindGSTState()
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select stateid,statename from GST_StateMaster order by statename"
            dt = GetDatatable(strQuery)

            With ddlGSTState
                ddlGSTState.DataSource = dt
                ddlGSTState.DataTextField = "statename"
                ddlGSTState.DataValueField = "stateid"
                ddlGSTState.DataBind()
                ddlGSTState.Items.Insert(0, "--Select--")

            End With
        End Sub
    End Class

End Namespace
