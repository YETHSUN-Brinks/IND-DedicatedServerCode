Imports System.data
Namespace Cencon
    Public Class CenconTransTables
        Public Function CenconTransactionTable() As DataSet
            Dim dsCenconTransTables As New DataSet
            Dim dtCenconTrans As DataTable = New DataTable("dtCenconTransTransReqInfo")
            Dim dtCenconAlterTrans As DataTable = New DataTable("dtCenconAlternateTrans")
            dtCenconTrans.Columns.Add("transCode", GetType(Short))
            dtCenconTrans.Columns.Add("rc", GetType(Short))
            dtCenconTrans.Columns.Add("posted", GetType(Integer))
            dtCenconTrans.Columns.Add("lMode", GetType(Short))
            dtCenconTrans.Columns.Add("seq", GetType(Short))
            dtCenconTrans.Columns.Add("callType", GetType(Short))
            dtCenconTrans.Columns.Add("audit", GetType(Short))
            dtCenconTrans.Columns.Add("lockName", GetType(String))
            dtCenconTrans.Columns.Add("route", GetType(String))
            dtCenconTrans.Columns.Add("coverCe", GetType(String))
            dtCenconTrans.Columns.Add("lockSer", GetType(String))
            dtCenconTrans.Columns.Add("id", GetType(String))
            dtCenconTrans.Columns.Add("flmid", GetType(String))
            dtCenconTrans.Columns.Add("flm2id", GetType(String))
            dtCenconTrans.Columns.Add("combo", GetType(String))
            dtCenconTrans.Columns.Add("combo2", GetType(String))
            dtCenconTrans.Columns.Add("seal", GetType(String))
            dtCenconTrans.Columns.Add("newFlmId", GetType(String))
            dtCenconTrans.Columns.Add("newFlm2Id", GetType(String))
            dtCenconTrans.Columns.Add("nickName", GetType(String))
            dtCenconTrans.Columns.Add("subAuth", GetType(String))
            dtCenconTrans.Columns.Add("subOpen", GetType(String))
            dtCenconTrans.Columns.Add("subClosed", GetType(String))
            dtCenconTrans.Columns.Add("numSub", GetType(String))
            dtCenconTrans.Columns.Add("sealExpansion", GetType(String))
            dtCenconTrans.Columns.Add("expand", GetType(String))


            dtCenconAlterTrans.Columns.Add("transCode", GetType(Short))
            dtCenconAlterTrans.Columns.Add("rc", GetType(Short))
            dtCenconAlterTrans.Columns.Add("posted", GetType(Integer))
            dtCenconAlterTrans.Columns.Add("lMode", GetType(Short))
            dtCenconAlterTrans.Columns.Add("nas1", GetType(Short))
            dtCenconAlterTrans.Columns.Add("nas2", GetType(Short))
            dtCenconAlterTrans.Columns.Add("reserved", GetType(Short))
            dtCenconAlterTrans.Columns.Add("lockName", GetType(String))
            dtCenconAlterTrans.Columns.Add("nal", GetType(String))
            dtCenconAlterTrans.Columns.Add("Id", GetType(String))
            dtCenconAlterTrans.Columns.Add("na2", GetType(String))
            dtCenconAlterTrans.Columns.Add("description", GetType(String))
            dtCenconAlterTrans.Columns.Add("na3", GetType(String))


            dsCenconTransTables.Tables.Add(dtCenconTrans)
            dsCenconTransTables.Tables.Add(dtCenconAlterTrans)

            Return dsCenconTransTables
        End Function
    End Class
End Namespace
