<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SafeDetails.aspx.vb" Inherits="REPORTS_BNAReport_SafeDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Styles/grid.css" rel="stylesheet" type="text/css" />
    <script src="http://code.jquery.com/jquery-1.10.1.min.js"></script>
    <script src="bootstrap.min.js"></script>
    <script src="carousel.js"></script>
    <script src="bootstrap/js/jquery-1.12.0.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.6/jquery.min.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js"
        type="text/javascript"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css"
        rel="Stylesheet" type="text/css" />
    <script type="text/javascript">
        $(function () {
            $("[id$=txtfromdate]").datepicker({
                dateFormat: 'yy-mm-dd'

                //                showOn: 'button',
                //                buttonImageOnly: true,
                //                buttonImage: 'http://jqueryui.com/demos/datepicker/images/calendar.gif'
            });
            $("[id$=txttodate]").datepicker({
                dateFormat: 'yy-mm-dd'


            });
        });
    </script>
    <style type="text/css">
        .footer
        {
            position: absolute;
            height: 20px;
            width: 99%;
            margin: auto;
            bottom: 0px;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td colspan="2" align="Left" bgcolor="#8caee1">
                <asp:Label ID="lblHeader" Font-Size="Medium" runat="server" Font-Bold="True" ForeColor="Black">Fault Denomination Details</asp:Label>
            </td>
        </tr>
        <tr>
            <td height="10" valign="top" bgcolor="#ffffff">
                <%--<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <table cellspacing="2" cellpadding="0" border="0" width="100%">
        </table>
        <br />
        <tr col>
            <td align="Left">
                <asp:Label ID="Safeno" runat="server" Text="Safe No :" Font-Bold="True"></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lblsafeno" runat="server" Text="Label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label2" runat="server" Text="User ID  :" Font-Bold="True"></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lblDepartment" runat="server" Text="Label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
               <%-- <asp:Label ID="Label1" runat="server" Text="location :" Font-Bold="True"></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lblbillcustomer" runat="server" Text="Label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label4" runat="server" Text="Service Customer  :" Font-Bold="True"
                    Visible="false"></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lblservicecustomer" runat="server" Text="Label" Visible="false"></asp:Label>
--%>               
                &nbsp;&nbsp;
                <asp:Label ID="Label3" runat="server" Text="Deposite Date  :" Font-Bold="True"></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lbldepositedate" runat="server" Text="Label" ></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="Label5" runat="server" Text="Transaction Id :" Font-Bold="True"></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lbltransid" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="10" valign="top" bgcolor="#ffffff">
                <%--<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:GridView ID="Transactiondetailgrid" runat="server" Width="1100px" HeaderStyle-BackColor="#eeeeee"
                    Font-Size="Small" ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found"
                    EnableViewState="True" AutoGenerateColumns="False" BorderStyle="None" CellSpacing="0"
                    Font-Names="verdana" BorderWidth="1 px" AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="True" PageSize="05">
                    <HeaderStyle Font-Bold="True" Width="80px" Font-Underline="false"></HeaderStyle>
                    <Columns>
                       <asp:TemplateField HeaderText="Sr.No">
                            <HeaderStyle HorizontalAlign="Center" ForeColor="Black" Width="7%"
                                VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="7%"></ItemStyle>
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Denomination">
                            <HeaderStyle HorizontalAlign="Center" ForeColor="Black" Width="7%"
                                VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="7%"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="transid" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "denom")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                       <asp:TemplateField HeaderText="Serial No">
                            <HeaderStyle HorizontalAlign="Center" ForeColor="Black" Width="7%"
                                VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="7%"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="Department" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "serialno")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                       
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align="center" style="margin-top: 100px">
          <%--  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <asp:Button ID="close" runat="server" Text="Close" />--%>
            </td>
        </tr>
    </table>
    <br />
    <div class="footer">
        <asp:Label ID="lblcr" Font-Names="arial" Text="(c) Copyright Brinks India Pvt. Ltd."
            runat="server"></asp:Label>
    </div>
    </form>
</body>
</html>
