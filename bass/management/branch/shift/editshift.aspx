<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editshift"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editshift.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
 
                              <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Shift<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Shift Details</font> 
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


                <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
                        <tbody>
                            <tr>
                                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                                    <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerBold">Shift No<font color="red"> <b>*</b></font></span>
                                </td>
                                <td valign="top">
                                    <asp:TextBox ID="txtshiftno" runat="server" MaxLength="100" CssClass="fr2"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                                        ControlToValidate="txtshiftno" ErrorMessage="Please enter Shift No" Display="Dynamic"></asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span>
                                </td>
                                <td valign="top" bgcolor="#eeeeee">
                                    <asp:TextBox ID="txtshift" runat="server" MaxLength="100" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator
                                        ID="rfvbranch" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtshift"
                                        ErrorMessage="Please enter Shift" Display="Dynamic"></asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerBold">Start Time <font color="red"><b>*</b></font></span>
                                </td>
                                <td valign="top">
                                    <asp:TextBox ID="txtstarttime" runat="server" MaxLength="5" CssClass="fr2"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmaller"
                                        ControlToValidate="txtstarttime" ErrorMessage="Please enter Start Time" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstarttime"
                                        CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                                        ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerBold">End Time <font color="red"><b>*</b></font></span>
                                </td>
                                <td valign="top" bgcolor="#eeeeee">
                                    <asp:TextBox ID="txtendtime" runat="server" MaxLength="5" CssClass="fr2"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator3" runat="server" CssClass="normalTextSmaller"
                                        ControlToValidate="txtendtime" ErrorMessage="Please enter Stop Time" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtendtime" CssClass="normalTextSmaller"
                                        Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                        runat="server"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerBold">Remarks</span></td>
                                <td valign="top">
                                    <asp:TextBox ID="txtremarks" runat="server" MaxLength="250" CssClass="fr2" Rows='4'
                                        Width='320' TextMode="MultiLine"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerbold">
                                        <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                                <td valign="top" bgcolor="#eeeeee">
                                    <asp:TextBox ID="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td valign="top" align="left" width="25%">
                                    <span class="normalTextSmallerbold">
                                        <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                                <td valign="top">
                                    <asp:TextBox ID="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                                        DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                                        EnableClientScript="True"></asp:ValidationSummary>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <font color="red">
                                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
                                            Text="Please select Vendor Name"></asp:Label></font></td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <font color="red">
                                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                                            Text="Please select Product Name"></asp:Label></font></td>
                            </tr>
                            <tr>
                                <td width="100%" colspan="2">
                                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                                        <tr>
                                            <td width="25%">
                                            </td>
                                            <td valign="top" align="left" width="8%">
                                                <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                                            </td>
                                            <td valign="top" align="left" width="15%">
                                                <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                                    runat="server">
                                            <td valign="top" align="left" width="10%">
                                                <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel"></td>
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
                                <td valign="top" colspan="2" align="center">
                                    <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
                                </td>
                            </tr>
                        </tbody>
                    </table>
      </asp:Content>          