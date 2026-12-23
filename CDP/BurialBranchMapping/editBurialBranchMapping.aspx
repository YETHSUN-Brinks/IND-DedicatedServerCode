<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editBurialBranchMapping"
    MasterPageFile="~/MPBASSMain.master" CodeFile="editBurialBranchMapping.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"/><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"/><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Branch<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0"/>&nbsp;Location<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0"/>&nbsp;Edit Branch Cust Allocatn</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <script language="javascript">
		<!--
        function ValidationCheck() {
            var frm = document.forms[0];
            var vCount = 0;
            for (i = 0; i < frm.length; i++) {
                if (frm.elements[i].name.indexOf('clbBurialBankBranch') != -1) {
                    if (frm.elements[i].checked == true) {
                        vCount++;
                    }
                }

            }

            if (vCount == 0) {

                alert('Please Select atleast One Burial Branch')
                return false;

            }
            else {
                return true;
            }
        }
//-->
    </script>
    <table class="tan-border" cellspacing="0" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server" Text="Edit Burial Bank Branch Mapping"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" colspan="2">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" DataValueField="branchid"
                    DataTextField="branchname" CssClass="fr2">
                </asp:DropDownList>
                &nbsp;<a href="javascript:GetUrl('../branch/editbranch.aspx?flg=3&amp;su=')"><img
                    alt="Add New Branch" src="../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rngddlbranch" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlbranch"
                    ErrorMessage="Please select branch " Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Burial Bank <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" colspan="2">
                <asp:DropDownList ID="ddlBankName" runat="server" AutoPostBack="True" DataValueField="burialBankID"
                    DataTextField="bankname" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="RngddlBankName" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlBankName"
                    ErrorMessage="Please select Bank Name " Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Burial Branch</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" width="50%">
                <asp:CheckBoxList ID="clbBurialBankBranch" runat="server" DataValueField="burialBankBranchID" RepeatColumns="4" RepeatDirection="Horizontal"
                    DataTextField="BurialBranchName" CssClass="normalTextSmallerbold">
                </asp:CheckBoxList>
            </td>
            <td valign="top" align="left" width="25%" bgcolor="#eeeeee">
                <asp:CheckBox runat="server" Text='Select All' CssClass="normaltextsmallerbold" OnClick="javascript: return SelectAll(this.checked, this.id,'clbBurialBankBranch');"
                    ID="CheckBox1"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" colspan="2">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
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
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server"/>
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server"/>
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel"/>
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
