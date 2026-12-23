Imports System.Net.Sockets
Imports System.Reflection
Imports System.Data
Imports System.Data.SqlClient

Namespace BASS

    Public Class CDPStatus
        Inherits System.Web.UI.Page
        Private Client As TcpClient
        Private PublicIP As String
        Private Image As String
        Private Image_Name As String = Nothing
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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            'Dim ipend As Net.IPEndPoint = Client.Client.RemoteEndPoint

            'PublicIP = ipend.Address.ToString
            'Dim obj As BASS.BrinksArya.BusinessLogicLayer.ClientConnection
            'lblip.Text = obj.PublicIPAddress2
            ' atmlevel.DataSource = GetCollection(10)
            ' atmlevel.DataBind()
            BindInCompleteStop("branchname")
        End Sub
        Public Class ALC
            Inherits ArrayList
            Public Enum DRAtmNotOpen
                atmlevelid
                atmlevel
            End Enum
        End Class
        Function GetCollection(ByVal count As Integer) As ArrayList
            Dim atmlevel As New ArrayList
            Dim i As Integer
            atmlevel.Insert(0, "--Select--")
            For i = 1 To count
                atmlevel.Add(i)
            Next
            Return atmlevel
        End Function
        Sub BindInCompleteStop(ByVal ComandName As String)
            Dim o As New BrinksArya.BusinessLogicLayer.Stops
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                o.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                o.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            o.WhereClause = Session("BRANCH_IDS")
            Dim dr As SqlDataReader
            dr = o.GetInCompletedStop
            dgInComplete.DataSource = dr
            dgInComplete.DataBind()
            dr.Close()
        End Sub
        Public Sub Sort(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindInCompleteStop(imgbtn.CommandName)
        End Sub
        Public Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
        '*********************************************************************
        ' SortAscending property is tracked in ViewState
        '*********************************************************************
        Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set
        End Property

    End Class

End Namespace
