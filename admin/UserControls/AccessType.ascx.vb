Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Namespace Admin
    Partial Class AccessTypeControl
        Inherits System.Web.UI.UserControl
        Protected WithEvents cbview As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cbadd As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cbedit As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cbremove As System.Web.UI.WebControls.CheckBox
        Private _checkaccesstype As Integer
        Private _interfaceid As Integer
        Private _IsEdit As Boolean
        Private _accessid As Long
        Private _pageaccessid As Long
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

            End If
        End Sub
        Public Sub LoadPermission()
            Dim sqlquery As String = "select * from v_accessoption"
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            'select accessid,accessname,remarks from v_accessoption 
            Dim ObjDR As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select * from T_TableAccessOption where interfaceid=" & InterfaceId & " and accessid <=" & AccessId)
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While ObjDR.Read
                    If ObjCommon.GetListValue(AccessId, Convert.ToInt64(ObjDR("accessid"))) > 0 Then
                        cblright.Items.Add(New ListItem(ObjDR("accessname"), ObjDR("accessid")))
                    End If
                Loop
                'cblright.Attributes.Add("OnClick", "AccessidSum('" & cblright.ClientID & "');")
                fNextResult = ObjDR.NextResult
            Loop
            ObjDR.Close()
            ObjDR = Nothing
            If IsEdit = True Then
                Call CheckAccessType(PageAccessId)
            End If

        End Sub


        '**********************************************************************************
        'CheckAccessType() subroutine checked marks the AccessType checkbox 
        '**********************************************************************************
        Public Property CheckAccess() As Integer
            Get
                Call CheckAccessType(_checkaccesstype)
            End Get
            Set(ByVal Value As Integer)
                _checkaccesstype = Value
            End Set
        End Property

        Public Property InterfaceId() As Integer
            Get
                Return _interfaceid
            End Get
            Set(ByVal Value As Integer)
                _interfaceid = Value
            End Set
        End Property
        Public Property PageAccessId() As Long
            Get
                Return _pageaccessid
            End Get
            Set(ByVal Value As Long)
                _pageaccessid = Value
            End Set
        End Property
        Public Property AccessId() As Long
            Get
                Return _accessid
            End Get
            Set(ByVal Value As Long)
                _accessid = Value
            End Set
        End Property

        Public Property IsEdit() As Boolean
            Get
                Return _IsEdit
            End Get
            Set(ByVal value As Boolean)
                _IsEdit = value
            End Set
        End Property

        Public Function CheckAccessType(ByVal AccessType As Long) As Long
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            If Not AccessType = 0 Then
                Dim iCount As Integer

                For iCount = 0 To cblright.Items.Count - 1
                    Dim exp As Long = cblright.Items(iCount).Value
                    Dim at As Long = ObjCommon.GetListValue(AccessType, exp)
                    If Not at = 0 Then
                        If Not cblright.Items.FindByValue(at) Is Nothing Then cblright.Items.FindByValue(at).Selected = ObjCommon.IsSelected(AccessType, exp)
                    End If
                Next
            End If
        End Function 'CheckAccessType

        '***********************************************************************
        'AccessTypeValue() function returns the sum of Access type selected check box's values
        '*************************************************************************
        Public Function AccessTypeValue() As Long
            Dim nAccess As Long = 0
            Dim itmlist As ListItem
            For Each itmlist In cblright.Items
                If itmlist.Selected Then
                    nAccess += itmlist.Value
                End If
            Next
            Return nAccess
        End Function 'AccessTypeValue
    End Class

End Namespace
