Imports System.Data
Imports System.Text
Namespace BASS
    Public Module GlobalValues
        Public ReadOnly REC_ADDED As String = "<b><i>Record saved successfully</i></b>"
        Public ReadOnly REC_MODIDIED As String = "<b><i>Record modified successfully</i></b>"
        Public ReadOnly REC_EXISTS As String = "<b><i><font color=red size=2>Record Already Exists</font></i></b>"
        Public ReadOnly REC_EXISTS_SLIP As String = "<b><i><font color=red size=2>Deposit Slip No. Already Exists</font></i></b>"
        Public ReadOnly REC_EXISTS_SEAL As String = "<b><i><font color=red size=2>Seal No. Already Exists</font></i></b>"
        Public ReadOnly REC_EXISTS_SLIP_SEAL As String = "<b><i><font color=red size=2>Deposit Slip No. and Seal No. Already Exists</font></i></b>"

        Public ReadOnly REC_EXISTS_DUP As String = "<b><i><font color=red size=2>Stop entry has already been made for this Stop Id.  </font></i></b><br>" & "<b><i><font color=red size=2> Click on ""Yes"" to enter another entry of the same stop or Click ""No"" to Cancel</font></i></b>"
        Public ReadOnly REC_EXISTS_TIME As String = "<b><i><font color=red size=2>Time Already Exists</font></i></b>"
        Public ReadOnly PAGE_SIZE As Int16 = 20
        Public ReadOnly TitleOfPage As String = "Error Message"
        Public ReadOnly COMMA As Char = ","
        Public ReadOnly SINGLEQUOTE As String = "'"
        Public ReadOnly DOOUBLEQUOTE As String = "''"
        Public ReadOnly EMPTY As Char = ""
        Public ReadOnly SCRIPT_OPEN_TAG As String = "<SCRIPT>"
        Public ReadOnly SCRIPT_CLOSE_TAG As String = "</SCRIPT>"
        Public ReadOnly IMAGE_UP As String = "/../../images/up.gif"
        Public ReadOnly IMAGE_DOWN As String = "/../../images/down.gif"
        Public ReadOnly IMAGE_UP1 As String = "../images/up.gif"
        Public ReadOnly IMAGE_DOWN1 As String = "../images/down.gif"

        Public ReadOnly DELETE_FAILED As String = "Database Rules Error: <br> The Data that you have attempted to delete is used in other tables in the database.  <br>You must remove the reference from the other tables before you can delete this value."
        Public ReadOnly PROEJCT_SOURCE As String = "Cash Management System"
        Public ReadOnly ERROR_PAGE As String = "../ErrMessage.aspx"
        Public ReadOnly ERROR_PAGE1 As String = "../../ErrMessage.aspx"
        Public ReadOnly CREATED_DATETIME As String = "Created Date/Time"
        Public ReadOnly MODIFIED_DATETIME As String = "Modified Date/Time"
        Public ReadOnly AUTO_ID As String = "Auto ID"
        Public ReadOnly BLANK_PAGE As String = "../blank.aspx"
        Public ReadOnly EDIT_RECORD As String = "Edit"
        Public ReadOnly APPROVE_RECORD As String = "Approve"
        Public ReadOnly MOUSEOVERCOLOUR As String = "#ffff33"
        Public ReadOnly caseSensitiveKeySort As Boolean = False
        Public ReadOnly functionName As String = "KeySortDropDownList_onkeypress"

        Public ReadOnly ADD_RECORD As String = "Add New"
        Public ReadOnly CONTACT_ADMIN As String = "<b><i><font color=red size=2>Contact Adminstrator</font></i></b>"
        Public ReadOnly Field_Length As Int64 = 500
        Public ReadOnly Myremarks As Int64 = 4
        Public ReadOnly STAR As String = "<b><i><font color=red>*</font></i></b>"
        Public str, str1 As String
        Public ReadOnly CREATEDBY As String = "Created By"
        Public ReadOnly MODIFIEDBY As String = "Modified By"
        Public ReadOnly CREATEDON As String = "Created On"
        Public ReadOnly MODIFIEDON As String = "Modified On"

        Public ReadOnly DATE_CHECK As String = "return getdateValidation"
        Public ReadOnly ONLY_NUMBER As String = "javascript:if((event.keyCode < 48) ||(event.keyCode > 57)){alert('Only Enter Number');event.returnValue = false;}"
        Public ReadOnly ONLY_NUMBERWITHEnter As String = "javascript:if(((event.keyCode < 48)||(event.keyCode > 57))&&(event.keyCode !=13)){alert('Only Enter Number');event.returnValue = false;}"
        Public ReadOnly ONLY_TIME As String = "javascript:if((event.keyCode < 48) ||(event.keyCode > 58)){alert('Only Enter Time');event.returnValue = false;}"
        'Public ReadOnly DATE_NUMBER As String = "javascript:if((event.keyCode < 47) ||(event.keyCode > 57)) event.returnValue = false;"
        Public ReadOnly DATE_NUMBER As String = "javascript:if((event.keyCode < 47) ||(event.keyCode > 57)){alert('Only Enter DateFormate');event.returnValue = false;}"
        Public ReadOnly ONLY_INTEGER As String = "javascript:if((event.keyCode < 45) ||(event.keyCode > 57)){alert('Only Enter INTEGER');event.returnValue = false;}"

        Public ReadOnly AJXPATH_52 As String = "../Ajax/GH/52.ashx/_52?flmcallid="
        Public ReadOnly AJXPATH_53_54_64_55 As String = "../Ajax/GH/53_54_64_55.ashx/_53_54_64_55?flmcallid="
        Public ReadOnly AJXPATH_56_57_63_59_61 As String = "../Ajax/GH/56_57_63_59_61.ashx/_56_57_63_59_61?flmcallid="
        Public ReadOnly AJXPATH_History As String = "../../Ajax/GH/History_59.ashx/History_59?flmcallid="
        Public ReadOnly AJXPATH_Pending As String = "../../Ajax/GH/History_59.ashx/PendingCall?flmcallid="
        Public ReadOnly METHOD As String = "POST"
        Public ReadOnly CLOSE_WINDOW As String = "javascript:window.close();"


        ' Declared for Shipment Search
        'Public SearchStrForShipment As String
        'Public SearchStrForShipmentDtl As String
        Public sGlbSearch As String

    End Module

    Public Module GlobelFunction
        Public Sub SetGridColour(ByRef e As System.Web.UI.WebControls.DataGridItemEventArgs)
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub

        ' Function Created for Hotkeylist on pages  
        Public Function HotkeylistAll(ByVal keyCase As Integer, ByVal cscid As Integer)
            Dim str As StringBuilder = New StringBuilder
            Select Case keyCase

                '*****************101 to 103 is ATM Handed Over *****************'

                Case 101 'Listing ATM Handed Over Information 
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>Search : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp;<span class='normalTextsmaller'>Add : <b>ALT+A</b></span>")

                Case 102 'Adding ATM Handed Over Information 
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Submit : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Submit and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    If cscid.Equals(CInt(ConfigurationManager.AppSettings("cscadminid"))) Then
                        str.Append("<span class='normalTextsmaller'>Approve & Exit : <b>ALT+P ;</b></span>&nbsp;")
                    End If
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C</b></span>")

                Case 103 'Approve ATM Handed Over (Only For CSC Admin)
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Approve : <b>ALT+A ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Approve and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Reject : <b>ALT+R ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C ;</b></span>")



                    '************ 201 to 203 is ATM On Hold****************'


                Case 201 'Listing ATM On Hold Information 
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>Search : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp;<span class='normalTextsmaller'>Add : <b>ALT+A</b></span>")

                Case 202 'Adding ATM On Hold Information 
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Submit : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Submit and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    If cscid.Equals(CInt(ConfigurationManager.AppSettings("cscadminid"))) Then
                        str.Append("<span class='normalTextsmaller'>Approve : <b>ALT+A ;</b></span>&nbsp;")
                        str.Append("<span class='normalTextsmaller'>Approve & Exit : <b>ALT+P ;</b></span>&nbsp;")
                    End If
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C</b></span>")

                Case 203 'Approve ATM On Hold (Only For CSC Admin)
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Approve : <b>ALT+A ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Approve and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Reject : <b>ALT+R ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C ;</b></span>")


                    '************ 301 to 303 is ATM On Resume****************'


                Case 301 'Listing ATM On Resume Information 
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>Search : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp;<span class='normalTextsmaller'>Add : <b>ALT+A</b></span>")

                Case 302 'Adding ATM On Resume Information 
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Submit : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Submit and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    If cscid.Equals(CInt(ConfigurationManager.AppSettings("cscadminid"))) Then
                        str.Append("<span class='normalTextsmaller'>Approve : <b>ALT+A ;</b></span>&nbsp;")
                        str.Append("<span class='normalTextsmaller'>Approve & Exit : <b>ALT+P ;</b></span>&nbsp;")
                    End If
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C</b></span>")

                Case 303 'Approve ATM On Resume (Only For CSC Admin)
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Approve : <b>ALT+A ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Approve and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Reject : <b>ALT+R ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C ;</b></span>")

                Case 401 'Approving ATM Taken Over
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Approve : <b>ALT+A ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Approve and Exit : <b>ALT+P ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Reject : <b>ALT+R ;</b></span>&nbsp;")
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C ;</b></span>")

                Case 402 'Edit ATM Taken Over
                    str.Append("<span class='normalTextSmaller'><font color='red'><b>*</b></font>&nbsp; Submit : <b>ALT+S ;</b></span>")
                    str.Append("&nbsp; <span class='normalTextsmaller'>Submit and Exit : <b>ALT+E ;</b></span>&nbsp;")
                    If cscid.Equals(CInt(ConfigurationManager.AppSettings("cscadminid"))) Then
                        str.Append("<span class='normalTextsmaller'>Approve : <b>ALT+A ;</b></span>&nbsp;")
                        str.Append("<span class='normalTextsmaller'>Approve & Exit : <b>ALT+P ;</b></span>&nbsp;")
                    End If
                    str.Append("<span class='normalTextsmaller'>Cancel : <b>ALT+C</b></span>")

                Case Else
                    str.Append("")
            End Select
            Return str.ToString
        End Function
    End Module

End Namespace
