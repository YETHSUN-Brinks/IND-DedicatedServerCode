'*******************************************************************
'Created By     : Shyam Saraf
'Created On     : 07/12/2005
'Modified By    : 
'Modified On    : 
'Path           :
'Version        : 1.0
'Description    : This is a source code file 
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************

'
' This Class is reponsible for Represeting DataSet 
' which has transaction and Decrition Table Based On SNG Version 2.14

Imports System.data
Public Class SNGTransLinkTables
    Friend Shared Function SNGLinkTransactionTable() As DataSet
        Dim dsSNGLinkTransTables As New DataSet
        'Transaction table 
        Dim dtTransReqInfo As DataTable = New DataTable("dtTransReqInfo")
        Dim dtTransReqDesc As DataTable = New DataTable("dtTransReqDesc")
        dtTransReqInfo.Columns.Add("transCode", GetType(Short))
        dtTransReqInfo.Columns.Add("retCode", GetType(Short))
        dtTransReqInfo.Columns.Add("posted", GetType(Integer))
        dtTransReqInfo.Columns.Add("reqCount", GetType(Short))
        dtTransReqInfo.Columns.Add("dispId", GetType(String))
        dtTransReqInfo.Columns.Add("lockId", GetType(String))
        dtTransReqInfo.Columns.Add("atmId", GetType(String))
        dtTransReqInfo.Columns.Add("userId", GetType(String))
        dtTransReqInfo.Columns.Add("routeId", GetType(String))
        dtTransReqInfo.Columns.Add("tkId", GetType(String))
        dtTransReqInfo.Columns.Add("operDate", GetType(String))
        dtTransReqInfo.Columns.Add("operHour", GetType(String))
        dtTransReqInfo.Columns.Add("operHourLimit", GetType(String))
        dtTransReqInfo.Columns.Add("lockStat", GetType(String))
        dtTransReqInfo.Columns.Add("statRet", GetType(String))
        dtTransReqInfo.Columns.Add("operCode", GetType(String))
        dtTransReqInfo.Columns.Add("operRet", GetType(String))
        dtTransReqInfo.Columns.Add("operResult", GetType(String))
        dtTransReqInfo.Columns.Add("spare", GetType(String))


        'Description Table
        dtTransReqDesc.Columns.Add("spare1", GetType(String))
        dtTransReqDesc.Columns.Add("transCode", GetType(Short))
        dtTransReqDesc.Columns.Add("retCode", GetType(Short))
        dtTransReqDesc.Columns.Add("posted", GetType(Integer))
        dtTransReqDesc.Columns.Add("reqCount", GetType(Short))
        dtTransReqDesc.Columns.Add("dispId", GetType(String))
        dtTransReqDesc.Columns.Add("lockId", GetType(String))
        dtTransReqDesc.Columns.Add("atmId", GetType(String))
        dtTransReqDesc.Columns.Add("userId", GetType(String))
        dtTransReqDesc.Columns.Add("routeId", GetType(String))
        dtTransReqDesc.Columns.Add("tkId", GetType(String))
        dtTransReqDesc.Columns.Add("desc", GetType(String))
        dtTransReqDesc.Columns.Add("spare2", GetType(String))


        dsSNGLinkTransTables.Tables.Add(dtTransReqInfo)
        dsSNGLinkTransTables.Tables.Add(dtTransReqDesc)

        Return dsSNGLinkTransTables
    End Function
End Class
