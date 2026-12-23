<%@ Page Title="Add Stop Cashlimit" Language="C#" MasterPageFile="~/MPBASSMain.master"
    AutoEventWireup="true" CodeFile="AddStopCashlimit.aspx.cs" Inherits="management_cit_STOPS_AddStopCashlimit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp; E-Master &nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0"
                        src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp; Add Stop
                            Cashlimit </font></font></font>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">       
        <tr>
            <td valign="top">
                <table cellspacing="0" cellpadding="1" border="0" width="50%">
                    <tr>
                        <td class="smlheading" valign="top" width="17%">
                            Stop
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                        <td class="smlheading" valign="top" width="17%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtStop" runat="server" />
                            &nbsp;
                        </td>
                        <td width="17%">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="s" OnClick="ibsearch_Click"></asp:ImageButton>
                        </td>
                        <td>
                            <asp:Button Text="Upload Excel" ID="btnback" runat="server" OnClick="btnback_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <div style="padding-top: 10px;" class="tan-border">
        <asp:GridView ID="gvstopcashlimit" runat="server" SkinID="gvSkin" 
            AllowSorting="True" CssClass="Gridview tan-border" Font-Size="12px"
            AutoGenerateColumns="False" BackColor="White" BorderColor="#ffffff" Width="1100px"
            BorderStyle="none" BorderWidth="1px" CellPadding="2" GridLines="Vertical" AllowPaging="true"
            PageSize="10" Font-Names="Arial" OnPageIndexChanging="gvstopcashlimit_PageIndexChanging"
            OnRowCommand="gvstopcashlimit_RowCommand" OnRowDataBound="gvstopcashlimit_RowDataBound"
            OnRowEditing="gvstopcashlimit_RowEditing" OnRowDeleting="gvstopcashlimit_RowDeleting"
            EmptyDataText="No Record Found" ShowHeaderWhenEmpty="True" 
            onsorting="gvstopcashlimit_Sorting">
            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
            <AlternatingRowStyle BackColor="#f2efef" />
            <Columns>
                <asp:TemplateField>
                    <HeaderTemplate>
                        <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='EditStopcashlimit.aspx?stopcashlimitid=0'
                            ImageUrl="../../../images/new.gif" ToolTip="Add new"></asp:HyperLink>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="ibedit" ImageUrl="../../../images/icon-pencil.gif" runat="server"
                            CommandName="Edit" CommandArgument='<%#((GridViewRow)Container).RowIndex %>'
                            ToolTip="Edit" OnClientClick="return confirm('Are you sure you want edit');" />&nbsp;&nbsp;
                        <asp:ImageButton ID="ibdelete" ImageUrl="../../../images/icon-delete.gif" runat="server"
                            CommandName="Delete" CommandArgument='<%#((GridViewRow)Container).RowIndex %>'
                            ToolTip="Delete" OnClientClick="return confirm('Are you sure you want delete');" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Sr No." Visible="false" >
                    <ItemTemplate>
                        <asp:Label ID="lblSRNO" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stop Name" SortExpression="StopName">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfStopid" runat="server" Value='<%# Bind("Stopid") %>' />
                        <asp:HiddenField ID="hfStopCashlimitID" runat="server" Value='<%# Bind("StopCashlimitID") %>' />
                        <asp:Label ID="LblStopName" runat="server" Font-Size="12px" Text='<%# Bind("StopName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cash Limit" SortExpression="CashLimit">
                    <ItemTemplate>
                        <asp:Label ID="Lblcashlimit" runat="server" Text='<%# Bind("CashLimit") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="From Date" SortExpression="FromDate" >
                    <ItemTemplate>
                        <asp:Label ID="Lblfromdate" runat="server" Text='<%# Bind("FromDate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="To Date" SortExpression="ToDate">
                    <ItemTemplate>
                        <asp:Label ID="Lbltodate" runat="server" Text='<%# Bind("ToDate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Remarks" SortExpression="Remarks">
                    <ItemTemplate>
                        <asp:Label ID="LblRemarks" runat="server" Text='<%# Bind("Remarks") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <RowStyle BackColor="#ffffff" Font-Size="Small" ForeColor="Black" />
            <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#3B5686" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#f2efef" Font-Bold="True" />
        </asp:GridView>
    </div>
</asp:Content>
