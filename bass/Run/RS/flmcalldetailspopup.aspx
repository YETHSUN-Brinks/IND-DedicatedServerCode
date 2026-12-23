<%@ Page Language="VB" AutoEventWireup="false" CodeFile="flmcalldetailspopup.aspx.vb"
    Inherits="Run_RS_flmcalldetailspopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .tblFLMCall tr
        {
            height: 10px;
        }
    </style>
</head>
<body  topmargin="0" bottommargin="0" leftmargin="0" rightmargin="0" >
    <form  id="form1" runat="server">

        <table width="100%" border="0" >
            <tr>
                <td colspan="3" width="100%" class="normalTextSmallerBold" valign="top" align="left" bgcolor="#117fc0">
                    <asp:Label ID="Label39" Text="FLM Call Information" runat="server" ForeColor="White"></asp:Label>
                </td>
            </tr>
            <tr valign="top">
                <td width="35%">
                    <table width="100%" class="normalTextSmallerBold" cellspacing="0" style="font-size: medium">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" Text="Customer Name" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcustomername" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" Text="switch Name" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblswitchname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" Text="Stop ID" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblstopid" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label4" Text="ATM Level" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblatmlevel" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label5" Text="Customer Stop Id" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcuststopid" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label7" Text="Agency" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblagency" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label9" Text="Branch" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblbranch" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label11" Text="City" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblcity" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label13" Text="Location" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lbllocation" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label6" Text="Land Mark" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbllandmark" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label10" Text="Address" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lbladdress" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label14" Text="Site Name" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblsitename" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label16" Text="Call Type" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcalltpe" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                       
                        <tr>
                            <td>
                                <asp:Label ID="Label23" Text="Call Notify By" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblcnby" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        
                    </table>
                </td>
                <td valign="top" width="35%">
                    <table class="tblFLMCall" cellspacing="0" style="font-size: medium">
                        <tr>
                            <td>
                                <asp:Label ID="Label18" Text="DownDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lbldowndt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label20" Text="NotifyDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblnotifydt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label22" Text="AcceptDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblacceptdt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label24" Text="DispatchDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbldispatchdt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label26" Text="AckDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblackdt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label28" Text="ArrivalDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblarrivaldt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label30" Text="RestoreDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblrestdt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label32" Text="DepatureDateTime" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbldepatdt" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label34" Text="CustodianName" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcustodianname" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label8" Text="CustodianCell" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblcustcell" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label15" Text="CustodianName1" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcustodian1" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label19" Text="CustodianCell1" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblcustcell1" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top" width="30%">
                    <table class="tblFLMCall" cellspacing="0" style="font-size: medium">
                        <tr>
                            <td>
                                <asp:Label ID="Label27" Text="Customer Ticket Number" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcustticn" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label31" Text="Dispatch Number" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbldisnumber" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label35" Text="Call Status" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblcallstatus" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label37" Text="Dist.KM From Branch" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lbldistkmbranch" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label12" Text="Reason" runat="server" Style="font-size: smaller; font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblreason" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label21" Text="Open 24x7 " runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblopen24x7" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label17" Text="Site Restriction Time " runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lblsitertime" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label29" Text="Rule Enabled" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td bgcolor="#eeeeee">
                                :
                                <asp:Label ID="lblruleenabled" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label25" Text="TAT Remarks" runat="server" Style="font-size: smaller;
                                    font-weight: bold"></asp:Label>
                            </td>
                            <td>
                                :
                                <asp:Label ID="lbltatremarks" runat="server" Style="font-size: smaller"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>               
            </tr>
            <tr>
                <td valign="top" colspan="3" width="100%">
                    <table width="100%" border="1">

                        <tr>
                            <td width="100%" class="tableHeaderText" colspan="2" valign="top" align="left" bgcolor="#117fc0">
                                <asp:Label ID="Label40" Text="FLM Call Other Information" runat="server" ForeColor="White"></asp:Label>
                              </td>
                        </tr>
                        <tr>
                            <td width="100%" colspan="2">
                                <asp:Label ID="Label38" Text="Problems :" runat="server" ForeColor="Red" CssClass="normalTextSmallerBold"></asp:Label>
                                <br />
                                <asp:DataGrid ID="dgprbsol" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="#eeeeee"
                                    BorderColor="White" BorderStyle="None" CellPadding="2" Style="font-size: small">
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                                    <Columns>
                                        <asp:BoundColumn HeaderText="Notify Problem" DataField="problem" />
                                        <asp:BoundColumn HeaderText="Actual Problem" DataField="actutalproblem" />
                                        <asp:BoundColumn HeaderText="Actual Solution" DataField="solution" />
                                    </Columns>
                                </asp:DataGrid>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="50%" >
                                <asp:Label ID="Label36" Text="Customer Remarks :" runat="server" ForeColor="Red"
                                    CssClass="normalTextSmallerBold"></asp:Label><br />
                                <asp:DataGrid ID="dgcust" runat="server" Width="100%" AutoGenerateColumns="false"
                                    HeaderStyle-BackColor="#eeeeee" BorderColor="White" BorderStyle="None" 
                                    Style="font-size: small">
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                                    <Columns>
                                        <asp:BoundColumn HeaderText="Added On" DataField="addedon" ItemStyle-Width="25%"
                                            DataFormatString="{0:dd/MM/yyyy h:mm:ss tt}" />
                                        <asp:BoundColumn HeaderText="User Name" DataField="username" ItemStyle-Width="25%" />
                                        <asp:BoundColumn HeaderText="Customer Remarks" DataField="customerremarks" ItemStyle-Width="50%" />
                                    </Columns>
                                </asp:DataGrid>
                            </td>
                            <td width="50%" valign="top">
                                <asp:Label ID="Label33" Text="BAIPL Remarks :" runat="server" ForeColor="Red" CssClass="normalTextSmallerBold"></asp:Label><br />
                                <asp:DataGrid ID="dgbaipl" runat="server" Width="100%" AutoGenerateColumns="false"
                                    HeaderStyle-BackColor="#eeeeee" BorderColor="White" BorderStyle="None" 
                                    Style="font-size: small">
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                                    <Columns>
                                        <asp:BoundColumn HeaderText="Added On" DataField="addedon" ItemStyle-Width="25%"
                                            DataFormatString="{0:dd/MM/yyyy h:mm:ss tt}" />
                                        <asp:BoundColumn HeaderText="User Name" DataField="username" ItemStyle-Width="25%" />
                                        <asp:BoundColumn HeaderText="Remarks" DataField="remarks" ItemStyle-Width="25%"/>
                                    </Columns>
                                </asp:DataGrid>
                            </td>
                        </tr>
                       
                    </table>
                </td>
            </tr>
        </table>

    </form>
</body>
</html>
