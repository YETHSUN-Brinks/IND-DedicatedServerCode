<%@ Page Language="VB"  AutoEventWireup="false"  MasterPageFile="~/MPBASSMain.master" CodeFile="CDPRegisterReport.aspx.vb" Inherits="REPORTS_CDPRegisterReport" %>


<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Reports<img
                alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;
                    Summary Report&nbsp;</font></font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language="javascript" type="text/javascript">

        function CheckTodate() {

            var fromdate = document.getElementById('<%=txtfromdate.ClientID%>')


            if (fromdate.value != "") {
                if (getdateValidationGT('<%=txtfromdate.ClientID%>', 'From ') == false) {
                    return false;
                }

            }

            if (Page_ClientValidate() == true) {
                return true;
            } else {
                return false;
            }
            return true;
        }




    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server">Summary Report </asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b></b></font></span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:Label ID="Label111" Style="font-size: xx-small" runat="server" Text="(Ex. DD/MM/YYYY)"></asp:Label>
                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
            <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">To Date<font color="red"> <b></b></font></span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtTodate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:Label ID="Label1111" Style="font-size: xx-small" runat="server" Text="(Ex. DD/MM/YYYY)"></asp:Label>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
            </td>
            <td valign="top" colspan="">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                            <div style="height: 200; overflow: auto; border: solid 1px Black; border-color: Black">
                                <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                    RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                    AutoPostBack="true" RepeatColumns="4">
                                </asp:CheckBoxList>
                            </div>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                                ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                Text="Select All" />
                        </td>
                    </tr>
                </table>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b></b></font>
                </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <%--   <asp:DropDownList ID="chkbillcust" runat="server" CssClass="fr2" AutoPostBack="true"
                    DataTextField="billtocustomer" DataValueField="billtocustomerid" Style="margin-bottom: 0px">
                </asp:DropDownList>--%>
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                            <div style="height: 170; overflow: auto; border: solid 1px Black; border-color: Black">
                                <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbillcust"
                                    RepeatDirection="Horizontal" DataValueField="billtocustomerid" DataTextField="billtocustomer"
                                    RepeatColumns="4" AutoPostBack="true">
                                </asp:CheckBoxList>
                            </div>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox2" onClick="javascript:SelectAll(this.checked,this.id,'chkbillcust');"
                                Text="Select All" AutoPostBack="true" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
        <tr runat="server" id="tsservicecustomer">
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Service Customer<font color="red"> <b></b></font>
                </span>
            </td>
            <%-- <td  valign="top" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlcustname"  runat="server" CssClass="fr2" DataTextField ="customername" DataValueField ="customerid">
           </asp:DropDownList>
                            </td>--%>
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                            <div style="height: 170; overflow: auto; border: solid 1px Black; border-color: Black">
                                <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                                    DataValueField="customerid" DataTextField="customername" RepeatColumns="4">
                                </asp:CheckBoxList>
                            </div>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                                Text="Select All" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" style="width: 202px">
                        </td>
                        <td  align="left">
                            &nbsp;<input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px" onclick="return lbsubmit_onclick()">&nbsp;&nbsp;
                                
                                <input id="btnclose" style="width: 92px;
                                    height: 24px" accesskey="C" type="button" value="Cancel" name="btnclose" onclick="cancelme('../default.aspx');">
                        </td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
