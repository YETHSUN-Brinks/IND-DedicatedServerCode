Imports System.Data
Namespace Cencon
    Public Class Transactions
        Inherits System.ComponentModel.Component
        Public _istimeout As Boolean
#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Component overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region
        Public Overloads Property istimeout() As Boolean
            Get
                Return _istimeout
            End Get
            Set(ByVal Value As Boolean)
                _istimeout = Value
            End Set
        End Property

        Public Overloads Function OpenLock(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet
            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.OPEN_LOCK)
            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function

        Public Overloads Function ClockLock(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.CLOSE_LOCK)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function GetLastCombo(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.LAST_COMBO)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function DispatchRoute(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.DISPATCH_ROUTE)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function CloseRoute(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.CLOSE_ROUTE)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function GetRouteOpenLocks(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.GET_ROUTE_OPEN_LOCKS)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function GetRouteLocks(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.GET_ROUTE_LOCKS)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function ReassignLock(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.REASSIGN_LOCK)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function ReassignRoute(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.REASSIGN_ROUTE)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function DispatchRouteConditional(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.DISPATCH_ROUTE_CONDITIONAL)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function

        'Public Overloads Function CloseRouteWithKeys(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

        '    Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.CLOSE_ROUTE_WITH_KEYS)

        '    Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        'End Function
        Public Overloads Function GetNickName(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.GET_NIKE_NAME)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function ChangeNickName(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.CHANGE_NICKNAME)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function GetLockDescription(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.GET_LOCK_DESCRIPTION)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function ChangeLockDescription(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.CHANGE_LOCK_DESCRIPTION)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function DispatchRouteSubLocks(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.DISPATCH_ROUTE_CONDITIONAL_SUBLOCKS)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function DispatchrouteConditionalSublocks(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.DISPATCH_ROUTE_CONDITIONAL_SUBLOCKS)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function GetNumberSublocks(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.GET_NUMBER_SUBLOCKS)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Public Overloads Function GetLockName(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet

            Call SetTransCode(dsCenconLinkDataSet, CENCON_TRANS_TransactionCodes.GET_LOCK_NAME)

            Return ReadWriteCenconData(dsCenconLinkDataSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
        End Function
        Private Sub SetTransCode(ByRef ds As DataSet, ByVal TransCode As Short)
            Dim rrow As DataRow
            For Each rrow In ds.Tables(0).Rows
                rrow(0) = TransCode
            Next
        End Sub
        Private Function ReadWriteCenconData(ByVal dsCenconLinkDataTableSet As DataSet, ByVal TempDirectoryPath As String, ByVal CENCONServerDirectoryPath As String, ByVal CENCONInputFileExtention As String, ByVal CENCONOutputFileExtention As String) As DataSet
            Dim rw As New ReadWriteCenconFiles
            ' Try
            rw.WriteToFile(dsCenconLinkDataTableSet, TempDirectoryPath, CENCONServerDirectoryPath, CENCONInputFileExtention, CENCONOutputFileExtention)
            istimeout = rw.commit()
            If rw.Commited Then
                Return rw.GetDataFromFile()
            End If
            ' Catch ex As Exception
            ' Finally
            'rw.Dispose()
            'dsCenconLinkDataTableSet.Dispose()
            '    End Try
        End Function
    End Class
End Namespace

