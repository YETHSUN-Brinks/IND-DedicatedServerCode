<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="EditRevisedIndent.aspx.vb" Inherits="RevisedIndent_EditRevisedIndent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Final
        Indent </font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td width="22%" valign="top" style="height: 17px">
                <span class="normalTextSmallerBold">ATM Number</span>
            </td>
            <td width="65%" style="height: 27px">
                <asp:Label runat="server" ID="lblAtmNumber" class="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Branch</span>
            </td>
            <td width="65%" bgcolor="#eeeeee" style="height: 27px">
                <asp:Label runat="server" ID="lblbranch" class="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Billing Customer</span>
            </td>
            <td width="65%" style="height: 27px">
                <asp:Label runat="server" ID="lblBillCust" class="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Service customer</span>
            </td>
            <td width="65%" bgcolor="#eeeeee" style="height: 27px">
                <asp:Label runat="server" ID="lblServCust" class="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top" style="height: 27px">
                <span class="normalTextSmallerBold">Replinishment Date </span>
            </td>
            <td width="65%" style="height: 27px">
                <asp:Label runat="server" ID="txtReplDate" class="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">First Total Amount<font color="red"><b>*</b></font></span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtAmount" MaxLength="10"></asp:TextBox><asp:RequiredFieldValidator
                    ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Requested Amount." ControlToValidate="txtAmount"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">First 2000<font color="red"></font></span>
            </td>
            <td width="65%">
                <asp:TextBox runat="server" ID="txt2000" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">First 1000<font color="red"></font></span>
            </td>
            <td width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt1000" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">First 500</span>
            </td>
            <td valign="middle" width="65%">
                <asp:TextBox runat="server" ID="txt500" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">First 200</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt200" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top" style="height: 28px">
                <span class="normalTextSmallerBold">First 100<font color="red"></font></span>
            </td>
            <td width="65%" style="height: 28px">
                <asp:TextBox runat="server" ID="txt100" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">First 50</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt50" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final Total Amount<font color="red"><b>*</b></font></span>
            </td>
            <td valign="middle" width="65%">
                <asp:TextBox runat="server" ID="txtfinalAmount" MaxLength="10"></asp:TextBox><asp:RequiredFieldValidator
                    ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Final Total Amount." ControlToValidate="txtfinalAmount"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final 2000</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinal2000" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final 1000</span>
            </td>
            <td valign="middle" width="65%">
                <asp:TextBox runat="server" ID="txtfinal1000" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final 500</span>
            </td>
            <td valign="middle" width="65%">
                <asp:TextBox runat="server" ID="txtfinal500" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final 200</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinal200" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final 100</span>
            </td>
            <td valign="middle" width="65%">
                <asp:TextBox runat="server" ID="txtfinal100" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Final 50</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinal50" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Replenishment Type</span>
            </td>
            <td valign="middle">
                <asp:DropDownList ID="ddlreplenishment" runat="server" CssClass="fr2" AutoPostBack="true">
                    <asp:ListItem Value="0">select</asp:ListItem>
                    <asp:ListItem Value="1">Sch. Replenishment</asp:ListItem>
                    <asp:ListItem Value="2">Sch. EOD</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Replenishment Type"
                    ControlToValidate="ddlreplenishment"></asp:RangeValidator>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td style="width: 28%">
                        </td>
                        <td style="width: 7%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td style="width: 13%">
                            <input id="lbSubmitNExit" accesskey="s" type="submit" value="Submit & Exit" name="lbsubmitNExit"
                                runat="server">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;
            </td>
            <td class="normalTextSmallerBold" style="width: 567px; color: Red">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
