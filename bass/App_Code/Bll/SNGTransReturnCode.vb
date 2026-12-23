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
' This Class is reponsible for Represeting Transaction Return Code 
' which has transaction and Decrition Table Based On SNG Version 2.14
Public Class SNGTransReturnCode
    Public Const TRANS_SUCCESSFUL As Short = 0
    Public Const TRANS_ERROR_INVALID_TRANSACTION_CODE As Short = 1
    Public Const TRANS_ERROR_INVALID_DISPATCHER As Short = 2
    Public Const TRANS_ERROR_INVALID_ATM_ID As Short = 3
    Public Const TRANS_ERROR_INVALID_USER_ID As Short = 4
    Public Const TRANS_ERROR_INVALID_TK_ID As Short = 5
    Public Const TRANS_ERROR_INVALID_TK_COMMAND As Short = 6
    Public Const TRANS_ERROR_INVALID_USER_TYPE As Short = 7
    Public Const TRANS_ERROR_INVALID_OPER_DATE As Short = 8
    Public Const TRANS_ERROR_INVALID_OPER_HOUR As Short = 9
    Public Const TRANS_ERROR_INVALID_OPER_HOUR_LIMIT As Short = 10
    Public Const TRANS_ERROR_INVALID_LOCK_STAT As Short = 11
    Public Const TRANS_ERROR_DUPLICATE_OP_CODE As Short = 12
    Public Const TRANS_ERROR_INVALID_ROUTE_ID As Short = 13
    Public Const TRANS_ERROR_LAST_CODE_NOT_FOUND As Short = 14
    Public Const TRANS_ERROR_INVALID_OP_CODE As Short = 15
    Public Const TRANS_ERROR_INVALID_OPER_RESULT As Short = 16
    Public Const TRANS_ERROR_INVALID_OPER_CLOSE As Short = 17
    Public Const TRANS_ERROR_INVALID_LOCK_ID As Short = 18
    Public Const TRANS_ERROR_INVALID_DESCRIPTION As Short = 19
    Public Const TRANS_ERROR_INVALID_USER_LEVEL As Short = 20
    Public Const TRANS_ERROR_NO_ATM_ASSIGNED As Short = 21
    Public Const TRANS_ERROR_NO_LOCKS_ASSIGNED As Short = 22
End Class
