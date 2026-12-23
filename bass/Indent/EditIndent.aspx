<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="EditIndent.aspx.vb" Inherits="Indent_EditIndent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Indent
    </font>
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
                <%-- <asp:RequiredFieldValidator id="reqFieldValidator" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Customer Atm Number."
                    ControlToValidate="txtAtmNumber" ></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Branch</span>
            </td>
            <td width="65%" bgcolor="#eeeeee" style="height: 27px">
                <asp:Label runat="server" ID="lblbranch" class="normalTextSmallerBold"></asp:Label>
                <%-- <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlbranch"></asp:RangeValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Billing Customer</span>
            </td>
            <td width="65%" style="height: 27px">
                <asp:Label runat="server" ID="lblBillCust" class="normalTextSmallerBold"></asp:Label>
                <%--<asp:DropDownList ID="ddlBillCust" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlBillCust"></asp:RangeValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Service customer</span>
            </td>
            <td width="65%" bgcolor="#eeeeee" style="height: 27px">
                <asp:Label runat="server" ID="lblServCust" class="normalTextSmallerBold"></asp:Label>
                <%--<asp:DropDownList ID="ddlServiceCust" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlServiceCust"></asp:RangeValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top" style="height: 27px">
                <span class="normalTextSmallerBold">Indent Date </span>
            </td>
            <td width="65%" style="height: 27px">
                <asp:Label runat="server" ID="txtIndentDate" class="normalTextSmallerBold"></asp:Label>
                <%-- <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter date" ControlToValidate="txtIndentDate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper indent date Ex. 01/02/2005"
                        ControlToValidate="txtIndentDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top" style="height: 27px">
                <span class="normalTextSmallerBold">Replinishment Date </span>
            </td>
            <td width="65%" bgcolor="#eeeeee" style="height: 27px">
                <asp:Label runat="server" ID="txtReplDate" class="normalTextSmallerBold"></asp:Label><%--<asp:RequiredFieldValidator
                    ID="reqValReplDate" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter date" ControlToValidate="txtReplDate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper replenishment date Ex. 01/02/2005"
                        ControlToValidate="txtReplDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Order No</span>
            </td>
            <td width="65%">
                <asp:TextBox runat="server" ID="txtOrderNo" MaxLength="10"></asp:TextBox>
                <%--<asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter order no." ControlToValidate="txtOrderNo"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Requested Amount<font color="red"><b>*</b></font></span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtAmount" MaxLength="10" ></asp:TextBox><asp:RequiredFieldValidator
                    ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Requested Amount." ControlToValidate="txtAmount"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">2000<font color="red"></font></span>
            </td>
            <td width="65%">
                <asp:TextBox runat="server" ID="txt2000" MaxLength="10"></asp:TextBox><%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter order no." ControlToValidate="txtOrderNo"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">1000<font color="red"></font></span>
            </td>
            <td width="65%">
                <asp:TextBox runat="server" ID="txt1000" MaxLength="10"></asp:TextBox><%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter order no." ControlToValidate="txtOrderNo"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">500</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt500" MaxLength="10"></asp:TextBox><%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter requested amount." ControlToValidate="txtAmount"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
          <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">200</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt200" MaxLength="10"></asp:TextBox><%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter requested amount." ControlToValidate="txtAmount"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top" style="height: 28px">
                <span class="normalTextSmallerBold">100<font color="red"></font></span>
            </td>
            <td width="65%" style="height: 28px">
                <asp:TextBox runat="server" ID="txt100" MaxLength="10"></asp:TextBox><%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter order no." ControlToValidate="txtOrderNo"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">50</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt50" MaxLength="10"></asp:TextBox><%--<asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter requested amount." ControlToValidate="txtAmount"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblReplenishmentType" runat="server">Replenishment Type</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtReplenishmentType" runat="server"  MaxLength="50" Width="250" ></asp:TextBox>
            </td>
        </tr>
        <%--<tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>--%>
        <%-- <tr>
            <td valign="top" align="left" width="22%" style="height: 21px">              
              <span class="normalTextSmallerBold">Daily Run</span>
            </td>
            <td valign="middle" width="65%" style="height: 21px">
                <asp:RadioButtonList ID="RadioButtonList1" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                    runat="server">
                    <asp:ListItem Value="0" Selected="True">By Amount</asp:ListItem>
                    <asp:ListItem Value="1">By Pieces</asp:ListItem>                    
                </asp:RadioButtonList>
            </td>         
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold"></span>
            </td>
            <td width="65%" bgcolor="#eeeeee" colspan="2">                
            </td>
        </tr>--%>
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
                         <input id="lbSubmitNExit" accesskey="s" type="submit" value="Submit & Exit" name="lbsubmitNExit" runat="server">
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
            <td class="normalTextSmallerBold" style="width: 567px;color:Red ">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False" ></asp:Label>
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
