<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Descrepency.aspx.cs" Inherits="BurialAccount_Descrepency" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="form1" runat="server">
    <div>
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
                <td colspan=2 align="Left"  bgcolor="#8caee1">
                    <img alt="" hspace="0" src="../Images/arrow1.gif"  border="0" /> <asp:Label ID="lblHeader" Font-Size="Medium"
                        runat="server"></asp:Label>
                </td>
            </tr>
           <tr>
            <td height="5" colspan="2" valign="top" bgcolor="#ffffff">
                <%--<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
           <tr col>
                <td align="Left"   >
                       <asp:Label ID="labelbranch" Font-Bold="true" runat="server" Text="Branch :"></asp:Label>
                      
                  
                      
                    <asp:Label ID="lblbranch" runat="server" Text="Label"></asp:Label>
                   &nbsp; 
                             <asp:Label ID="Label2" runat="server" Font-Bold="true" Text="Run Date :"></asp:Label>
                      
                      
                    <asp:Label ID="lblrundate" runat="server" Text="Label"></asp:Label>
             </td>
            </tr>

            <tr>
            <td height="10"  valign="top" bgcolor="#ffffff">
                <%--<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
            <tr>
                <td height="400" valign="top" colspan="2" bgcolor="#ffffff">
                    <asp:GridView ID="griddescrepency" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        ShowHeaderWhenEmpty="true" Font-Size="Smaller" EmptyDataText="No Records Found"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" 
                        AllowSorting="True" BorderColor="#ffffff"
                        AllowPaging="True" onpageindexchanging="gridpending_PageIndexChanging" 
                        onsorting="griddescrepency_Sorting" 
                        onrowdatabound="griddescrepency_RowDataBound">
                        <HeaderStyle Font-Bold="True" Width="100px" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingRowStyle CssClass="grid-alternate-item" />
                        <Columns>

                            <asp:TemplateField HeaderText="Stop Name" SortExpression="stopname" HeaderStyle-ForeColor="Black" HeaderStyle-Font-Underline="false">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                               
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositeDate" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Stop Desc." SortExpression="stopdesc" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="9%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                                </ItemStyle>
                              
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositeDate" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopdesc")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField  HeaderText="Address" SortExpression="locationaddres" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                              
                                <ItemTemplate>
                                    <asp:Label ID="lbladdress" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "locationaddres")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Service Type" SortExpression="servicetype" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                             
                                <ItemTemplate>
                                    <asp:Label ID="lblservicetype" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetype")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Route#" SortExpression="routeno" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" Width="4%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                </ItemStyle>
                                
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "routeno")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Cust.Name" SortExpression="CustodianName" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                </ItemStyle>
                            
                                <ItemTemplate>
                                    <asp:Label ID="lblcustodianamr" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CustodianName")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                           <asp:TemplateField  HeaderText="Vehicle No." SortExpression="vehicleno" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                              
                                <ItemTemplate>
                                    <asp:Label ID="lblVehicleno" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vehicleno")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField  >

                           <asp:TemplateField HeaderText="Vehicle Type" SortExpression="vehicletype" HeaderStyle-ForeColor="Black" >
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                           
                                <ItemTemplate>
                                    <asp:Label ID="lblVehicletpe" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vehicletype")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Dep. SlipNo" SortExpression="depslipno" HeaderStyle-ForeColor="Black" >
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                                
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "depslipno")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Dep. Amt" SortExpression="amount_depslip" HeaderStyle-ForeColor="Black"  >
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                                
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "amount_depslip")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Act. Amt" SortExpression="amount_actual" HeaderStyle-ForeColor="Black"  >
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                           
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "amount_actual")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Descr." SortExpression="discripency" HeaderStyle-ForeColor="Black" >
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                              
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "discripency")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Descr.Ent" SortExpression="discripency_entered" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                              
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "discripency_entered")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Descr. pend" SortExpression="discpendingforentered" HeaderStyle-ForeColor="Black">
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                               
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "discpendingforentered")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="lblcr" Font-Names="arial" Text="(c) Copyright Brinks India Pvt. Ltd."
                        runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
