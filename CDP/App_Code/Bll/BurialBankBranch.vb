Imports Microsoft.VisualBasic
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class BurialBankBranch

        Public branchID As Integer = 0
        Public burialBankID As Integer = 0
        Public stateID As Integer = 0
        Public burialBankBranchID As String = ""
        Public addedby As Integer = 0

        Public Function GetBurialBank() As DataSet

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetBurialBank", Nothing)

        End Function

        Public Function GetBurialBankBranch() As DataSet

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@BranchID", branchID)
            sqlparam(1) = New SqlParameter("@BurialBankID", burialBankID)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetBurialBankBranch", sqlparam)

        End Function

        Public Function GetBurialBranchMapping() As DataSet

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@BranchID", branchID)
            sqlparam(1) = New SqlParameter("@BurialBankID", burialBankID)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetBurialBranchMapping", sqlparam)

        End Function

        Public Function GetBurialBranchMappingSummary() As DataSet

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@BranchID", branchID)
            sqlparam(1) = New SqlParameter("@BurialBankID", burialBankID)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetBurialBranchMappingSummary", sqlparam)

        End Function

        Public Function UpdateBurialBranchMapping() As Integer

            Dim sqlparam(4) As SqlParameter
            sqlparam(0) = New SqlParameter("@BranchID", branchID)
            sqlparam(1) = New SqlParameter("@BurialBankID", burialBankID)
            sqlparam(2) = New SqlParameter("@BurialBankBranchIDs", burialBankBranchID)
            sqlparam(3) = New SqlParameter("@addedby", addedby)
            sqlparam(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateBurialBranchMapping", sqlparam)
            Return sqlparam(4).Value

        End Function

    End Class


End Namespace