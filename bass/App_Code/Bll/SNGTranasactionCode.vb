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
Friend Class SNGTransactionCode
    Friend Const OPEN_LOCK As Short = 1
    Friend Const RESET_TAMPER As Short = 2
    Friend Const RESET_USER_KEY As Short = 3
    Friend Const OPEN_ROUTE As Short = 4
    Friend Const GET_LAST_CODE As Short = 5
    Friend Const CLOSE_CODE As Short = 6
    Friend Const CLOSE_ROUTE As Short = 7
    Friend Const GET_LOCK_STATUS As Short = 8
    Friend Const GET_ATM_STATUS As Short = 9
    Friend Const GET_ATM_DESCRIPTION As Short = 10
    Friend Const CHANGE_ATM_DESCRIPTION As Short = 11
    Friend Const GET_ROUTE_DESCRIPTIION As Short = 12
    Friend Const GET_USER_STATUS As Short = 13
    Friend Const REASSIGN_CODE As Short = 14
    Friend Const OPEN_LOCK_NO_TOUCH_KEY As Short = 15
    Friend Const OPEN_ROUTE_NO_TOUCH_KEY As Short = 16
    Friend Const CLOSE_CODE_NO_TOUCH_KEY As Short = 17
    Friend Const REASSIGN_CODE_NO_TOUCH_KEY As Short = 18
    Friend Const OPEN_LOCK_NOW_2 As Short = 17
    Friend Const GET_USER_INFORMATION As Short = 20
    Friend Const GET_ATM_INFORMATION As Short = 21
    Friend Const GET_LAST_CODE_NO_TOUCH_KEY As Short = 22
    Friend Const OPEN_LOCK_NOW As Short = 23
    Friend Const RETURN_LAST_CODE_FOR_ATM As Short = 24
    Friend Const RETURN_OPEN_CODES_FOR_ATM As Short = 25
    Friend Const OPEN_LOCK_B As Short = 26
    Friend Const RESET_TAMPER_B As Short = 27
    Friend Const RESET_USER_TOUCH_KEY_B As Short = 28
    Friend Const GET_LAST_CODE_B As Short = 29
    Friend Const CLOSE_CODE_B As Short = 30
    Friend Const OPEN_LOCK_NO_TOUCH_KEY_B As Short = 31
    Friend Const GET_LAST_CODE_NO_TOUCH_KEY_B As Short = 32
    Friend Const OPEN_LOCK_NOW_B As Short = 33
    Friend Const OPEN_LOCK_NOW_2_B As Short = 34
    Friend Const RETURN_LAST_CODE_FOR_LOCK As Short = 35
    Friend Const RETURN_OPEN_CODES_FOR_LOCK As Short = 36
    Friend Const CLOSE_CODE_NO_TOUCH_KEY_B As Short = 37
End Class
