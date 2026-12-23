<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.stopdtlaccessorieslist" CodeFile="stopdtlaccessorieslist.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>

<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine/Stop
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Accessories.&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Assign Stop Acc. </font> 
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table cellspacing="1" cellpadding="1" border="0" width="100%" class="tan-border">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td width="20%">
                <asp:Label runat="server" CssClass="normaltextsmallerbold" Text='Stop ID'></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblatmno" CssClass="normaltextsmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="20%">
                <asp:Label runat="server" Text='Accessories Assigned' CssClass="normaltextsmallerbold"></asp:Label>
            </td>
            <td bgcolor="#eeeeee">
                <asp:CheckBoxList runat="server" ID="cbldtlaccessories" CssClass="normaltextsmallerbold"
                    DataValueField="stopdtlAssid" DataTextField="name">
                </asp:CheckBoxList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
            </td>
            <td>
                <asp:Button runat="server" Text='Submit' ID="btnsubmit" AccessKey="S"></asp:Button>&nbsp;&nbsp;<asp:Button
                    ID="btnsubmite" runat="server" Text='Submit And Exit' AccessKey="E"></asp:Button>&nbsp;&nbsp;<asp:Button
                        runat="server" ID="btncancel" Text='Cancel' AccessKey="C"></asp:Button>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                    HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font class="normaltextsmaller" color="Red">*</font><font class="normaltextsmaller">Submit:<b>ALT+S</b>
                    Submit And Exit:<b>ALT+E </b>Cancel:<b>ALT+C</b></font></td>
        </tr>
    </table>
</asp:Content>
