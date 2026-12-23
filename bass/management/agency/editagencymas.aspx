<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="editagencymas.aspx.vb" Inherits="BASS.editagencymas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"/><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"/><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Agency<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Agency Details</font>	
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
<table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2" style="height: 10px">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Agency Name<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                 <asp:TextBox ID="txtagency" runat="server" CssClass="fr2"></asp:TextBox>&nbsp;&nbsp;
                <asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator2" runat="server" EnableClientScript="True" Display="Dynamic"
                    CssClass="normalTextSmallerBold" ErrorMessage="Please enter the agency name" ControlToValidate="txtagency"></asp:RequiredFieldValidator>
            </td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Agency Code<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                 <asp:TextBox ID="txtCode" runat="server" CssClass="fr2"></asp:TextBox>&nbsp;&nbsp;
                <asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator3" runat="server" EnableClientScript="True" Display="Dynamic"
                    CssClass="normalTextSmallerBold" ErrorMessage="Please enter the agency code" ControlToValidate="txtCode"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Agency Type<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddltype" runat="server">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                    <asp:ListItem Value="1">InHouse</asp:ListItem>
                    <asp:ListItem Value="2">OutSource</asp:ListItem>
                </asp:DropDownList>
                &nbsp;&nbsp;
                <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddltype" ErrorMessage="Please select agency type" 
                    Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
     <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Address</span>
            </td>
            <td valign="top">
                 <asp:TextBox ID="txtAddress" runat="server" CssClass="fr2" Rows="3" 
                     TextMode="MultiLine" Width="322px"></asp:TextBox>&nbsp;&nbsp;
            </td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Pin Code</span>
            </td>
            <td valign="top">
                 <asp:TextBox ID="txtpin" runat="server" CssClass="fr2" MaxLength="8"></asp:TextBox>&nbsp;&nbsp;
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmallerBold"
                ControlToValidate="txtpin" ErrorMessage="Please enter only numeric values." ValidationExpression="^[0-9]*$" > </asp:RegularExpressionValidator>
            </td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Phone No</span>
            </td>
            <td valign="top">
                 <asp:TextBox ID="txtphone" runat="server" CssClass="fr2" MaxLength="15"></asp:TextBox>&nbsp;&nbsp;
                 <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmallerBold"
                ControlToValidate="txtphone" ErrorMessage="Please enter only numeric values." ValidationExpression="^[0-9]*$" > </asp:RegularExpressionValidator>
            </td>
        </tr>
         <tr>
            <td colspan="2">
                <br />
            </td>
        </tr>

        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="22%">
                            &nbsp;
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"  accesskey="s"/>
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" runat="server" accesskey="c" type="button" value="Cancel"/>
                        </td>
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
            <td valign="top" colspan="2" height="215">
                <%--<span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>--%>
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Add : <b>ALT+S </b>
                </span>&nbsp; <span class="normalTextSmaller"><font color="red"><b></b></font>Cancel
                    : <b>ALT+C </b></span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
    </table>
</asp:Content>
