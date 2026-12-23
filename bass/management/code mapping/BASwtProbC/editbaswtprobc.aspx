<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editBASwtProbC" MasterPageFile="~/MPBASSMain.master"
    CodeFile="editBASwtProbC.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    
                <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Prob Code<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit BAIPLSwitchProb Integratn</font>						

        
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
                    <asp:DropDownList ID="ddlcust" runat="server" CssClass="fr2" DataTextField="networkname"
                        DataValueField="networkid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp;<a href="javascript:GetUrl('../../switch/switch/editnetwork.aspx?flg=3&amp;su=')"><img
                        alt="Add New Switch" src="../../../images/new.gif" border="0"></a>
                    <asp:RequiredFieldValidator ID="rfvddlswitch" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please select Switch " ControlToValidate="ddlcust"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvcust" ControlToValidate="ddlcust" CssClass="normalTextSmallerBold" MinimumValue="1"
                            MaximumValue="9999999" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please Select the Switch"
                            runat="server"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Switch Problem Code <font color="red"><b>*</b></font></span></td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlSwtProbC" runat="server" CssClass="fr2" DataTextField="problem"
                        DataValueField="networkproblemid">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../code mapping/SwtProbC/editswtprobc.aspx?flg=3&amp;su=')">
                        <img alt="Add New Switch Problem Code" src="../../../images/new.gif" border="0"></a>
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please select Switch Probelm Code" ControlToValidate="ddlSwtProbC"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvspc" ControlToValidate="ddlSwtProbC" CssClass="normalTextSmallerBold" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select Switch Problem Code" MaximumValue="9999999"
                            MinimumValue="1" runat="server"></asp:RangeValidator></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">BA Problem Code<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlBAProbC" runat="server" CssClass="fr2" DataTextField="problem"
                        DataValueField="problemcodeid">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../servicecode/problemcode/editproblemcode.aspx?flg=3&amp;su=')">
                        <img alt="Add New Switch Problem Code" src="../../../images/new.gif" border="0"></a>
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please select BA Switch Problem Code" ControlToValidate="ddlBAProbC"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvbpc" ControlToValidate="ddlBAProbC" CssClass="normaltextsmallerbold" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please Select BA Problem Code" MaximumValue="9999999"
                            MinimumValue="1" runat="server"></asp:RangeValidator></td>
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
