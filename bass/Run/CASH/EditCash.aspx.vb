Imports System.Data.SqlClient
Imports System.Text


Namespace BASS


    Public Class CodeFile
        Inherits System.Web.UI.Page
        Protected WithEvents CheckAll As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblbranch As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents cbroute As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblroute As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents txtrundate As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents divroute As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents Checkbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents Checkboxlist1 As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents lblrun As System.Web.UI.WebControls.Label
        Protected WithEvents lblrundate As System.Web.UI.WebControls.Label
        Protected WithEvents cblshift As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents lblatm As System.Web.UI.WebControls.Label
        Protected WithEvents cbatm As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblatm As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents Div1 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents ddlemp As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlhrs As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlcustomer As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlatm As System.Web.UI.WebControls.DropDownList

        Protected WithEvents lblbranch As Label
        Protected WithEvents lblemp As Label
        Protected WithEvents lblhrs As Label
        Protected WithEvents dlatm As DataList
        Protected WithEvents lblsgsend As System.Web.UI.WebControls.Label
        Protected WithEvents ddlbranch As DropDownList
        Protected WithEvents ddlroute As DropDownList
        Protected WithEvents txtfromdate As TextBox
        Protected WithEvents txttodate As TextBox

        Protected WithEvents lblsgopen As System.Web.UI.WebControls.Label
        Protected WithEvents lblcenconsend As System.Web.UI.WebControls.Label
        Protected WithEvents lblcenconopen As System.Web.UI.WebControls.Label
        Protected WithEvents lblsgerror As System.Web.UI.WebControls.Label
        Protected WithEvents lblcenconerror As System.Web.UI.WebControls.Label
        Protected WithEvents lkstatus As System.Web.UI.HtmlControls.HtmlGenericControl

        Dim Editflg As String
        Private viewflag As Boolean = True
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

    End Class

End Namespace
