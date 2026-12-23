<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="rsFourWheelerCVLLimitCheck.aspx.vb" Inherits="rsFourWheelerCVLLimitCheck" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <table width="100%">
        <tr>
		<td class="tableHeaderText" align="left"  colspan="2">
                <asp:Label ID="lbltitle" ForeColor="Red" Font-Bold="true" Font-Size="Large"  runat="server"></asp:Label></td>
            
        </tr>
        <tr>
            <td>
                <asp:DataGrid ID="gvCVLLimitStop" runat="server" Width="100%"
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
                                <asp:Label ID="lblStopName" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopname")%>'
                                    Visible="True" />
                                <asp:HiddenField id="hdnisCVLLimitExceed" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.isCVLLimitExceed")%>' />
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label2" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Service Type" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblservicetype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label3" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Arrival Time" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblarrivaltime" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.arrivaltime")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Cash From Branch" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcashfrombranch" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cashfrombranch")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label5" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Pickup/Swap/RT Received" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblin" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Pickup_Swap_RTReceived")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label6" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Loading/Deposit/Delivery/RT Transfer" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblout" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Repl_Delivery_Deposit_RTTransfer")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="Label7" CssClass="normalTextSmaller" Font-Size="X-Small" runat="server"
                                    Text="Stop Liablity" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopliabality" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopLiablity")%>'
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

