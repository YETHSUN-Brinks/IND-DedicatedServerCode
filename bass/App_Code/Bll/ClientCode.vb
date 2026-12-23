Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient

Public Class ClientCode

    Public StopID As Integer
    Public BillToCustomerID As Integer
    Public CustomerID As Integer
    Public ClientCode As String
    Public IsDeleted As Integer
    Public AddedOn As DateTime
    Public AddedBy As Integer '24022016

    Public Function GetClientCodes() As DataSet

        Dim sqlParams(1) As SqlParameter

        sqlParams(0) = New SqlParameter("@BillToCustomerID", BillToCustomerID)
        sqlParams(1) = New SqlParameter("@CustomerID", CustomerID)

        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetClientCodes", sqlParams)

    End Function

    Public Function GetClientCodesByStop() As DataSet

        Dim sqlParams(0) As SqlParameter

        sqlParams(0) = New SqlParameter("@Stopid", StopID)

        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetStopClientCode", sqlParams)

    End Function

    Public Function UpdateClientCode() As Boolean

        Dim sqlParams(3) As SqlParameter

        sqlParams(0) = New SqlParameter("@BillToCustomerID", BillToCustomerID)
        sqlParams(1) = New SqlParameter("@CustomerID", CustomerID)
        sqlParams(2) = New SqlParameter("@ClientCode", ClientCode)
        sqlParams(3) = New SqlParameter("@addedby", AddedBy)
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateClientCode", sqlParams)

    End Function

 Public Function IsClientCodeUsed() As DataSet

        Dim sqlParams(0) As SqlParameter


        'sqlParams(0) = New SqlParameter("@Billtocustomerid", BillToCustomerID)
        'sqlParams(1) = New SqlParameter("@Customerid", CustomerID)
        sqlParams(0) = New SqlParameter("@ClientCode", ClientCode)
      

        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_IsClientCodeUsed", sqlParams)

    End Function




End Class
