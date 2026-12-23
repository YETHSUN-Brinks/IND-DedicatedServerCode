<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Blankpage" CodeFile="Blankpage.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>
<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="ebass">Ebass&nbsp;<img
                alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0"><font face="arial" size="1">&nbsp;<font face="arial" size="1">&nbsp;<a
                    href="../../../default.aspx" title="Information">Information</a></font>&nbsp;<img
                        alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0"><font face="arial" size="1">&nbsp;Ebass</font></font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <table cellspacing="0" cellpadding="0"  width="100%" border="0" class="tan-border">
        <tr>
            <td align="left" width="100%">
                <table height="1" cellspacing="2" cellpadding="1" bgcolor="#ffffff" width="100%"
                    align="left" border="0">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" Text="Page Not Available" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="normalTextSmallerbold" width="35%" height="80">
                            <center>
                                <b><asp:label ID="lblmsg" Text="This Page Is Currently UnAvailable" runat="server"></asp:label></b></center>
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmallerbold" width="35%" height="220" valign="top" align="center">
                                <input type="button" ID="bnback" Visible=false  OnClick="javascript:history.back();" runat="server" value="Back"  />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
