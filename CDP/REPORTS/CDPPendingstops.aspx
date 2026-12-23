<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"  CodeFile="CDPPendingstops.aspx.vb" Inherits="CDPPendingstops" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">

    
<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master 
                Run&nbsp;</font>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">       
            <tr>
                <td class="tableheaderText" valign="top" align="left" bgcolor="#117fc0" colspan="2"   >
                    <asp:Label ID="lbltitle" runat="server"> CDP Pending Stops Report </asp:Label>
                </td>
            </tr>
            
            
               <tr style="padding-top:0.5em">
                <td valign="top" align="left" width="5%">
                    <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b>*</b></font></span>
                </td>
                 <td valign="top" align="left"  width="23%">
                            <asp:DropDownList ID="ddlbilltocust" runat="server" CssClass="fr2" Width="40%" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid">
                            </asp:DropDownList>
                            <asp:RangeValidator runat="server" ControlToValidate="ddlbilltocust" MinimumValue="1" MaximumValue="1000" Type="Integer"    CssClass="normaltextsmaller" ErrorMessage="Please select bill to customer" />
                            
                  </td>

               </tr>    
            
            <tr style="padding-top:0.3em">
              
                <td valign="top" align="left" width="5%">
                    <span class="normalTextSmallerBold">From Date<font color="red"> <b>*</b></font></span>
                </td>
              
                <td style="height: 19px" align="left" valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtfromdate" runat="server"  CssClass="fr2"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator
                            ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. dd/mm/yyyy"
                            ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>

                </td>
            </tr>
              <%-- <tr>
                <td valign="top" align="left" width="15%">
                    <span class="normalTextSmallerBold">To Date<font color="red"> <b>*</b></font></span>
                </td>
                <td style="height: 19px" align="left" valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txttodate" runat="server"  CssClass="fr2"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter To date" ControlToValidate="txttodate"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator
                            ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. dd/mm/yyyy"
                            ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            <asp:CompareValidator ID="cmpVal1" ControlToCompare="txtfromdate" ControlToValidate="txttodate" Type="Date" Operator="GreaterThanEqual"  ErrorMessage="ToDate should be greater than or equalof FromDate" runat="server"></asp:CompareValidator>
                </td>
            </tr>
            <tr>
                <td align="left" width="15%">
                 <span class="normalTextSmallerBold">Time<font color="red"> <b>*</b></font></span>
                </td>
                <td>
                <asp:TextBox ID="Txttime" runat="server"  CssClass="fr2"></asp:TextBox >
                <asp:RegularExpressionValidator id="RegularExpressionValidator1" CssClass="normalTextSmaller" runat="server" ErrorMessage="* Please enter correct format." Display="Dynamic" ControlToValidate="Txttime" ValidationExpression="^((0?[1-9]|1[012])(:[0-5]\d){0,2}(\ [AP]M))$|^([01]\d|2[0-3])(:[0-5]\d){1,2}$"></asp:RegularExpressionValidator>
                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter Time" ControlToValidate="Txttime"></asp:RequiredFieldValidator>
                </td>
              
            </tr>--%>
            
            <tr>
                <td width="100%" colspan="3">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="14%">
                                &nbsp;
                            </td>
                            <td valign="top" align="left">
                                <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                    style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                        id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                        name="btnclose" onclick="cancelme('../default.aspx');">
                            </td>
                            <td valign="top" align="left">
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
    </table>
</asp:Content>
