<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="rsStopEntryNotDone.aspx.vb" Inherits="Run_RS_rsStopEntryNotDone" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <table width="100%">
        <tr>
		<td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Please complete following Stop data entry in eCDP system</asp:Label></td>
            
        </tr>
        <tr>
            <td>
                <asp:DataGrid ID="gvStopsNotUpdated" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="True" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Stop Name" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblStopName" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.StopName")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Description" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblStopDesc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Description")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                
            </td>
        </tr>
<tr>
	<td>
<asp:Button ID="btnRefresh" runat="server" Text="Refresh" visible="false" />
<input type="button" value="Back" onclick="window.history.back();" />
</td>
</tr>
    </table>
</asp:Content>

