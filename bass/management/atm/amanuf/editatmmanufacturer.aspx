<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editatmManufacturer" CodeFile="editatmManufacturer.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
 <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop <img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Hardware<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Manufacturer</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM Manufacturer Code <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtatmManufacturercode" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtatmManufacturercode"
                    ErrorMessage=" Please enter Atm Manufacturer code" Display="Dynamic"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM Manufacturer Name <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtatmManufacturer" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator
                    ID="rfvatmManufacturer" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtatmManufacturer"
                    ErrorMessage=" Please enter Atm Manufacturer name" Display="Dynamic"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Address</span></td>
            <td valign="top">
                <asp:TextBox ID="txtaddress" runat="server" MaxLength="100" CssClass="fr2" Rows='4'
                    Width='320' TextMode="MultiLine"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlcityname" runat="server" CssClass="fr2" DataValueField="cityid"
                    DataTextField="cityname">
                </asp:DropDownList>
                &nbsp;<a href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><img
                    src="../../../images/new.gif" border="0" alt="Add New City"></a>
                <asp:RangeValidator ID="rvcityname" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcityname"
                    ErrorMessage=" Please select city" Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Pincode</span></td>
            <td valign="top">
                <asp:TextBox ID="txtpincode" runat="server" MaxLength="6" CssClass="fr2"></asp:TextBox>
                <asp:RangeValidator ID="rvpin" Type="Integer" runat="server" CssClass="normalTextSmaller"
                    MinimumValue="100001" MaximumValue="999999" ErrorMessage="Please enter proper Pincode."
                    ControlToValidate="txtpincode"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Telephone </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txttelephone" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Fax </span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtfaxno" runat="server" MaxLength="50" CssClass="fr2"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Email Id</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtemailid" runat="server" MaxLength="200" CssClass="fr2"></asp:TextBox><asp:RegularExpressionValidator
                    ID="revemailid" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtemailid"
                    ErrorMessage="Please enter proper email Id" Display="Dynamic" ValidationExpression="\S+@\S+\.\S+"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top">
                <asp:TextBox ID="txtremarks" runat="server" MaxLength="500" CssClass="fr2" Rows='4'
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
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel">
                        </td>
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
    </table>
</asp:Content>
