<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CheckStatus.aspx.vb" Inherits="BASS.lockstatus" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Close Lock</title>
    <link rel="stylesheet" type="text/css" href="../../Css/Styles.css">
</head>
<body>
    <form id="Form1" method="post" runat="server">
        <asp:HiddenField runat="server" ID="lock" />
        <asp:HiddenField runat="server" ID="opid" />
        <asp:HiddenField runat="server" ID="clid" />
        <asp:HiddenField runat="server" ID="resp" />
        <asp:HiddenField runat="server" ID="atmoff" />
        <asp:HiddenField runat="server" ID="rundate" />
        <asp:HiddenField runat="server" ID="atmid" />
        <asp:HiddenField runat="server" ID="atmno" />
        <asp:HiddenField runat="server" ID="closeseal" />
        <asp:HiddenField runat="server" ID="audit" />
        <asp:HiddenField runat="server" ID="flmcallid" />
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td align="left" width="25%">
                    <span class="normalTextSmallerbold">Atm ID</span>
                </td>
                <td width="75%">
                    <asp:Label runat="server" Font-Bold="true" CssClass="normalTextSmaller" ID="lblatm"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span class="normalTextSmallerbold">Opened From</span>
                </td>
                <td width="75%" bgcolor="#eeeeee">
                    <asp:Label runat="server" CssClass="normalTextSmallerbold" Font-Bold="true" ID="lblopen"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span class="normalTextSmallerbold">Closed From</span>
                </td>
                <td>
                    <asp:Label runat="server" CssClass="normalTextSmallerbold" Font-Bold="true" ID="lblclose"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" width="25%">
                    <span class="normalTextSmallerbold">Cencon Server Status</span>
                </td>
                <td bgcolor="#eeeeee" width="75%">
                    <asp:Label runat="server" CssClass="normalTextSmallerbold" ID="lblcencon"></asp:Label>
                    <asp:Label runat="server" CssClass="normalTextSmallerbold" ID="iscloseeroute" Visible="false"></asp:Label>
                    <asp:Label runat="server" CssClass="normalTextSmallerbold" ID="isclosecencon" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td colspan="2" width="100%">
                    <asp:Label ID="lblmessage" ForeColor="Red" Font-Bold="true" runat="server" CssClass="smlheading"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <asp:Panel runat="server" ID="panelcencon" Visible="false">
                    <td colspan="2" width="100%">
                        <table cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td align="left" width="25%">
                                    <span class="normalTextSmallerbold">Close Seal</span></td>
                                <td bgcolor="#eeeeee" width="75%">
                                    <asp:TextBox ID="txtclosesealcencon" Width="20%"  runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="reqcl" runat="server" CssClass="normalTextSmallerBold"
                                        ControlToValidate="txtclosesealcencon" ErrorMessage="Please enter Close Seal"
                                        Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="regexpcloseseal" runat="server" ControlToValidate="txtclosesealcencon"
                                        ErrorMessage="Please enter only two digit positive numbers" Display="Dynamic"
                                        CssClass="normalTextSmallerBold" ValidationExpression="^\d{2,2}$"></asp:RegularExpressionValidator>

                             <asp:RegularExpressionValidator ID="regexpcloseseal2" runat="server" ControlToValidate="txtclosesealcencon"
                ErrorMessage="Please enter only four digit positive numbers" Display="Dynamic"
                CssClass="normalTextSmallerBold" ValidationExpression="^\d{4,4}$" ValidationGroup="VALID"></asp:RegularExpressionValidator> 




                                </td>
                            </tr>
                            <tr>
                                <td align="left" width="25%">
                                    <span class="normalTextSmallerbold">Audit Count</span></td>
                                <td width="75%">
                                    <table border="0" width="100%" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td width="20%">
                                                <asp:TextBox ID="txtauditcencon"  MaxLength="4" Width="100%" runat="server"></asp:TextBox>
                                            </td>
                                            <td width="80%">
                                                <asp:Label ID="lblthreeattemptmessage" ForeColor="Red" Font-Bold="true" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmallerBold"
                                                    ControlToValidate="txtauditcencon" ErrorMessage="Please enter Audit Count"
                                                Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtauditcencon"
                                                    ErrorMessage="Please enter only Four digit positive numbers" Display="Dynamic"
                                                CssClass="normalTextSmallerBold" ValidationExpression="^\d{4,4}$"></asp:RegularExpressionValidator>
                                            </td>
                                        </tr>
                                    </table>
                                    
                                    
                                </td>
                            </tr>
                        </table>
                    </td>
                </asp:Panel>
            </tr>
            <tr>
                <td width="25%">&nbsp;</td>
                <td width="75%">&nbsp;</td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td width="75%">
                    <asp:Label ID="lblsubmit" CssClass="normalTextSmallerbold" ForeColor="red" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td width="75%">
                    <asp:Label ID="lblsubmit1" CssClass="normalTextSmallerbold" ForeColor="red" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="4" style="height: 42px">
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="left" width="25%">
                                <span class="normalTextSmallerbold"></span>
                            </td>
                            <td>
                            <td width="75%">
                                <input id="lbcencon" runat="server" type="submit" value="Close Lock" />
                                <input id="Submit1" runat="server" type="button" onclick="window.close();" value="Exit" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
