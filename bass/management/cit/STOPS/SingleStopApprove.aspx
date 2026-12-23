<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SingleStopApprove.aspx.vb" Inherits="management_cit_STOPS_SingleStopApprove" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <table width="100%" border="0" >
            <tr>
                    <td colspan="3" width="100%" class="normalTextSmallerBold" valign="top" align="left" bgcolor="#117fc0">
                        <asp:Label ID="lblstatus" Text="Stop  Information" runat="server" ForeColor="White"></asp:Label>
                    </td>
              </tr>

               <tr valign="top">
                <td width="35%">
                    <table width="100%" class="normalTextSmallerBold" cellspacing="0" style="font-size: medium">
                        <tr>
                            <td width="20%" >
                                <asp:Label ID="Label1" Text="Branch Name" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblbranchname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" Text="Bill To Customer" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblbilltocustomer" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                          <tr>
                            <td>
                                <asp:Label ID="Label16" Text="Customer Name" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcustomername" runat="server" Style="font-size: smaller"></asp:Label>
                                 <asp:Label ID="lblstopid" runat="server" Style="font-size: smaller"  Visible="False"></asp:Label>
                            </td>
                        </tr>
                      <%--  <tr >
                            <td>
                                <asp:Label ID="Label3" Text="Stop ID" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblstopid" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>--%>
                        <tr>
                            <td>
                                <asp:Label ID="Label4" Text="Stop Name" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee" >
                                :
                                <asp:Label ID="lblstopname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                            <tr>
                          <td>
                                <asp:Label ID="stopdesc" Text="Stopdesc" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td >
                                :
                                <asp:Label ID="lblstopdesc" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label5" Text="Location Address" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbllocationaddress" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label7" Text="City Name" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td >
                                :
                                <asp:Label ID="lblcityname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label9" Text="Status Name" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblStatusname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label11" Text="TakeoverDate" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td >
                                :
                                <asp:Label ID="lbltakeoverdate" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="Label12" Text="Customer Code" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee" >
                                :
                                <asp:Label ID="lblcustomercode" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                             <tr>
                            <td>
                                <asp:Label ID="Label15" Text="Customer Sub Code" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcustsubcode" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                               <tr>
                            <td>
                                <asp:Label ID="Label17" Text="Account No" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee" >
                                :
                                <asp:Label ID="lblaccountno" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                                <tr>
                            <td>
                                <asp:Label ID="Label18" Text="Hierarchy Code" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td >
                                :
                                <asp:Label ID="lblHierarchy" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                               <tr>
                            <td >
                                <asp:Label ID="Label19" Text="Dealer Code" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbldealercode" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>



                        <tr>
                            <td>
                                <asp:Label ID="Label13" Text="Call Type" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td >
                                :
                                <asp:Label ID="lblbillingstopname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label6" Text="Service Type" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee" >
                                :
                                <asp:Label ID="lbllservicetype" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                    
                        <tr>
                            <td>
                                <asp:Label ID="Label14" Text="Cash Limit" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblCashLimit" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        
                        
                        <tr>
                            <td>
                                <asp:Label ID="Label23" Text="Distence Km" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee" >
                                :
                                <asp:Label ID="lbldistencekm" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>

                          <tr>
                            <td>
                                <asp:Label ID="Label20" Text="Dep Division Code" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lbldepdivision" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                           <tr>
                            <td>
                                <asp:Label ID="Label21" Text="Merge" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee" >
                                :
                                <asp:Label ID="lblmerge" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>

                            <tr>
                            <td>
                                <asp:Label ID="Label10" Text="Remarks" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                  <asp:TextBox  ID="lblremarks" Width="170px" Style="font-size: smaller" runat="server" TextMode="MultiLine" ></asp:TextBox>
                                <%--<asp:Label ID="lblremarks" runat="server" Style="font-size: smaller"></asp:Label--%>
                            </td>
                        </tr>

                         <tr>
                            <td>
                                <asp:Label ID="lblreject" Text="Rejected Reason" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee"  >
                                :
                                <asp:DropDownList runat="server"  ID="ddlreject" DataTextField="rejectedreason" DataValueField="rejectedreasonid" > </asp:DropDownList>
                                <%--<asp:RangeValidator
                            ID="Rangevalidator4" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlreject"
                            ErrorMessage="Please select reason " Display="Dynamic" MaximumValue="999999"
                            MinimumValue="1"></asp:RangeValidator>--%>
                             
                            </td>
                        </tr>
                
                    </table>
                </td>
                </tr>

                <tr>
                
                <td style="padding-left:20%">
                     <asp:Button ID="btnapprove" runat="server"  Text="Approve" />&nbsp;&nbsp;
                     <asp:Button ID="Btnreject" runat="server"  Text="Reject" />&nbsp;&nbsp;
                     <asp:Button ID="btnapexit" runat="server"  Text="Approve&Exit" />&nbsp;&nbsp;
                     <asp:Button ID="btnreexit" runat="server"  Text="Reject&Exit" />&nbsp;&nbsp;
                     <asp:Button ID="btncancel" runat="server"  Text="Cancel" />
                </td>
                </tr>
                   <tr>
                            <td colspan="7" class="normalTextBigBold" align="center">
                                &nbsp<asp:Label ID="lblmessage" runat="server"></asp:Label>
                            </td>
                        </tr>
                         <tr>
                            <td align="center" colspan="7">
                                <asp:Label ID="lblcr" Text="(c) Copyright Brinks Arya India Pvt. Ltd." Font-Names="arial"
                                    Font-Size="Smaller" runat="server"></asp:Label>
                            </td>
                        </tr>
     </table>
    </form>
</body>
</html>
