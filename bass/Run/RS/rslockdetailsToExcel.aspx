<%--<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rslockdetailsToExcel.aspx.vb" Inherits="Run_RS_rslockdetailsToExcel" %>--%>

<%@ Page Language="VB" AutoEventWireup="false"  CodeFile="rslockdetailsToExcel.aspx.vb" Inherits="BASS.Run_RS_rslockdetailsToExcel" %>


<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">

<html xmlns="http://www.w3.org/1999/xhtml" >
    
         <!-- Include virtual="js/global.js" -->
<head id="Head1" runat="server">
   
</head>
<body topmargin=0 leftmargin=0 rightmargin=0 bottommargin=0>
    <form id="form1" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">            
                       
           <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">           
                <asp:DataGrid ID="dgatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"  
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="false" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                       
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>    
                            <HeaderTemplate>
                                    <asp:Label ID="Label1"  Font-Size="X-Small" runat="server" Text="Branch" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblBranch"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.branchname"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label2"  Font-Size="X-Small" runat="server" Text="Run Date" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label3"  Font-Size="X-Small" runat="server" Text="Route No" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblRunNo"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.routeno"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="7%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label4"  Font-Size="X-Small" runat="server" Text="Atm No" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblAtmNo"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.atmnumber"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="12%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label5"  Font-Size="X-Small" runat="server" Text="Atm Officer" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="AtmOff"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.atmOfficer"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label6"  Font-Size="X-Small" runat="server" Text="Status" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblLock"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.lockstatus"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label7"  Font-Size="X-Small" runat="server" Text="Pin 1" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin1"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin1"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label8"  Font-Size="X-Small" runat="server" Text="Pin 2" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin2"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin2"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label9"  Font-Size="X-Small" runat="server" Text="Pin 3" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin3"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin3"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label10"  Font-Size="X-Small" runat="server" Text="Pin 4" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin4"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin4"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label11"  Font-Size="X-Small" runat="server" Text="Close Seal" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblCloseal"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.closeseal"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label12"  Font-Size="X-Small" runat="server" Text="Audit Count" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblAuditCount"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.auditcount"))%>' Visible="True" />
                                <asp:Label ID="Lbllocktypecode"   Visible ="false" CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.locktypecode"))%>' />
                                <%--<asp:Label ID="Lblisbackupkey"  Visible ="false"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.isbackupkey"))%>'  />--%>                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                       <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label13"  Font-Size="X-Small" runat="server" Text="Open From" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblOpenIn"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.OpenInterface"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label14"  Font-Size="X-Small" runat="server" Text="Close From" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblCloseIn"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.CloseInterface"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="12%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label16"  Font-Size="X-Small" runat="server" Text="Dispature" Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblDepID"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.dispatchername"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="15%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <asp:Label ID="Label15"  Font-Size="X-Small" runat="server" Text="Date and Time " Visible="True" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblPosted"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.transactiondatetime"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>                                      
                                                                                                 
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
               
        
    </table>
    
     
    </form>
</body>
</html>
