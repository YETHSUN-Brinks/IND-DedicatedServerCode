<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="Branch_Details.aspx.cs" Inherits="management_branch_branch_Branch_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <div>
       <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Zone
                        </td>
                        <td class="smlheading" valign="top" align="left" width="20%">
                            State
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Status
                        </td>
                        
                        </tr>
                    <tr>
                        <td valign="top">
                           <asp:DropDownList ID="ddlZone" runat="server" CssClass="fr4" AutoPostBack="True" Width="200" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged">
                            </asp:DropDownList>

                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="fr4" AutoPostBack="True" Width="200">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" AutoPostBack="True" Width="200">
                            </asp:DropDownList>
                        </td>

                          <td valign="top">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="fr2" AutoPostBack="True" Width="100">
                                <asp:ListItem Text="Pending" Selected="True" Value="1" />
                                <asp:ListItem Text="Completed" Selected="False" Value="2" />
                            </asp:DropDownList>
                        </td>

                        <td valign="top" width="15%">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="~/Images/search1.gif" AlternateText="Search"
                                AccessKey="s" onclick="ibsearch_Click" ></asp:ImageButton>
                            <br />
                            <br />
                        </td>
                    </tr>
                </table>
                </div>
    <div>
     <table cellspacing="2" cellpadding="0" border="0" width="100%">
     <tr>    
     <td>
    <asp:GridView ID="GVBranchDetails" runat="server" SkinID="gvSkin" 
             AllowSorting="True" OnRowDataBound="OnRowDataBound" ShowHeaderWhenEmpty="true"
                AutoGenerateColumns="False" BackColor="White" BorderColor="White" 
             Width="980px" OnPageIndexChanging="OnPageIndexChanging"
                BorderStyle="None" BorderWidth="1px" CellPadding="3" 
             GridLines="Vertical" Font-Names="verdana" OnSorting="GVBranchDetails_Sorting"
               PageSize="15" AllowPaging="true">
               <Columns>
                        <asp:TemplateField ItemStyle-HorizontalAlign="center">
                        <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:CheckBox ID="ChkBoxAll" runat="server" OnCheckedChanged="ChkBoxAll_CheckedChanged"
                                    AutoPostBack="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="ChkBoxSingle" runat="server" OnCheckedChanged="ChkBoxSingle_CheckedChanged"
                                    AutoPostBack="True" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>

                        
                        <asp:TemplateField ItemStyle-HorizontalAlign="center" HeaderText="Zone Name">
                        <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblZonename" runat="server" Text='<%# Bind("zonename") %>'></asp:Label>
                                <asp:HiddenField runat="server" ID="hfzoneid" Value='<%# Eval("zoneid") %>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>
                         <asp:TemplateField ItemStyle-HorizontalAlign="center" HeaderText="State Name" >
                         <HeaderStyle HorizontalAlign="Center" Width="180px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="180px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblstatename" runat="server" Text='<%# Bind("statename") %>'></asp:Label>
                                <asp:HiddenField runat="server" ID="hfstateid" Value='<%# Eval("stateid") %>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>

                         <asp:TemplateField ItemStyle-HorizontalAlign="center" HeaderText="Branch Name" >
                         <HeaderStyle HorizontalAlign="Center" Width="140px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="140px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" runat="server" Text='<%# Bind("branchname") %>'></asp:Label>
                                <asp:Label ID="lblBranchID" runat="server" Visible="false"  Text='<%# Bind("BranchID") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>

                          <asp:TemplateField ItemStyle-HorizontalAlign="center" HeaderText="Servicing Branch" ItemStyle-Width="200px">
                          <HeaderStyle HorizontalAlign="Center" Width="200px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="200px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:RadioButton ID="radio_Self" Text="Self "  AutoPostBack="true" runat="server" GroupName="grp1" Enabled="false" 
                                OnCheckedChanged="radio_Self_CheckedChanged"/>
                                <asp:RadioButton ID="radio_Other" Text="Other Branch" runat="server"  AutoPostBack="true" GroupName="grp1"  Enabled="false"
                                 OnCheckedChanged="radio_Other_CheckedChanged"/>
                                 <asp:HiddenField runat="server" ID="hfType" Value='<%# Eval("Type") %>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>

                          <asp:TemplateField HeaderText="Select Branch" ItemStyle-HorizontalAlign="Center">
                          <HeaderStyle HorizontalAlign="Center" Width="145px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="145px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlServicingBranch" runat="server" Width="170px" TextAlign="Right" Enabled="false"
                                    AutoSelectOnMatch="True" AutoPostBackFlags-SelectionChanged="off" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:HiddenField runat="server" ID="hfServicingBranchID" Value='<%# Eval("ServicingBranchID") %>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>

                         <asp:TemplateField>
                          <HeaderStyle HorizontalAlign="Center" Width="30px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="30px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Button ID="btnSave" runat="server" Text="Save" Width="60px" OnClick="btnSSave_click"
                                    Enabled="false" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        </Columns>

                <RowStyle BackColor="White" Font-Size="Small" ForeColor="Black" />
                <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                <PagerStyle BackColor="#EEEEEE" ForeColor="Black" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#3B5686" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#EEEEEE" Font-Bold="True" ForeColor="White" />
                <AlternatingRowStyle BackColor="#DCDCDC" />
            </asp:GridView>

            </td>
            </tr>
            </table>

            <table width="50%">
            <tr>
                <td  align="left">
                    <asp:Button ID="btnaSave" runat="server" Text="Save All" Width="80px"  
                        Enabled="false" onclick="btnaSave_Click" />
                    &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnaBack" runat="server" Text="Cancel" Width="80px" 
                        Enabled="false" onclick="btnaBack_Click" />
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

