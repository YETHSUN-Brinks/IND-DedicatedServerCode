Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.ServiceModel.Activation
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Collections.Generic
Imports System.Data



<ServiceContract(Namespace:="")> _
<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Allowed)> _
Public Class MasterPageService
    Inherits System.Web.UI.Page

    Dim branchids As String

    <OperationContract()> _
    Public Sub DoWork()
        ' Add your operation implementation here
    End Sub

    <OperationContract()> _
    Public Function GetAtmLockOpenXml(ByVal path As String) As List(Of MasterPageClass)
        Dim AtmLockOpenXmlList As New List(Of MasterPageClass)
        'Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockOpen.xml"
        'Dim path As String = "http://10.195.20.215/BASS/BAXML/AtmLockOpen.xml"
        'Dim ds As New DataSet
        'ds.ReadXml(path & "/BASS/BAXML/AtmLockOpen.xml")

        'If ds.Tables.Count > 0 Then
        '    Dim Qty As Integer
        '    For x As Integer = 0 To ds.Tables(0).Rows.Count - 1
        '        Qty = IIf(IsDBNull(ds.Tables(0).Rows(x).Item("Qty")), 0, ds.Tables(0).Rows(x).Item("Qty"))
        '        AtmLockOpenXmlList.Add(New MasterPageClass With {.qty = Qty})
        '    Next
        'Else
        AtmLockOpenXmlList.Add(New MasterPageClass With {.qty = 0})
        'End If

        Return AtmLockOpenXmlList
    End Function

    <OperationContract()> _
   Public Function GetAtmLockCloseXml(ByVal path As String) As List(Of MasterPageClass)
        Dim AtmLockCloseXmlList As New List(Of MasterPageClass)
        ''Dim path As String = "http://10.195.20.215/BASS/BAXML/AtmLockReasign.xml" 
        ''Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BAXML/AtmLockReasign.xml"

        'Dim ds As New DataSet
        'ds.ReadXml(path & "/BASS/BAXML/AtmLockClose.xml")


        'If ds.Tables.Count > 0 Then
        '    Dim Qty As Integer
        '    For x As Integer = 0 To ds.Tables(0).Rows.Count - 1
        '        Qty = IIf(IsDBNull(ds.Tables(0).Rows(x).Item("Qty")), 0, ds.Tables(0).Rows(x).Item("Qty"))
        '        AtmLockCloseXmlList.Add(New MasterPageClass With {.qty = Qty})
        '    Next
        'Else
        AtmLockCloseXmlList.Add(New MasterPageClass With {.qty = 0})
        'End If


        Return AtmLockCloseXmlList
    End Function

    <OperationContract()> _
  Public Function GetAtmLockReassignXml(ByVal path As String) As List(Of MasterPageClass)
        Dim AtmLockCloseXmlList As New List(Of MasterPageClass)
        'Dim path As String = "http://10.195.20.215/BASS/BAXML/AtmLockReasign.xml" 
        'Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BAXML/AtmLockReasign.xml"

        'Dim ds As New DataSet
        'ds.ReadXml(path & "/BASS/BAXML/AtmLockReasign.xml")


        'If ds.Tables.Count > 0 Then
        '    Dim Qty As Integer
        '    For x As Integer = 0 To ds.Tables(0).Rows.Count - 1
        '        Qty = IIf(IsDBNull(ds.Tables(0).Rows(x).Item("Qty")), 0, ds.Tables(0).Rows(x).Item("Qty"))
        '        AtmLockCloseXmlList.Add(New MasterPageClass With {.qty = Qty})
        '    Next
        'Else
        AtmLockCloseXmlList.Add(New MasterPageClass With {.qty = 0})
        'End If


        Return AtmLockCloseXmlList
    End Function


    <OperationContract()> _
    Public Function CreateSessionInService(ByVal userid As Integer) As String
        Dim ds As New DataSet
        Dim branchids As String = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select branchids from T_Usermst where userid = " & userid)
        'Session("BRANCH_IDS") = " where branchid in (" & branchids & ")"
        branchids = " where branchid in (" & branchids & ")"
        Session("BRANCH_IDS") = branchids
        Return branchids
        'ds = Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select branchids from T_Usermst where userid = " & userid)
        'Session("BRANCH_IDS") = ds.Tables(0).Rows(0).Item("branchids")
    End Function
    <OperationContract()> _
    Public Function GetPermissonInService(ByVal pagename As String, ByVal GroupId As Integer) As Integer

        Dim sqlParams(3) As SqlParameter
        Dim RetValue As Integer
        sqlParams(0) = New SqlParameter(("@PageName"), pagename)
        sqlParams(1) = New SqlParameter(("@groupid"), GroupId)
        sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
        RetValue = sqlParams(2).Value
        Session("IsAddAllowed") = (RetValue And 2) / 2
        Session("IsEditAllowed") = (RetValue And 4) / 4
        Session("IsDeleteAllowed") = (RetValue And 8) / 8
        Session("IsApproveAllowed") = (RetValue And 16) / 16
        Session("IsRejectAllowed") = (RetValue And 32) / 32
        Session("IsCopyAllowed") = (RetValue And 64) / 64
        Session("IsAddAtmAllowed") = (RetValue And 128) / 128
        Session("IsAddStopAllowed") = (RetValue And 256) / 256
        Session("IsCompleteAllowed") = (RetValue And 512) / 512
        Session("IsCloseRouteAllowed") = (RetValue And 1024) / 1024
        Session("IsBreakDown") = (RetValue And 4096) / 4096
        Session("IsCancelAtm") = (RetValue And 8192) / 8192
        Session("IsAssignAtmOffAllowed") = (RetValue And 32768) / 32768
        Session("IsAtmLockInformationAllowed") = (RetValue And 65536) / 65536
        Session("IsAtmAccessoriesAllowed") = (RetValue And 131072) / 131072
        Session("IsTransferTakeoverAllowed") = (RetValue And 262144) / 262144
        Session("IsAddAdhocATMAllowed") = (RetValue And 524288) / 524288
        Session("IsFinalizeAllow") = (RetValue And 1048576) / 1048576
        Session("IsAtmTransfer") = (RetValue And 2097152) / 2097152
        Session("IsReOpen") = (RetValue And 4194304) / 4194304
        Session("IsCheckIn") = (RetValue And 536870912) / 536870912
        Session("IsCheckOut") = (RetValue And 1073741824) / 1073741824
        sqlParams = Nothing
        Return RetValue
    End Function

    <OperationContract()> _
    Public Function GetSessionValue() As String
        Dim str As String
        str = Session("BRANCH_IDS")
        Return str
    End Function
End Class
