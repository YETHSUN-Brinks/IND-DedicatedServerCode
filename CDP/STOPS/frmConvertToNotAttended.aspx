<%@ Page Title="" Language="VB" AutoEventWireup="false"  CodeFile="frmConvertToNotAttended.aspx.vb" Inherits="BASS.STOPS_frmConvertToNotAttended" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Stop Add/Edit</title>
    <link id="LINK1" href="../Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
    <!-- #Include virtual="../js/global.js" -->
</head>
<body topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
       <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Convert to not attended" runat="server"></asp:Label></td>
        </tr>       
        <tr>
            <td valign="bottom" align="left" >
                <span class="normalTextSmallerBold">Stop Name <font color="red"><b></b></font></span>
            </td>
            <td valign="bottom" align="left" >
                <asp:Label ID="lblStopName" runat="server" CssClass="normalTextSmallerBold" Visible="true"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="bottom" align="left" width="15%">
                <span class="normalTextSmallerBold">Pickup Date <font color="red"><b></b></font>
                </span>
            </td>
            <td bgcolor="#eeeeee" valign ="bottom">
                <asp:Label ID="lblpickupdate" runat="server" CssClass="normalTextSmallerBold" Visible="true"></asp:Label>
                <span class="normalTextSmallerBold">(DD/MM/YYYY)</span>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <span class="normalTextSmallerBold">Reason <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlReason" runat="server" CssClass="fr2" DataTextField="rejectedreason"
                    DataValueField="rejectedreasonid">
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlReason"
                    ErrorMessage="Please Select Reason" Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" TextMode="MultiLine" CssClass="fr2" MaxLength="250"
                    Width="300"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Reason"
                        Visible="False"></asp:Label></font>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="15%">
                        </td>
                        <td valign="top" align="left" width="5%">
                              <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"   accesskey="s">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"          accesskey="e">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" name="btnclose" type="button" value="Cancel" onClick="window.close()" accesskey="c" runat="server">
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>&nbsp; Submit : <b>
                    ALT+S ;</b></span>&nbsp;<span class="normalTextsmaller"> Submit and Exit : <b>ALT+E
                        ;</b></span>&nbsp;<span class="normalTextsmaller">Cancel : <b>ALT+C</b></span>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
