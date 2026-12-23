<%@ Control Language="VB" AutoEventWireup="false" CodeFile="AtmInRouteSheet.ascx.vb"
    Inherits="UserControls_AtmInRouteSheet" %>
<table width=100%>
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" >
            <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
            
    </tr>
    <tr>
        <td align="left"  valign="top"  bgcolor="#ffffff" >
            <asp:DataGrid ID="dgdetail" DataKeyField="statusid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                BorderColor="#ffffff" AllowPaging="false">
                <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                <Columns>
                    <asp:TemplateColumn HeaderText="Branch">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left" CssClass="grid-first-item" VerticalAlign="Top"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="RunDate">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left" CssClass="grid-first-item" VerticalAlign="Top"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lblvehicle" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Run">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lblusername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Start Time">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lblempname" CssClass="normalTextSmaller" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.starttime"))%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Stop Time">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lblbrname" CssClass="normalTextSmaller" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.endtime"))%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="AtmId">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lbllogintime" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Status">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lbllogouttime" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.statusname")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Lock Close">
                        <HeaderStyle HorizontalAlign="Left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lbluserip" CssClass="normalTextSmaller" runat="server" Text='<%#GetLock(DataBinder.Eval(Container, "DataItem.islockclose"))%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                </Columns>
            </asp:DataGrid>
        </td>
    </tr>
</table>
