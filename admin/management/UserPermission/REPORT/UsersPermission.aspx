<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.UsersPermission" CodeFile="UsersPermission.aspx.vb"
    MasterPageFile="~/MPAdminMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../../../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Permission Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }


    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" Text="Permission Report" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="4" cellpadding="0" width="100%" border="0">       
        <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Branch<font color="red"><b></b></font></span>
            </td>
            <td width="62%">
                <asp:CheckBoxList ID="routebranch" runat="server" CssClass="normalTextSmaller" DataValueField="branchid"
                    DataTextField="branchname" RepeatDirection="Horizontal" RepeatColumns="4">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="Chkallbranch" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'routebranch');"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Group<font color="red"><b></b></font></span>
            </td>
            <td width="62%" bgcolor="#eeeeee">
                <asp:CheckBoxList ID="CheckGroupBoxList" runat="server" CssClass="normalTextSmaller"
                    DataValueField="groupid" DataTextField="groupname" RepeatDirection="Horizontal"
                    RepeatColumns="4">
                </asp:CheckBoxList>
            </td>
            <td valign="top" width="13%" >
                <asp:CheckBox ID="ChkGrp" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'CheckGroupBoxList');"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td width="25%" valign="top">
                <span class="normalTextSmallerBold">Report Type<font color="red"><b></b></font></span>
            </td>
            <td width="62%">
                <asp:RadioButtonList ID="radio1" CssClass="normalTextSmaller" runat="server">
                    <asp:ListItem Value="0" Selected="True" Text="Group Permission Report"></asp:ListItem>
                    <asp:ListItem Value="1" Text="Group User Report (Branch, Group)"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Group User Report (Group, Branch)"></asp:ListItem>
                </asp:RadioButtonList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Style</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlstyle" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>EXCEL</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td>
                <input id="lbsubmit" accesskey="s" type="submit" value="Submit"  name="lbsubmit" runat="server">
                &nbsp;&nbsp;
                <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../../Default.aspx');"
                    value="Cancel" runat="server" name="btnclose">
            </td>
        </tr>
    </table>
    <%--<table cellspacing="0" cellpadding="0" width="100%" border="0">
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
                        <td width="25%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>--%>
    <%-- <table>
        <tr>
            <td>
                &nbsp;</td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>--%>
</asp:Content>
