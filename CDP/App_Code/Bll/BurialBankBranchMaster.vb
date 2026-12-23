Imports Microsoft.VisualBasic
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class BurialBankBranchMaster

        Public Location As String = ""
        Public SOL_ID As Integer = 0
        Public RTGS_Code As String = ""
        Public Address1 As String = ""
        Public Address2 As String = ""
        Public Address3 As String = ""
        Public ServiceBranch As String = ""
        Public ProductBifurcation As String = ""
        Public MICR_Non_MICR As String = ""
        Public teleohoneno As String = ""
        Public faxno As String = ""
        Public burialBankID As Integer = 0
        Public stateID As Integer = 0
        Public burialBankBranchID As Integer = 0
        Public addedby As Integer = 0

        Public Function GetBurialBank() As DataSet

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetBurialBank", Nothing)

        End Function

        Public Function GetAllStates() As DataSet

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetAllStates", Nothing)

        End Function

        Public Function GetBurialBankBranchMaster() As DataSet

            Dim sqlparam(3) As SqlParameter
            sqlparam(0) = New SqlParameter("@StateID", stateID)
            sqlparam(1) = New SqlParameter("@BurialBankID", burialBankID)
            sqlparam(2) = New SqlParameter("@location", Location)
            sqlparam(3) = New SqlParameter("@burialbankbranchid", burialBankBranchID)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), "SP_GetBurialBankBranchMaster", sqlparam)

        End Function

        Public Function InsertBurialBankBranch() As Integer

            Dim sqlparam(14) As SqlParameter
            sqlparam(0) = New SqlParameter("@Location", Location)
            sqlparam(1) = New SqlParameter("@SOL_ID", SOL_ID)
            sqlparam(2) = New SqlParameter("@RTGS_Code", RTGS_Code)
            sqlparam(3) = New SqlParameter("@StateID", stateID)
            sqlparam(4) = New SqlParameter("@BurialBankID", burialBankID)
            sqlparam(5) = New SqlParameter("@Address1", Address1)
            sqlparam(6) = New SqlParameter("@Address2", Address2)
            sqlparam(7) = New SqlParameter("@Address3", Address3)
            sqlparam(8) = New SqlParameter("@ServiceBranch", ServiceBranch)
            sqlparam(9) = New SqlParameter("@ProductBifurcation", ProductBifurcation)
            sqlparam(10) = New SqlParameter("@MICR_Non_MICR", MICR_Non_MICR)
            sqlparam(11) = New SqlParameter("@teleohoneno", teleohoneno)
            sqlparam(12) = New SqlParameter("@faxno", faxno)
            sqlparam(13) = New SqlParameter("@addedby", addedby)
            sqlparam(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBurialBankBranch", sqlparam)
            Return sqlparam(14).Value

        End Function

        Public Function UpdateBurialBankBranch() As Integer

            Dim sqlparam(15) As SqlParameter
            sqlparam(0) = New SqlParameter("@Location", Location)
            sqlparam(1) = New SqlParameter("@SOL_ID", SOL_ID)
            sqlparam(2) = New SqlParameter("@RTGS_Code", RTGS_Code)
            sqlparam(3) = New SqlParameter("@StateID", stateID)
            sqlparam(4) = New SqlParameter("@BurialBankID", burialBankID)
            sqlparam(5) = New SqlParameter("@Address1", Address1)
            sqlparam(6) = New SqlParameter("@Address2", Address2)
            sqlparam(7) = New SqlParameter("@Address3", Address3)
            sqlparam(8) = New SqlParameter("@ServiceBranch", ServiceBranch)
            sqlparam(9) = New SqlParameter("@ProductBifurcation", ProductBifurcation)
            sqlparam(10) = New SqlParameter("@MICR_Non_MICR", MICR_Non_MICR)
            sqlparam(11) = New SqlParameter("@teleohoneno", teleohoneno)
            sqlparam(12) = New SqlParameter("@faxno", faxno)
            sqlparam(13) = New SqlParameter("@addedby", addedby)
            sqlparam(14) = New SqlParameter("@burialbankbranchid", burialBankBranchID)
            sqlparam(15) = New SqlParameter("@RetValue", SqlDbType.Int)
            sqlparam(15).Direction = ParameterDirection.ReturnValue

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateBurialBankBranch", sqlparam)
            Return sqlparam(15).Value

        End Function

    End Class


End Namespace