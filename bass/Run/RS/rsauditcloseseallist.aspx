<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rsauditcloseseallist.aspx.vb" Inherits="BASS.Run_RS_rsauditcloseseallist" MasterPageFile="~/MPBASSMain.master" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Atm Close Seal and Audit Count Data Entry Done</asp:Label></td>
        </tr> 
        <tr>
        <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" DataKeyField="dailyrunid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"  
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="True" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label1" CssClass="normalTextSmaller"  Font-Size ="X-Small" runat="server" Text="Branch Name" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblBranch" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>                        
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label2" CssClass="normalTextSmaller" Font-Size ="X-Small" runat="server" Text="Run Date" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblRunDate" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rundate")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>  
                        
                         <asp:TemplateColumn>
                                  <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label3" CssClass="normalTextSmaller" Font-Size ="X-Small" runat="server" Text="Run No" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblRunNo" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>                        
                        
                        
                        <asp:TemplateColumn>
                                  <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label4" CssClass="normalTextSmaller" Font-Size ="X-Small" runat="server" Text="Atm id" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblAtmId" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmids")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>                   
                        
                        
                        <asp:TemplateColumn>
                                  <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label5" CssClass="normalTextSmaller" Font-Size ="X-Small" runat="server" Text="Audit Count" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblAuditCount" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.auditcount")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>                   
                        
                        <asp:TemplateColumn>
                                  <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label6" CssClass="normalTextSmaller" Font-Size ="X-Small" runat="server" Text="Close Seal" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblCloseSeal" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.closeseal")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>                   
                       
                       <asp:TemplateColumn>
                                  <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                             <asp:Label ID="Label6" CssClass="normalTextSmaller" Font-Size ="X-Small" runat="server" Text="Atm" Visible="True" />                              
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />--%>
                                    <asp:Label ID="LblAtm" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>                   
                    </Columns>
                </asp:DataGrid>
                <asp:Label ID="LblText"  CssClass="normalTextSmaller" runat="server"  ForeColor="red" Text="Please Contact CSC to close above ATM Locks and then retry." Font-Size="Medium"></asp:Label>
            <br />
            <br />
                
 <%--<asp:Label ID="Lbl" CssClass="normalTextSmaller" runat="server" Text="" </asp:Label>--%> 
 
 <asp:Button ID="CmdBack" Text="Back" runat="server" />
            </td>
        </tr>       
    </table>
</asp:Content>
