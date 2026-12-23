Imports System
Imports System.Data
Imports System.Configuration
Imports System.web
Imports System.web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Data.SqlClient

Namespace BASS

    Partial Class LookUp
        Inherits System.Web.UI.Page


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim Flag As String = Request("flag")
            Dim IsCustodian As String = Request("IsCustodian")
            Dim RunTypeID As String = Request("rid")
            If Flag = "BillingCustomer" Then
                Call GetBillingCustomer()
            ElseIf Flag = "Customer" Then
                Call GetCustomer()
            ElseIf Flag = "Stop" Then
                Call GetStop()
            ElseIf Flag = "Atm" Then
                Call GetAtm()
            ElseIf Flag = "AtmSite" Then
                Call GetAtmSite()
            End If
        End Sub

        Private Sub GetBillingCustomer()
            Dim keyword As String = Request("k")
            Dim Mode As String = Request("Mode")
            Dim ReturnTextbox As String = Request("TB")
            Dim MyDiv As String = Request("MyDiv")
            Dim CustomerId As String = Request("cid")
            Dim RunTypeID As String = Request("rid")
            '''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim Customer As String = Request("cust")
            Dim BillCustomer As String = Request("billcust")
            '''''''''''''''''''''''''''''''''''''''''''''''''''


            If keyword IsNot Nothing AndAlso Mode IsNot Nothing AndAlso keyword.Trim().Length > 0 Then
                Dim sql As String = Nothing

                Dim Ds As New DataSet


                Ds.ReadXml(Server.MapPath("~/XMLMasters/BillToCustomer.xml"))

                If Ds IsNot Nothing AndAlso Ds.Tables.Count > 0 Then
                    Dim dv As New DataView(Ds.Tables(0))


                    dv.RowFilter = String.Format("billtocustomer like '%" & Request("k") & "%'")


                    dv.Sort = "billtocustomer"

                    'Dim data As Integer = 0

                    For Each row As DataRowView In dv
                        'If data < 3 Then
                        'Data = Data + 1
                        Dim mydata As String = row(1).ToString
                        Dim myvalue As String = row(0).ToString

                        If dv.Count = 1 Then
                            Response.Write("<input type=hidden name='hdnatmid' value=" & myvalue & ">")
                        End If

                        If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                            If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then
                                'Response.Write("<div  class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtBillCust" & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "" & mydata & "" & "</div>")
                                Response.Write("<div  class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtBillCust" & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "" & mydata & "" & "</div>")
                            Else
                                'Response.Write("<div class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtBillCust" & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                                Response.Write("<div class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtBillCust" & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                            End If
                        Else
                            Response.Write("<div><font size='2' face='Tahoma'>" + mydata + "</font></div>")
                        End If
                        'End If
                    Next
                End If
                Ds.Dispose()

            End If
        End Sub

        Private Sub GetAtmSite()
            Dim keyword As String = Request("k")
            Dim Mode As String = Request("Mode")
            Dim ReturnTextbox As String = Request("TB")
            Dim MyDiv As String = Request("MyDiv")
            Dim BillCustomerId As String = Request("cid")
            Dim branchid As String = Request("br")

            '''''''''''''''''''''''''''''''''''''''''''''''''''
            'Dim CustomerId As String = Request("custid")
            'Dim Customer As String = Request("cust")
            '''''''''''''''''''''''''''''''''''''''''''''''''''

            If keyword IsNot Nothing AndAlso Mode IsNot Nothing AndAlso keyword.Trim().Length > 0 Then
                Dim sql As String = Nothing

                Dim Ds As New DataSet
                Ds.ReadXml(Server.MapPath("~/XMLMasters/AtmSite.xml"))

                If Ds IsNot Nothing AndAlso Ds.Tables.Count > 0 Then
                    Dim dv As New DataView(Ds.Tables(0))

                    Dim strqry As New StringBuilder

                    dv.RowFilter = String.Format("atmsite like '%" & Request("k") & "%' and branchid=" & branchid.ToString & strqry.ToString & "")
                    dv.Sort = "atmsite"

                    Dim dt As New DataTable
                    'dt = dv.ToTable(True)
                    dt = dv.ToTable(True, "atmsite", "atmsiteid")

                    'For Each row As DataRowView In dv
                    For Each row As DataRow In dt.Rows
                        Dim mydata As String = row(0).ToString
                        Dim myvalue As String = row(1).ToString

                        If dv.Count = 1 Then
                            Response.Write("<input type=hidden name='hdnatmid' value=" & myvalue & ">")
                        End If

                        If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                            If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & "TxtSiteName" & "','HidSiteName" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" & "</div>")
                                Response.Write("<div  class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtSiteName" & "','HidSiteName" & "','" & mydata & "', '','" & myvalue & "');"">" & "" & mydata & "" & "</div>")
                            Else
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & "TxtSiteName" & "','HidSiteName" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                                Response.Write("<div class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtSiteName" & "','HidSiteName" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                            End If
                        Else
                            Response.Write("<div><font size='2' face='Tahoma'>" + mydata + "</font></div>")
                        End If
                    Next
                End If
                Ds.Dispose()

            End If
        End Sub

        Private Sub GetAtm()
            Dim keyword As String = Request("k")
            Dim Mode As String = Request("Mode")
            Dim ReturnTextbox As String = Request("TB")
            Dim MyDiv As String = Request("MyDiv")
            Dim BillCustomerId As String = Request("cid")
            Dim branchid As String = Request("br")

            '''''''''''''''''''''''''''''''''''''''''''''''''''
           Dim CustomerId As String = Request("custid")
            '''''''''''''''''''''''''''''''''''''''''''''''''''

            If keyword IsNot Nothing AndAlso Mode IsNot Nothing AndAlso keyword.Trim().Length > 0 Then
                Dim sql As String = Nothing

                Dim Ds As New DataSet
                Ds.ReadXml(Server.MapPath("~/XMLMasters/Atm.xml"))

                If Ds IsNot Nothing AndAlso Ds.Tables.Count > 0 Then
                    Dim dv As New DataView(Ds.Tables(0))
                    Dim strqry As New StringBuilder

                    If CustomerId > 0 Then
                        strqry.Append(" And bankid = " & CustomerId.ToString)
                    End If

                    dv.RowFilter = String.Format("atmnumber like '%" & Request("k") & "%' and branchid=" & branchid.ToString & strqry.ToString & "")
                    dv.Sort = "atmnumber"
                    Dim dt As New DataTable
                    'dt = dv.ToTable(True)
                    dt = dv.ToTable(True, "atmnumber", "atmid")

                    'For Each row As DataRowView In dv
                    For Each row As DataRow In dt.Rows
                        Dim mydata As String = row(0).ToString
                        Dim myvalue As String = row(1).ToString

                        If dv.Count = 1 Then
                            Response.Write("<input type=hidden name='hdnatmid' value=" & myvalue & ">")
                        End If

                        If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                            If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & "TxtAtm" & "','HidAtmid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                                Response.Write("<div  class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtAtm" & "','HidAtmid" & "','" & mydata & "', '','" & myvalue & "');"">" & "" & mydata & "" & "</div>")
                            Else
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & "TxtAtm" & "','HidAtmid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                Response.Write("<div class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtAtm" & "','HidAtmid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                            End If
                        Else
                            Response.Write("<div><font size='2' face='Tahoma'>" + mydata + "</font></div>")
                        End If
                    Next
                End If
                Ds.Dispose()

            End If
        End Sub


        Private Sub GetStop()
            Dim keyword As String = Request("k")
            Dim Mode As String = Request("Mode")
            Dim ReturnTextbox As String = Request("TB")
            Dim MyDiv As String = Request("MyDiv")
            Dim BillCustomerId As String = Request("cid")
            Dim branchid As String = Request("br")
            Dim RunTypeID As String = Request("rid")

            '''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim CustomerId As String = Request("custid")
            '''''''''''''''''''''''''''''''''''''''''''''''''''

            If keyword IsNot Nothing AndAlso Mode IsNot Nothing AndAlso keyword.Trim().Length > 0 Then
                Dim sql As String = Nothing

                Dim Ds As New DataSet
                Ds.ReadXml(Server.MapPath("~/XMLMasters/Stop.xml"))

                If Ds IsNot Nothing AndAlso Ds.Tables.Count > 0 Then
                    Dim dv As New DataView(Ds.Tables(0))
                    Dim strqry As New StringBuilder
                    'Dim idx As Integer
                    'IIf(CustomerId = "", CustomerId = 0, CustomerId = CustomerId)
                    'If Customer.Length > 3 Then
                    '    If CustomerId = "" Then
                    '        CustomerId = 0
                    '    End If

                    '    If CustomerId > 0 Then
                    '        dv.Sort = "customerid"
                    '        idx = dv.Find(CustomerId)
                    '    End If
                    'If idx > 0 Then
                    If RunTypeID = "5" Then
                        strqry.Append(" And customerid = 30")
                    Else
                        If CustomerId > 0 Then
                            strqry.Append(" And customerid = " & CustomerId.ToString)
                        End If
                    End If

                    'End If
                    'End If


                    dv.RowFilter = String.Format("stopname like '%" & Request("k") & "%' and branchid=" & branchid.ToString & strqry.ToString & "")
                    dv.Sort = "stopname"
                    Dim dt As New DataTable
                    'dt = dv.ToTable(True)
                    dt = dv.ToTable(True, "stopname", "stopid")

                    'For Each row As DataRowView In dv
                    For Each row As DataRow In dt.Rows
                        Dim mydata As String = row(0).ToString
                        Dim myvalue As String = row(1).ToString

                        If dv.Count = 1 Then
                            Response.Write("<input type=hidden name='hdnatmid' value=" & myvalue & ">")
                        End If

                        If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                            If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                                Response.Write("<div  class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtStopName" & "','HidStopId" & "','" & mydata & "', '','" & myvalue & "');"">" & "" & mydata & "" & "</div>")
                            Else
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                Response.Write("<div class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtStopName" & "','HidStopId" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                            End If
                        Else
                            Response.Write("<div><font size='2' face='Tahoma'>" + mydata + "</font></div>")
                        End If
                    Next
                End If
                Ds.Dispose()

            End If
        End Sub


        Private Sub GetCustomer()
            Dim keyword As String = Request("k")
            Dim Mode As String = Request("Mode")
            Dim ReturnTextbox As String = Request("TB")
            Dim MyDiv As String = Request("MyDiv")
            Dim BillCustomerId As String = Request("cid")
            Dim branchid As String = Request("br")

            '''''''''''''''''''''''''''''''''''''''''''''''''''
            'Dim Customer As String = Request("cust")
            'Dim BillCustomer As String = Request("billcust")

            Dim Customerid_Bill As String = Request("billcustid")
            '''''''''''''''''''''''''''''''''''''''''''''''''''


            If keyword IsNot Nothing AndAlso Mode IsNot Nothing AndAlso keyword.Trim().Length > 0 Then
                Dim sql As String = Nothing

                Dim Ds As New DataSet
                Ds.ReadXml(Server.MapPath("~/XMLMasters/Customer.xml"))

                If Ds IsNot Nothing AndAlso Ds.Tables.Count > 0 Then
                    Dim dv As New DataView(Ds.Tables(0))
                    'dv.Sort = "customername"
                    Dim strqry As New StringBuilder
                    'Dim idx As Integer = dv.Find(BillCustomer)
                    'If idx > 0 Then
                    If Customerid_Bill > 0 Then
                        If BillCustomerId.ToString <> "" Then
                            strqry.Append(" And billtocustomerid = " & Customerid_Bill.ToString)
                        End If
                    End If
                    'End If

                    dv.RowFilter = String.Format("customername like '%" & Request("k") & "%' and branchid=" & branchid.ToString & strqry.ToString & "")
                    dv.Sort = "customername"
                    Dim dt As New DataTable
                    'dt = dv.ToTable(True)
                    dt = dv.ToTable(True, "customername", "customerid")

                    'For Each row As DataRowView In dv
                    For Each row As DataRow In dt.Rows
                        Dim mydata As String = row(0).ToString.Replace("'", "")
                        Dim myvalue As String = row(1).ToString

                        If dv.Count = 1 Then
                            Response.Write("<input type=hidden name='hdnatmid' value=" & myvalue & ">")
                        End If

                        'If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                        '    If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then
                        '        'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                        '        Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & "TxtCustomer" & "','hidCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                        '    Else
                        '        'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                        '        Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & "TxtCustomer" & "','hidCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                        '    End If
                        'Else
                        '    Response.Write("<div><font size='2' face='Tahoma'><B>" + mydata + "</B></font></div>")
                        'End If

                        If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                            If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                                Response.Write("<div  class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtCustomer" & "','hidCustid" & "','" & mydata & "', '','" & myvalue & "');"">" & "" & mydata & "" & "</div>")
                            Else
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','hidBillCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                Response.Write("<div class=""normalTextSmallerDiv"" onmouseover=""this.style.cursor='pointer';this.style.backgroundColor='#e1e1e1';""" & "onmouseout=""this.style.cursor='pointer';this.style.backgroundColor='White';""" & "onclick=""SetTextbox('" & "TxtCustomer" & "','hidCustid" & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'>" & mydata & "</font>" + "</div>")
                            End If
                        Else
                            Response.Write("<div><font size='2' face='Tahoma'>" + mydata + "</font></div>")
                        End If
                    Next
                End If
                Ds.Dispose()

            End If
        End Sub

     



        Private Sub GetAtmNumber123()
            Dim keyword As String = Request("k")
            Dim Mode As String = Request("Mode")
            Dim ReturnTextbox As String = Request("TB")
            Dim MyDiv As String = Request("MyDiv")
            Dim CustomerId As String = Request("cid")
            If keyword IsNot Nothing AndAlso Mode IsNot Nothing AndAlso keyword.Trim().Length > 0 Then
                Dim sql As String = Nothing
                If Mode = "Category" Then
                    sql = "SELECT distinct TOP 20 atmnumber,atmid from v_flmatminfo Where customerid=" & CustomerId & " and atmnumber like '" & _
                        keyword.Replace("'", "''") & _
                        "%'"
                ElseIf Mode = "ShipMent" Then
                    sql = "SELECT distinct TOP 20 atmnumber,atmid from v_flmatminfo Where customerid=" & CustomerId & " and atmnumber like '" & _
                        keyword.Replace("'", "''") & _
                        "%'"
                Else
                    Return
                End If
                Dim Ds As New DataSet
                'Dim Str As New StringBuilder
                Dim Conn As New SqlConnection
                'Conn.ConnectionString = "Data Source=10.195.20.250,3314;user id=ecall;password=ecall!@#4;Initial catalog=ebass; Connect Timeout=60"
                Conn.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                Dim adapter As New SqlDataAdapter(sql, Conn)
                adapter.Fill(Ds)


                If Ds IsNot Nothing AndAlso Ds.Tables.Count > 0 Then
                    'Str.Append("<select name='notifyby'>")
                    Dim dt As New DataTable
                    dt = Ds.Tables(0)

                    If dt.Rows.Count = 0 Then
                        'Response.Write("<script language=javascript><div><font size='2' face='Tahoma'><B>Please Enter Proper Atm Number.</B></font></div></script>")
                        'Response.Write("<script language=javascript>alert('Please Enter Proper Atm Number.');</script>")
                    End If

                    For Each row As DataRow In dt.Rows
                        Dim mydata As String = row(0).ToString
                        Dim myvalue As String = row(1).ToString
                        If dt.Rows.Count = 1 Then
                            Response.Write("<input type=hidden name='hdnatmid' value=" & myvalue & ">")
                        End If
                        If ReturnTextbox IsNot Nothing AndAlso ReturnTextbox.Trim().Length > 0 Then
                            If MyDiv Is Nothing Or MyDiv.Trim().Length = 0 Then

                                Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','" & mydata & "', '','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" & "</div>")
                                'Str.Append("<option value=0>" & mydata & "</option>")
                            Else
                                'Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','" & mydata & "', '" & MyDiv & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                Response.Write("<div onmouseover=""this.style.cursor='pointer';""" & "onmouseout=""this.style.cursor='pointer';""" & "onclick=""SetTextbox('" & ReturnTextbox.Trim() & "','" & mydata & "', '" & MyDiv & "','" & myvalue & "');"">" & "<font size='2' face='Tahoma'><B>" & mydata & "</B></font>" + "</div>")
                                'Str.Append("<option value=0>" & mydata & "</option>")
                            End If
                        Else
                            Response.Write("<div><font size='2' face='Tahoma'><B>" + mydata + "</B></font></div>")
                        End If
                    Next
                End If
                Ds.Dispose()
                adapter.Dispose()
                Conn.Close()
            End If
        End Sub

    End Class

End Namespace

