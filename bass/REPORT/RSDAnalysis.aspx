<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.adddr" CodeFile="RSDAnalysis.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Route
        Reconcilliation Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }

        function validate(day, month) {

            var divday = document.getElementById('<%=divday.ClientID %>');
            var divmonth = document.getElementById('<%=divmonth.ClientID %>');
            if (day.checked == true) {
                divday.style.visibility = "visible";
                divmonth.style.visibility = "hidden";
                divday.style.position = "absolute";
                divmonth.style.position = "absolute";
            }
            if (month.checked == true) {
                divday.style.visibility = "hidden";
                divmonth.style.visibility = "visible";
                divday.style.position = "absolute";
                divmonth.style.position = "absolute";
            }

            if (Page_ClientValidate() == true) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td width="20%" valign="top">
                <span class="normalTextSmallerBold">Region<font color="red"><b></b></font></span>
            </td>
            <td width="67%">
                <asp:CheckBoxList ID="routezone" runat="server" CssClass="normalTextSmaller" DataValueField="zoneid"
                    DataTextField="zonename" RepeatColumns="6" RepeatDirection="Horizontal" AutoPostBack="true">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="Chkallrz" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'routezone');" AutoPostBack="true">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td width="20%" valign="top">
                <span class="normalTextSmallerBold">Branch<font color="red"><b></b></font></span>
            </td>
            <td width="67%" bgcolor="#eeeeee">
                <asp:CheckBoxList ID="routebranch" runat="server" CssClass="normalTextSmaller" DataValueField="branchid"
                    DataTextField="branchname" RepeatColumns="6" RepeatDirection="Horizontal" AutoPostBack="false">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="Chkallrb" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'routebranch');" AutoPostBack="true">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <asp:Panel ID="pn" runat="server" Visible="false">
                <td width="20%" valign="top">
                    <span class="normalTextSmallerBold">Customer<font color="red"><b></b></font></span>
                </td>
                <td width="67%">
                    <div runat="server" id="d1" style="overflow: auto; height: 140px; border-right: black 1px solid;
                        border-top: black 1px solid; border-left: black 1px solid; width: 759px; border-bottom: black 1px solid;">
                        <asp:CheckBoxList ID="ckcustomer" runat="server" CssClass="normalTextSmaller" DataValueField="customerid"
                            DataTextField="customername" RepeatColumns="4" RepeatDirection="Horizontal">
                        </asp:CheckBoxList>
                    </div>
                </td>
                <td valign="top" width="13%">
                    <asp:CheckBox ID="Chkallcust" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                        onclick="javascript:SelectAll(this.checked,this.id,'ckcustomer');"></asp:CheckBox>
                </td>
            </asp:Panel>
        </tr>
        <tr>
            <asp:Panel ID="dv" runat="server" Visible="false">
                <td valign="top" align="left" width="20%">
                    <span class="normalTextSmallerBold">Report Viewed by<font color="red"><b></b></font></span>
                </td>
                <td style="height: 21px" valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton ID="rdbdaily" CssClass="normalTextSmallerBold" GroupName="select"
                        Text="Daily" runat="server" Checked="true" />
                    <asp:RadioButton ID="rdbmonthly" CssClass="normalTextSmallerBold" GroupName="select"
                        Text="Mothly" runat="server" />
                </td>
            </asp:Panel>
        </tr>
        <tr>
            <td colspan="4" width="100%">
                <div id="divday" runat="server" style="visibility: visible; position: absolute;">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">From Date<font color="red">*<b></b></font></span>
                            </td>
                            <td style="height: 19px" valign="top" width="67%">
                                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox><span class="normalTextSmallerBold">(DD/MM/YYYY)</span>
                                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                            <td valign="top" width="13%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">To Date<font color="red">*<b></b></font></span>
                            </td>
                            <td style="height: 19px" valign="top" bgcolor="#eeeeee" width="67%">
                                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2"></asp:TextBox><span class="normalTextSmallerBold">(DD/MM/YYYY)</span>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter To date" ControlToValidate="txttodate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                        Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txttodate"
                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                            <td valign="top" width="13%">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="4" width="100%">
                <div id="divmonth" runat="server" style="visibility: hidden; position: absolute;">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">From Month<font color="red"><b></b></font></span>
                            </td>
                            <td style="height: 19px" valign="top" width="67%">
                                <span class="normalTextSmallerBold"></span>
                                <asp:DropDownList ID="ddlfrmonth" runat="server" CssClass="fr2">
                                </asp:DropDownList>
                                &nbsp; <span class="normalTextSmallerBold">From Year</span>
                                <asp:DropDownList ID="ddlfryear" runat="server" CssClass="fr2">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="13%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">To Month<font color="red"><b></b></font></span>
                            </td>
                            <td style="height: 19px" valign="top" bgcolor="#eeeeee" width="67%">
                                <span class="normalTextSmallerBold"></span>
                                <asp:DropDownList ID="ddltomonth" runat="server" CssClass="fr2">
                                </asp:DropDownList>
                                &nbsp; <span class="normalTextSmallerBold">To Year</span>&nbsp;&nbsp;&nbsp;
                                <asp:DropDownList ID="ddltoyear" runat="server" CssClass="fr2">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="13%">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="4" width="100%">
                <div id="div1" runat="server">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="top" align="left" width="25%">
                            <td style="height: 42px" valign="top">
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Style</span>
            </td>
            <td valign="top" width="67%">
                <asp:DropDownList ID="ddlstyle" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>EXCEL</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td valign="top" width="13%">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Report Type<font color="red"><b></b></font></span>
            </td>
            <td style="height: 21px" valign="top" bgcolor="#eeeeee" width="67%">
                <asp:RadioButtonList ID="rdbtype" runat="server" RepeatColumns="5" RepeatDirection="Horizontal"
                    CssClass="normalTextSmallerBold">
                    <asp:ListItem Text="Daywise Route Detail" Value="1" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Daywise Route Summary" Value="2"></asp:ListItem>
                </asp:RadioButtonList>
            </td>
            <td valign="top" width="13%">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3">
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="20%">
                        </td>
                        <td>
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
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
            <td class="normalTextSmaller" style="width: 567px">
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
            <td align="left" width="100%" colspan="4">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>&nbsp; Submit : <b>
                    ALT+S ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel : <b>ALT+C</b></span>
            </td>
        </tr>
    </table>
</asp:Content>
