<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmAddLevel" CodeFile="atmAddLevel.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID=CPH1 runat=server ID="c1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine/Stop
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Stop Grp Allocation.&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Grp. Allocation </font> 
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%">
                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">ATM Number</span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../../images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                <div id="dvatm">
                    <asp:DataGrid ID="dgatm" runat="server" AllowPaging="False" BorderColor="#ffffff"
                        BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                        AutoGenerateColumns="False" ShowFooter="true" DataKeyField="atmid" EnableViewState="True"
                        HeaderStyle-BackColor="#eeeeee" Width="100%">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox runat="server" ID="chkhead" OnClick="javascript: return SelectAll(this.checked, this.id,'chkitem');">
                                    </asp:CheckBox>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkitem"></asp:CheckBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label runat="server" Text="ATM Number" ForeColor="Black"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.atmid")%>'
                                        Visible="False" ID="lblatmid"></asp:Label>
                                    <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.atmnumber")%>'
                                        CssClass="normaltextsmaller"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid></div>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="1" cellpadding="1" width="100%">
                    <tr>
                        <td width="35%">
                            &nbsp;</td>
                        <td valign="top" align="right" width="10%">
                            <asp:Button ID="btnsubmit" Text="Submit" runat="server" AccessKey="S"></asp:Button>
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="Button1" onclick="cancelme('mr.aspx')" type="button" value="Cancel" name="lbsubmit"
                                runat="server" accesskey="C"></td>
                        <td width="45%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Cancel : <b>ALT+C</b></span></td>
        </tr>
    </table>
</asp:Content>
