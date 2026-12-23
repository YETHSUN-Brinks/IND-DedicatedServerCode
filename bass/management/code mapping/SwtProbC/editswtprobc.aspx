<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editSwtProbC" MasterPageFile="~/MPBASSMain.master"
    CodeFile="editSwtProbC.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    
               <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Problem code<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Switch Prob Desc.</font>
         
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tbody>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Switch<font color="red"><b>*</b></font></span></td>
                <td valign="top">
                    <asp:DropDownList ID="ddlswitch" runat="server" CssClass="fr2" DataTextField="networkname"
                        DataValueField="networkid">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../switch/switch/editnetwork.aspx?flg=3&amp;su=')">
                        <img alt="Add New City" src="../../../images/new.gif" border="0"></a>
                    <asp:RequiredFieldValidator ID="rfvddlswitch" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please select Switch " ControlToValidate="ddlswitch"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvswitch" ControlToValidate="ddlswitch" CssClass="normaltextsmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please Select Switch" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Switch Problem Code <font color="red"><b>*</b></font></span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtproblemcode" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox><asp:RequiredFieldValidator
                        ID="rfvproblemcode" runat="server" Display="Dynamic" ErrorMessage="Please enter Switch Problem code"
                        ControlToValidate="txtproblemcode" CssClass="normalTextSmaller"></asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Switch Problem <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtproblem" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                        ID="rfvproblem" runat="server" Display="Dynamic" ErrorMessage="Please enter Switch Problem name"
                        ControlToValidate="txtproblem" CssClass="normalTextSmaller"></asp:RequiredFieldValidator></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Remarks</span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtremarks" runat="server" MaxLength="400" CssClass="fr2" TextMode="MultiLine"
                        Rows='4' Width='320'></asp:TextBox></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top">
                    <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                        DisplayMode="BulletList"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="25%">
                            </td>
                            <td valign="top" align="left" width="8%">
                                <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                    accesskey="s"></td>
                            <td valign="top" align="left" width="15%">
                                <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                    accesskey="e"></td>
                            <td valign="top" align="left" width="10%">
                                <input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c">
                            <td width="42%">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
            </tr>
            <tr>
                <td align="center" width="100%" colspan="2">
                    <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
                </td>
            </tr>
        </tbody>
    </table>
</asp:Content>
