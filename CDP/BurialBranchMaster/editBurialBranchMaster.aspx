<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editBurialBranchMaster"
    MasterPageFile="~/MPBASSMain.master" CodeFile="editBurialBranchMaster.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0" /><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0" /><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Branch<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0" />&nbsp;Location<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0" />&nbsp;Edit Branch Cust Allocatn</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table class="tan-border" cellspacing="0" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server" Text="Edit Burial Bank Branch Master"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">State <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" colspan="2">
                <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="false" DataValueField="Stateid"
                    DataTextField="Statename" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="RngddlState" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlState"
                    ErrorMessage="Please select State " Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Burial Bank <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:DropDownList ID="ddlBankName" runat="server" AutoPostBack="false" DataValueField="burialBankID"
                    DataTextField="bankname" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="RngddlBankName" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlBankName"
                    ErrorMessage="Please select Bank Name " Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
       <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblLocation" runat="server">Location</asp:Label><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txtLocation" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                <asp:RequiredFieldValidator ID="ReqLocation" runat="server" CssClass="normalTextSmaller"
                    ErrorMessage="Please enter Location" ControlToValidate="txtLocation"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblSolID" runat="server">SOL ID</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtSolID" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblRTGSCode" runat="server">RTGS Code</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txtRTGSCode" runat="server" CssClass="fr2" MaxLength="15"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblAddress1" runat="server">Address 1</asp:Label><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtAddress1" runat="server" CssClass="fr2" MaxLength="200" 
                    TextMode="MultiLine" Width="230px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="ReqAddress1" runat="server" CssClass="normalTextSmaller"
                    ErrorMessage="Please enter Address 1" ControlToValidate="txtAddress1"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblAddress2" runat="server">Address 2</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txtAddress2" runat="server" CssClass="fr2" MaxLength="200" 
                    TextMode="MultiLine" Width="229px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblAddress3" runat="server">Address 3</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtAddress3" runat="server" CssClass="fr2" MaxLength="200" 
                    TextMode="MultiLine" Width="228px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblProductBifurcation" runat="server">Product Bifurcation</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txtProductBifurcation" runat="server" CssClass="fr2" 
                    MaxLength="20"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblMICRNonMICR" runat="server">MICR Non MICR</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtMICRNonMICR" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lbltelephoneno" runat="server">Telephone No</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txttelephoneno" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblfaxno" runat="server">Fax No</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtfaxno" runat="server" CssClass="fr2" MaxLength="15"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="5" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="3">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;
                        </td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" />
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server" />
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel" />
                        </td>
                        <td width="42%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="3">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <!--#include File="../includes/footer.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
