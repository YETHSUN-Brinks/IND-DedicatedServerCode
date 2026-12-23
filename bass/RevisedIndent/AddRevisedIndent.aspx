<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="AddRevisedIndent.aspx.vb" Inherits="RevisedIndent_AddRevisedIndent" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0" /><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0" /><font face="arial"
        size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0" /><font face="arial"
        size="1">&nbsp;Revised Indent </font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <ajax:CalendarExtender ID="CalendarExtender2" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
        Format="dd/MM/yyyy" PopupButtonID="txtReplDate" TargetControlID="txtReplDate">
    </ajax:CalendarExtender>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" valign="middle" style="height: 25px">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="1" width="100%" cellpadding="1" border="0">
        <tr>
            <td valign="middle">
                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span>
            </td>
            <td bgcolor="#eeeeee" style="height: 27px; width: 800px;">
                <asp:Label runat="server" ID="lblbranch" class="normalTextSmallerBold"></asp:Label>
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidatorBranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlbranch"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="middle">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"><b>*</b></font></span>
            </td>
            <td style="height: 27px">
                <asp:Label runat="server" ID="lblBillCust" class="normalTextSmallerBold"></asp:Label>
                <asp:DropDownList ID="ddlBillCust" runat="server" CssClass="fr2" DataValueField="billtocustomerid"
                    DataTextField="billtocustomer" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidatorbilltocustomer" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Billing Customer"
                    ControlToValidate="ddlBillCust"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="middle">
                <span class="normalTextSmallerBold">Service customer<font color="red"><b>*</b></font></span>
            </td>
            <td bgcolor="#eeeeee" style="height: 27px">
                <asp:Label runat="server" ID="lblServCust" class="normalTextSmallerBold"></asp:Label>
                <asp:DropDownList ID="ddlServiceCust" runat="server" CssClass="fr2" DataValueField="customerid"
                    DataTextField="customername" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidatorcustomername" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Customer"
                    ControlToValidate="ddlServiceCust"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="middle" style="height: 17px">
                <span class="normalTextSmallerBold">ATM Number<font color="red"><b>*</b></font></span>
            </td>
            <td style="height: 27px">
                <asp:Label runat="server" ID="lblAtmNumber" class="normalTextSmallerBold"></asp:Label>
                <%--<asp:TextBox ID="txtAtmNumber" runat="server" MaxLength="10"></asp:TextBox>--%>
                <asp:DropDownList ID="ddlAtm" runat="server" CssClass="fr2" DataValueField="atmid"
                    DataTextField="custatmnumber">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidatorATM" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Atm"
                    ControlToValidate="ddlAtm"></asp:RangeValidator>
            </td>
        </tr>
        <%-- <tr>
                    <td valign="middle" style="height: 27px">
                        <span class="normalTextSmallerBold">Indent Date <font color="red"><b>*</b></font></span>
                    </td>
                    <td bgcolor="#eeeeee" style="height: 27px">                       
                        <asp:TextBox ID="txtIndentDate" runat="server"></asp:TextBox>
                        <asp:Label CssClass="normalTextSmallerBold" ForeColor="Red" ID="lblIndentdateformat"
                            Text="(dd/mm/yyyy)" runat="server"></asp:Label>
                        <asp:RequiredFieldValidator ID="reqValIndentDate" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter Indent date" ControlToValidate="txtIndentDate"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter proper indent date Ex. 01/02/2005"
                            ControlToValidate="txtIndentDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                    </td>
                </tr>--%>
        <tr>
            <td valign="middle" style="height: 27px">
                <span class="normalTextSmallerBold">Replinishment Date <font color="red"><b>*</b></font></span>
            </td>
            <td style="height: 27px" bgcolor="#eeeeee">
                <%--<asp:Label runat="server" ID="txtReplDate" class="normalTextSmallerBold"></asp:Label>--%>
                <asp:TextBox ID="txtReplDate" runat="server"></asp:TextBox>
                <asp:Label CssClass="normalTextSmallerBold" ForeColor="Red" ID="lblRepldateformat"
                    Text="(dd/mm/yyyy)" runat="server"></asp:Label>
                <asp:RequiredFieldValidator ID="reqValReplDate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Replenishment date" ControlToValidate="txtReplDate">
                </asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="revsdate" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper replenishment date Ex. 01/02/2005"
                    ControlToValidate="txtReplDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <%--  <tr>
                    <td valign="middle">
                        <span class="normalTextSmallerBold">Order No</span>
                    </td>
                    <td bgcolor="#eeeeee">
                        <asp:TextBox runat="server" ID="txtOrderNo" MaxLength="10"></asp:TextBox>
                    </td>
                </tr>--%>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">First Total Amount<font color="red"><b>*</b></font></span>
            </td>
            <td valign="middle">
                <asp:TextBox runat="server" ID="txtAmount" MaxLength="10"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter First Total Amount." ControlToValidate="txtAmount"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="middle">
                <span class="normalTextSmallerBold">First 2000<font color="red"></font></span>
            </td>
            <td bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt2000" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle">
                <span class="normalTextSmallerBold">First 1000<font color="red"></font></span>
            </td>
            <td>
                <asp:TextBox runat="server" ID="txt1000" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">First 500</span>
            </td>
            <td valign="middle" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txt500" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">First 200</span>
            </td>
            <td valign="middle">
                <asp:TextBox runat="server" ID="txt200" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" style="height: 28px">
                <span class="normalTextSmallerBold">First 100<font color="red"></font></span>
            </td>
            <td bgcolor="#eeeeee" style="height: 28px">
                <asp:TextBox runat="server" ID="txt100" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">First 50</span>
            </td>
            <td valign="middle">
                <asp:TextBox runat="server" ID="txt50" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final Total Amount<font color="red"><b>*</b></font></span>
            </td>
            <td valign="middle" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinalAmount" MaxLength="10"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Final Total Amount." ControlToValidate="txtfinalAmount"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final 2000</span>
            </td>
            <td valign="middle" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinal2000" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final 1000</span>
            </td>
            <td valign="middle">
                <asp:TextBox runat="server" ID="txtfinal1000" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final 500</span>
            </td>
            <td valign="middle" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinal500" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final 200</span>
            </td>
            <td valign="middle">
                <asp:TextBox runat="server" ID="txtfinal200" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final 100</span>
            </td>
            <td valign="middle" bgcolor="#eeeeee">
                <asp:TextBox runat="server" ID="txtfinal100" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Final 50</span>
            </td>
            <td valign="middle">
                <asp:TextBox runat="server" ID="txtfinal50" MaxLength="10"></asp:TextBox>
                <span class="normalTextSmallerBold">Amount</span>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left">
                <span class="normalTextSmallerBold">Replenishment Type</span>
            </td>
            <td valign="middle">
                <asp:DropDownList ID="ddlreplenishment" runat="server" CssClass="fr2"  AutoPostBack="true">
                 <asp:ListItem Value="0">select</asp:ListItem>
                <asp:ListItem Value="1">Sch. Replenishment</asp:ListItem>
                <asp:ListItem Value="2">Sch. EOD</asp:ListItem>
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Replenishment Type"
                    ControlToValidate="ddlreplenishment"></asp:RangeValidator>
            </td>
        </tr>
        <%-- <tr>
                    <td valign="middle" align="left">
                        <span class="normalTextSmallerbold">Replenishment Type<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="middle" bgcolor="#eeeeee" style="height: 27px">
                        <asp:DropDownList ID="ddlReplenishmentType" runat="server" CssClass="fr2" DataValueField="servicetypeid"
                            DataTextField="servicetype">
                        </asp:DropDownList>
                         <asp:RangeValidator ID="RangeValidator1" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Replenishment Type"
                            ControlToValidate="ddlReplenishmentType"></asp:RangeValidator>
                    </td>
                </tr>--%>
        <%-- <tr>
                    <td valign="middle" align="left">
                        <span class="normalTextSmallerBold">Remarks</span>
                    </td>
                    <td valign="middle">
                        <asp:TextBox runat="server" ID="txtRemarks" TextMode="MultiLine" Width="300px"></asp:TextBox>
                    </td>
                </tr>--%>
        <tr>
            <td>
            </td>
            <td style="text-align: left">
                <br />
                <asp:Button ID="btnSaveNew" runat="server" Text="Save As New" OnClick="btnSaveNew_Click" />
                <asp:Button ID="btnOverwrite" runat="server" Text="OverWrite Existing" OnClick="btnOverwrite_Click" />
                <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" />
                <input id="lbSubmitNExit" accesskey="s" type="submit" value="Submit & Exit" name="lbsubmitNExit"
                    runat="server" />
                <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                    value="Cancel" runat="server" name="btnclose" />
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <br />
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <br />
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
                <br />
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
    <%-- </ContentTemplate>       
    </asp:UpdatePanel>--%>
</asp:Content>
